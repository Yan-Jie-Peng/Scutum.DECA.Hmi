using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Scutum.Hmi.Loader.Services
{
    internal sealed class PackageDownloader
    {
        public async Task DownloadAsync(
            string packageUrl,
            string targetFilePath,
            ILoaderProgress progress,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(packageUrl))
                throw new ArgumentException("更新包地址为空。", nameof(packageUrl));

            var directory = Path.GetDirectoryName(targetFilePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            if (File.Exists(targetFilePath))
                File.Delete(targetFilePath);

            using (var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(LoaderConfig.DownloadTimeoutSeconds),
            })
            using (var response = await client.GetAsync(
                packageUrl,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();

                var total = response.Content.Headers.ContentLength ?? -1L;
                using (var httpStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var fileStream = new FileStream(
                    targetFilePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    var buffer = new byte[81920];
                    long received = 0;
                    int read;
                    while ((read = httpStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        fileStream.Write(buffer, 0, read);
                        received += read;
                        if (total > 0)
                        {
                            var percent = (int)(received * 100 / total);
                            progress?.SetProgress(Math.Min(percent, 99));
                        }
                    }
                }
            }

            progress?.SetProgress(100);
        }
    }
}
