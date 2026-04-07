using ArchiSaves.Core;
using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ArchiSaves.App;

public class ProviderRegistry
{
    private readonly string backupArchivesPath;

    public ProviderRegistry(IEnvironmentPathsResolver environmentPathsResolver)
    {
        backupArchivesPath = Path.Combine(environmentPathsResolver.GetPath(EnvironmentPath.ArchiSavesApplicationData), "BackupsTemp");

        Directory.CreateDirectory(backupArchivesPath);
    }

    public string[] ArchiveFormats => [".zip", ".zip.lz"];

    public IArchive CreateArchive(string format, SaveId saveId) => format switch
    {
        ".zip" => new ZipArchive(saveId, backupArchivesPath),
        ".zip.lz" => new ZipLzArchive(saveId, backupArchivesPath),
        _ => throw new NotSupportedException()
    };

    public string[] HashAlgorithms => ["MD5", "SHA1"];

    public HashAlgorithm CreateHashAlgorithm(string name) => name switch
    {
        "MD5" => MD5.Create(),
        "SHA1" => SHA1.Create(),
        _ => throw new NotSupportedException()
    };
}
