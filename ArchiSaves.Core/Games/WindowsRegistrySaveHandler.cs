using ArchiSaves.Core.Compression;
using System.Diagnostics;

namespace ArchiSaves.Core.Games;

public abstract class WindowsRegistrySaveHandler<P> : BaseSaveHandler<P> where P : class, IEnvironmentPaths
{
    private const string RegistryExportsFolderName = "RegistryExports";

    private string RegistryWorkingFilePath => Path.Combine(Paths.ArchiSavesApplicationData, RegistryExportsFolderName, $"{GameId}.reg");

    protected abstract string RegistryKey { get; }

    public override void Backup(IArchiveWriter archiveWriter)
    {
        EnsureRegistryExportsDirectory();

        var regExportPath = RegistryWorkingFilePath;

        if (File.Exists(regExportPath))
        {
            File.Delete(regExportPath);
        }

        using (var process = new Process())
        {
            process.StartInfo.FileName = "reg.exe";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.Arguments = $"export \"{RegistryKey}\" \"{regExportPath}\"";
            process.Start();

            process.WaitForExit();
        }

        archiveWriter.AddFile(regExportPath, $"{GameId}.reg");
    }

    public override void Restore(IArchiveReader archiveReader)
    {
        EnsureRegistryExportsDirectory();

        var regImportPath = RegistryWorkingFilePath;

        if (File.Exists(regImportPath))
        {
            File.Delete(regImportPath);
        }

        archiveReader.Extract(Path.Combine(Paths.ArchiSavesApplicationData, RegistryExportsFolderName));

        using var process = new Process();
        process.StartInfo.FileName = "reg.exe";
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.CreateNoWindow = true;
        process.StartInfo.Arguments = $"import \"{regImportPath}\"";
        process.Start();

        process.WaitForExit();
    }

    private void EnsureRegistryExportsDirectory()
    {
        var path = Path.Combine(Paths.ArchiSavesApplicationData, RegistryExportsFolderName);

        Directory.CreateDirectory(path);
    }
}