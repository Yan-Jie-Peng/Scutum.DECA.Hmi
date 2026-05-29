using System;
using System.IO;
using System.IO.Compression;

namespace Scutum.Hmi.Loader.Services
{
    internal sealed class InstallService
    {
        private readonly LoaderPaths _paths;

        public InstallService(LoaderPaths paths)
        {
            _paths = paths;
        }

        public void ExtractPackage(string zipFilePath, string targetDirectory)
        {
            if (File.Exists(targetDirectory))
                throw new InvalidOperationException("目标路径不能是文件。");

            if (Directory.Exists(targetDirectory))
                Directory.Delete(targetDirectory, true);

            Directory.CreateDirectory(targetDirectory);
            ZipFile.ExtractToDirectory(zipFilePath, targetDirectory);
        }

        public void BackupCurrentApp()
        {
            if (!Directory.Exists(_paths.AppDirectory))
                return;

            if (Directory.Exists(_paths.BackupDirectory))
                Directory.Delete(_paths.BackupDirectory, true);

            CopyDirectory(_paths.AppDirectory, _paths.BackupDirectory);
        }

        public void ApplyStagedApp()
        {
            if (!Directory.Exists(_paths.StagingDirectory))
                throw new DirectoryNotFoundException("找不到解压后的更新文件。");

            if (Directory.Exists(_paths.AppDirectory))
                Directory.Delete(_paths.AppDirectory, true);

            Directory.Move(_paths.StagingDirectory, _paths.AppDirectory);
            Directory.CreateDirectory(_paths.StagingDirectory);
        }

        public void RestoreBackup()
        {
            if (!Directory.Exists(_paths.BackupDirectory))
                throw new InvalidOperationException("没有可恢复的备份。");

            if (Directory.Exists(_paths.AppDirectory))
                Directory.Delete(_paths.AppDirectory, true);

            CopyDirectory(_paths.BackupDirectory, _paths.AppDirectory);
        }

        public void CleanupStaging()
        {
            if (Directory.Exists(_paths.StagingDirectory))
                Directory.Delete(_paths.StagingDirectory, true);
            Directory.CreateDirectory(_paths.StagingDirectory);
        }

        private static void CopyDirectory(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);
            foreach (var file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
            {
                var relative = file.Substring(sourceDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var targetFile = Path.Combine(targetDir, relative);
                var targetFolder = Path.GetDirectoryName(targetFile);
                if (!string.IsNullOrEmpty(targetFolder))
                    Directory.CreateDirectory(targetFolder);
                File.Copy(file, targetFile, true);
            }
        }
    }
}
