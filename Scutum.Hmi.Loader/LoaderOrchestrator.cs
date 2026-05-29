using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Scutum.Hmi.Loader.Models;
using Scutum.Hmi.Loader.Services;

namespace Scutum.Hmi.Loader
{
    internal sealed class LoaderOrchestrator
    {
        private readonly LoaderPaths _paths = new LoaderPaths();

        public int Run()
        {
            _paths.EnsureDirectories();
            LoaderLogger.Initialize(_paths.LogFilePath);
            LoaderLogger.Info("Loader 启动，根目录：" + _paths.RootDirectory);

            if (!File.Exists(_paths.MainExecutablePath))
            {
                LoaderLogger.Warn("主程序不存在：" + _paths.MainExecutablePath);
                return TryFirstInstallOrFail();
            }

            var localVersion = FileVersionInfo.GetVersionInfo(_paths.MainExecutablePath).FileVersion ?? "0.0.0.0";
            LoaderLogger.Info("当前版本：" + localVersion);

            UpdateManifest manifest;
            try
            {
                manifest = Task.Run(() => new UpdateManifestClient().FetchAsync(CancellationToken.None)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                LoaderLogger.Warn("无法获取更新清单，跳过更新。 " + ex.Message);
                LaunchMainApplication();
                return 0;
            }

            if (manifest == null || string.IsNullOrWhiteSpace(manifest.Version))
            {
                LoaderLogger.Info("服务器无有效版本信息，直接启动主程序。");
                LaunchMainApplication();
                return 0;
            }

            LoaderLogger.Info("服务器版本：" + manifest.Version);

            var needsUpdate = VersionHelper.IsNewer(manifest.Version, localVersion);
            var belowMinimum = VersionHelper.IsBelowMinimum(localVersion, manifest.MinSupportedVersion);
            if (!needsUpdate && !belowMinimum)
            {
                LoaderLogger.Info("已是最新版本。");
                LaunchMainApplication();
                return 0;
            }

            var mandatory = manifest.Mandatory || belowMinimum;
            LoaderLogger.Info("发现新版本，开始更新。强制=" + mandatory);

            using (var progressForm = new FormLoaderProgress())
            {
                progressForm.Shown += async (sender, args) =>
                {
                    try
                    {
                        await PerformUpdateAsync(manifest, progressForm).ConfigureAwait(true);
                        progressForm.Close();
                        LaunchMainApplication();
                    }
                    catch (Exception ex)
                    {
                        LoaderLogger.Error("更新失败", ex);
                        progressForm.ShowError(ex.Message);
                        if (!mandatory)
                        {
                            var choice = MessageBox.Show(
                                progressForm,
                                "更新失败，是否仍使用当前版本启动？\n" + ex.Message,
                                "Scutum HMI Loader",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning);
                            if (choice == DialogResult.Yes)
                            {
                                progressForm.Close();
                                LaunchMainApplication();
                            }
                        }
                    }
                };

                Application.Run(progressForm);
            }

            return 0;
        }

        private int TryFirstInstallOrFail()
        {
            UpdateManifest manifest;
            try
            {
                manifest = Task.Run(() => new UpdateManifestClient().FetchAsync(CancellationToken.None)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "未找到主程序且无法连接更新服务器。\n" + ex.Message,
                    "Scutum HMI Loader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }

            if (manifest == null)
            {
                MessageBox.Show(
                    "未找到主程序，且服务器未提供安装包。",
                    "Scutum HMI Loader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return 1;
            }

            using (var progressForm = new FormLoaderProgress())
            {
                progressForm.Shown += async (sender, args) =>
                {
                    try
                    {
                        await PerformUpdateAsync(manifest, progressForm).ConfigureAwait(true);
                        progressForm.Close();
                        LaunchMainApplication();
                    }
                    catch (Exception ex)
                    {
                        LoaderLogger.Error("首次安装失败", ex);
                        progressForm.ShowError(ex.Message);
                    }
                };
                Application.Run(progressForm);
            }

            return File.Exists(_paths.MainExecutablePath) ? 0 : 1;
        }

        private async Task PerformUpdateAsync(UpdateManifest manifest, ILoaderProgress progress)
        {
            if (string.IsNullOrWhiteSpace(manifest.PackageUrl))
                throw new InvalidOperationException("更新清单中未指定 packageUrl。");

            if (!string.IsNullOrWhiteSpace(manifest.ReleaseNotes))
            {
                progress.SetStatus("版本 " + manifest.Version + "：" + manifest.ReleaseNotes);
            }
            else
            {
                progress.SetStatus("正在准备下载版本 " + manifest.Version + " …");
            }

            var packagePath = _paths.GetPackageFilePath(manifest.Version);
            var downloader = new PackageDownloader();
            progress.SetStatus("正在下载更新包 …");
            progress.SetProgress(0);
            await downloader.DownloadAsync(
                manifest.PackageUrl,
                packagePath,
                progress,
                CancellationToken.None).ConfigureAwait(true);

            progress.SetStatus("正在校验更新包 …");
            if (!PackageVerifier.VerifyFile(packagePath, manifest.Sha256, manifest.PackageSize))
                throw new InvalidOperationException("更新包校验失败，请重新发布或联系管理员。");

            var installService = new InstallService(_paths);
            installService.CleanupStaging();

            progress.SetStatus("正在解压 …");
            installService.ExtractPackage(packagePath, _paths.StagingDirectory);

            if (Directory.Exists(_paths.AppDirectory))
            {
                progress.SetStatus("正在备份当前版本 …");
                installService.BackupCurrentApp();
            }

            try
            {
                progress.SetStatus("正在应用更新 …");
                installService.ApplyStagedApp();
                LoaderLogger.Info("更新完成，版本：" + manifest.Version);
            }
            catch (Exception)
            {
                if (Directory.Exists(_paths.BackupDirectory))
                {
                    progress.SetStatus("更新失败，正在恢复 …");
                    installService.RestoreBackup();
                }
                throw;
            }
        }

        private void LaunchMainApplication()
        {
            if (!File.Exists(_paths.MainExecutablePath))
                throw new FileNotFoundException("找不到主程序。", _paths.MainExecutablePath);

            LoaderLogger.Info("启动主程序：" + _paths.MainExecutablePath);
            var startInfo = new ProcessStartInfo
            {
                FileName = _paths.MainExecutablePath,
                WorkingDirectory = Path.GetDirectoryName(_paths.MainExecutablePath),
                UseShellExecute = true,
            };
            Process.Start(startInfo);
        }
    }
}
