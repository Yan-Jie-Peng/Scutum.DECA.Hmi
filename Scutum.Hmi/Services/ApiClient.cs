using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class ApiClient
    {
        private static readonly HttpClient Client = CreateClient();
        private static bool _reloginInProgress;

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public static string BaseUrl
        {
            get
            {
                var host = GlobalArgs.Host ?? "";
                if (!host.EndsWith("/"))
                    host += "/";
                return host;
            }
        }

        public static ExecResult<T> Get<T>(string apiPath)
        {
            return Send<T>(() =>
            {
                var request = CreateRequest(HttpMethod.Get, apiPath);
                return Client.SendAsync(request).Result;
            });
        }

        public static ExecResult<T> Post<T>(string apiPath, object body = null)
        {
            var json = body == null ? "{}" : JsonConvert.SerializeObject(body);
            return Send<T>(() =>
            {
                var request = CreateRequest(HttpMethod.Post, apiPath);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                return Client.SendAsync(request).Result;
            });
        }

        public static ExecResult<object> Post(string apiPath, object body = null)
        {
            return Post<object>(apiPath, body);
        }

        /// <summary>
        /// 按 JSON Base64 发送 byte[]，对应后端 [FromBody] byte[]（Newtonsoft）。
        /// </summary>
        public static ExecResult<object> PostBytes(string apiPath, byte[] data)
        {
            return Post(apiPath, data ?? new byte[0]);
        }

        private static HttpRequestMessage CreateRequest(HttpMethod method, string apiPath)
        {
            var url = apiPath.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                ? apiPath
                : BaseUrl + apiPath.TrimStart('/');
            var request = new HttpRequestMessage(method, url);
            if (!string.IsNullOrEmpty(GlobalArgs.Token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GlobalArgs.Token);

            // 与 Web 端一致：带上当前用户可访问的 Area，后端列表接口会据此过滤
            var areaHeader = DataPermissionService.AreaHeaderValue;
            if (!string.IsNullOrEmpty(areaHeader))
                request.Headers.TryAddWithoutValidation("Area", areaHeader);

            return request;
        }

        private static ExecResult<T> Send<T>(Func<HttpResponseMessage> send)
        {
            var response = send();
            var text = response.Content.ReadAsStringAsync().Result;

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                if (!_reloginInProgress && TryRelogin())
                    return Send<T>(send);
                return new ExecResult<T>
                {
                    Status = ExecStatus.Fail,
                    ExMsg = "登录已过期，请重新登录。",
                };
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return new ExecResult<T>
                {
                    Status = response.IsSuccessStatusCode ? ExecStatus.Success : ExecStatus.Error,
                    ExMsg = response.ReasonPhrase,
                };
            }

            try
            {
                return JsonConvert.DeserializeObject<ExecResult<T>>(text);
            }
            catch (Exception ex)
            {
                return new ExecResult<T>
                {
                    Status = ExecStatus.Error,
                    ExMsg = "解析响应失败：" + ex.Message,
                };
            }
        }

        private static bool TryRelogin()
        {
            _reloginInProgress = true;
            try
            {
                GlobalArgs.Token = "";
                DataPermissionService.Clear();
                using (var login = new FormLogin())
                {
                    if (login.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                        return false;
                }
                return !string.IsNullOrEmpty(GlobalArgs.Token);
            }
            finally
            {
                _reloginInProgress = false;
            }
        }
    }
}
