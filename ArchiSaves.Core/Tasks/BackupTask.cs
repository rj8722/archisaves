using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Storage;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Tasks;

public class BackupTask : WorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly HashAlgorithm hash;
    private readonly HashValue? storedBackupHash;

    private readonly IArchive archive;
    private readonly IStorage storage;

    private readonly int slot;

    private HashValue? createdBackupHash;

    public BackupTask(BaseSaveHandler saveHandler, HashAlgorithm hash, HashValue? storedBackupHash, IArchive archive, IStorage storage, int slot) : base("Backup", saveHandler.GameName)
    {
        this.saveHandler = saveHandler;
        this.hash = hash;
        this.storedBackupHash = storedBackupHash;

        this.archive = archive;
        this.storage = storage;

        this.slot = slot;
    }

    protected override Step[] Steps =>
    [
        new() { Name = "Initializing", Action = async () => {
            saveHandler.CheckRequirements();
        }},

        new() { Name = "Creating Backup", Action = async () => {
            createdBackupHash = archive.WithArchiveWriter(saveHandler.Backup, hash);

            if (storedBackupHash == createdBackupHash)
            {
                throw new Exception("Latest version is already backed up.");
            }
        }},

        new() { Name = "Saving Backup", Action = async () => {
            await storage.Store(archive, slot, createdBackupHash!);
        }}
    ];
}
