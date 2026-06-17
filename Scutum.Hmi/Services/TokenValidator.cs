using System;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Scutum.Hmi.Services
{
    public static class TokenValidator
    {
        public static bool IsTokenValid(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            try
            {
                var parts = token.Split('.');
                if (parts.Length < 2)
                    return false;

                var payload = parts[1];
                payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
                var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/')));
                var obj = JObject.Parse(json);
                var exp = obj["exp"];
                if (exp == null)
                    return true;

                var expUnix = exp.Type == JTokenType.Integer ? exp.Value<long>() : long.Parse(exp.ToString());
                var expireAt = DateTimeOffset.FromUnixTimeSeconds(expUnix).LocalDateTime;
                GlobalArgs.TokenExpireAt = expireAt;
                return expireAt > DateTime.Now.AddMinutes(1);
            }
            catch
            {
                return false;
            }
        }
    }
}
