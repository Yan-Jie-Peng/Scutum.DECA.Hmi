using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    /// <summary>
    /// 当前用户数据权限：仅取 DataEntityType=生产(0) 的范围，解析可访问 Area，
    /// 供 ApiClient 写入 Area 请求头，并在客户端二次过滤。
    /// </summary>
    public static class DataPermissionService
    {
        private const int DataScopeTypeSite = 0;
        private const int DataScopeTypeArea = 1;
        private const int DataScopeTypeWorkCenter = 2;

        /// <summary>DataEntityType：生产 = 0（质量 = 1，HMI 不使用）</summary>
        private const int DataEntityTypeOrderMgmt = 0;

        private static readonly object SyncLock = new object();
        private static List<int> _allowedAreaIds = new List<int>();
        private static bool _loaded;

        public static bool IsLoaded
        {
            get { lock (SyncLock) return _loaded; }
        }

        /// <summary>可访问车间 Id；已加载且为空表示无权限。</summary>
        public static IReadOnlyList<int> AllowedAreaIds
        {
            get { lock (SyncLock) return _allowedAreaIds.ToList(); }
        }

        /// <summary>Area 请求头值；未加载返回 null；无权限返回 "0"。</summary>
        public static string AreaHeaderValue
        {
            get
            {
                lock (SyncLock)
                {
                    if (!_loaded)
                        return null;
                    if (_allowedAreaIds.Count == 0)
                        return "0";
                    return string.Join(",", _allowedAreaIds);
                }
            }
        }

        public static bool IsAreaAllowed(int areaId)
        {
            lock (SyncLock)
            {
                if (!_loaded)
                    return false;
                return _allowedAreaIds.Contains(areaId);
            }
        }

        public static void Clear()
        {
            lock (SyncLock)
            {
                _allowedAreaIds = new List<int>();
                _loaded = false;
            }
        }

        public static void LoadForCurrentUser() => LoadForCurrentUser(0);

        public static void LoadForCurrentUser(int userId)
        {
            if (userId <= 0)
                userId = ResolveCurrentUserId();
            if (userId <= 0)
                throw new InvalidOperationException("无法确定当前用户，请重新登录后再试。");

            // 确保后续请求能带上正确的 UserId
            GlobalArgs.UserId = userId.ToString();

            // 加载期间不带 Area 头，以便解析 Site/WorkCenter 范围
            Clear();

            var rights = GetRights(userId);
            var areaIds = new HashSet<int>();

            // 仅取「生产」实体权限，忽略质量等其它 DataEntityType
            var orderRights = rights
                .Where(r => r != null && r.DataEntityType == DataEntityTypeOrderMgmt)
                .ToList();

            foreach (var right in orderRights.Where(r => r.DataScopeType == DataScopeTypeArea && r.DataScopeId > 0))
                areaIds.Add(right.DataScopeId);

            var siteIds = orderRights
                .Where(r => r.DataScopeType == DataScopeTypeSite && r.DataScopeId > 0)
                .Select(r => r.DataScopeId)
                .Distinct()
                .ToList();
            if (siteIds.Count > 0)
            {
                foreach (var area in FactoryModelService.GetAreasUnfiltered())
                {
                    if (siteIds.Contains(area.SiteId))
                        areaIds.Add(area.AreaId);
                }
            }

            var workCenterIds = orderRights
                .Where(r => r.DataScopeType == DataScopeTypeWorkCenter && r.DataScopeId > 0)
                .Select(r => r.DataScopeId)
                .Distinct()
                .ToList();
            if (workCenterIds.Count > 0)
            {
                foreach (var areaId in FactoryModelService.GetAreaIdsByWorkCenterIds(workCenterIds))
                    areaIds.Add(areaId);
            }

            lock (SyncLock)
            {
                _allowedAreaIds = areaIds.OrderBy(id => id).ToList();
                _loaded = true;
            }
        }

        private static int ResolveCurrentUserId()
        {
            if (int.TryParse(GlobalArgs.UserId, out var userId) && userId > 0)
                return userId;

            // 后端登录 JWT 把 UserId 放在 jti
            return TryGetUserIdFromToken(GlobalArgs.Token);
        }

        private static int TryGetUserIdFromToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return 0;

            try
            {
                var parts = token.Split('.');
                if (parts.Length < 2)
                    return 0;

                var payload = parts[1];
                payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
                var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/')));
                var obj = JObject.Parse(json);

                var jti = obj["jti"]?.ToString();
                if (int.TryParse(jti, out var id) && id > 0)
                    return id;

                // 兼容其它可能字段
                foreach (var key in new[] { "UserId", "userId", "nameid", "sub" })
                {
                    if (int.TryParse(obj[key]?.ToString(), out id) && id > 0)
                        return id;
                }
            }
            catch
            {
                // ignore
            }

            return 0;
        }

        private static List<RoleDataRightDto> GetRights(int userId)
        {
            var result = ApiClient.Post<List<RoleDataRightDto>>(
                "api/SystemMgmt/GetDataPermissionByUserId?userId=" + userId);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "获取用户数据权限失败");
            return result.Data ?? new List<RoleDataRightDto>();
        }
    }
}
