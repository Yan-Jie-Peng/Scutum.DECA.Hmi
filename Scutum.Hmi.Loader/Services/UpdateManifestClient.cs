using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Scutum.Hmi.Loader.Models;

namespace Scutum.Hmi.Loader.Services
{
    internal sealed class UpdateManifestClient
    {
        public async Task<UpdateManifest> FetchAsync(CancellationToken cancellationToken)
        {
            using (var client = CreateClient())
            {
                var json = await client.GetStringAsync(LoaderConfig.ManifestUri).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                var serializer = new JavaScriptSerializer();
                return serializer.Deserialize<UpdateManifest>(json);
            }
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(LoaderConfig.UpdateCheckTimeoutSeconds),
            };
            return client;
        }
    }
}
