using System;
using System.IO;

namespace Scutum.Hmi.Loader
{
    /// <summary>
    /// 部署目录结构（与 Loader.exe 同级）：
    /// Loader.exe
    /// app\Scutum.Hmi.exe ...
    /// backup\ 上一版本
    /// update\ 下载缓存
    /// </summary>
    internal sealed class LoaderPaths
    {
        public LoaderPaths()
        {
            RootDirectory = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            AppDirectory = Path.Combine(RootDirectory, "app");
            BackupDirectory = Path.Combine(RootDirectory, "backup");
            UpdateDirectory = Path.Combine(RootDirectory, "update");
            StagingDirectory = Path.Combine(UpdateDirectory, "staging");
            LogFilePath = Path.Combine(UpdateDirectory, "loader.log");
            MainExecutablePath = Path.Combine(RootDirectory, LoaderConfig.MainExeRelativePath);
        }

        public string RootDirectory { get; }
        public string AppDirectory { get; }
        public string BackupDirectory { get; }
        public string UpdateDirectory { get; }
        public string StagingDirectory { get; }
        public string LogFilePath { get; }
        public string MainExecutablePath { get; }

        public void EnsureDirectories()
        {
            Directory.CreateDirectory(AppDirectory);
            Directory.CreateDirectory(BackupDirectory);
            Directory.CreateDirectory(UpdateDirectory);
            Directory.CreateDirectory(StagingDirectory);
        }

        public string GetPackageFilePath(string version) =>
            Path.Combine(UpdateDirectory, "Scutum.Hmi-" + version + ".zip");
    }
}
