using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.HashValues;
using ArchiSaves.Core.Storage;
using System.Security.Cryptography;

namespace ArchiSaves.Core.Tasks;

public class BackupTask : IWorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly HashAlgorithm hash;
    private readonly HashValue storedBackupHash;

    private readonly IArchive archive;
    private readonly IStorage storage;

    private readonly int slot;

    private readonly Action<IWorkerTask> onStatusUpdate;

    public Guid Id { get; }
    public string Name { get; }
    public WorkerTaskState State { get; private set; }
    public string Status { get; private set; }
    public int Progress { get; private set; }
    public string Type => "Backup";


    public BackupTask(BaseSaveHandler saveHandler, HashAlgorithm hash, HashValue storedBackupHash, IArchive archive, IStorage storage, int slot, Action<IWorkerTask> onStatusUpdate)
    {
        this.saveHandler = saveHandler;
        this.hash = hash;
        this.storedBackupHash = storedBackupHash;

        this.archive = archive;
        this.storage = storage;

        this.slot = slot;

        this.onStatusUpdate = onStatusUpdate;

        Id = Guid.NewGuid();
        Name = this.saveHandler.GameName;
        State = WorkerTaskState.Queued;
        Status = "Queued";
        Progress = -1;
    }

    public Task RunAsync(CancellationToken token)
    {
        return Task.Run(async () =>
        {
            try
            {
                State = WorkerTaskState.Running;
                saveHandler.CheckRequirements();

                Status = "Creating Backup";
                onStatusUpdate(this);

                var hashValue = archive.WithArchiveWriter(saveHandler.Backup, hash);

                if (storedBackupHash == hashValue)
                {
                    Status = "Latest version is already backed up.";
                    onStatusUpdate(this);
                    return;
                }

                Status = "Saving Backup";
                await storage.Store(archive, slot, hashValue);

                State = WorkerTaskState.Completed;
                Status = string.Empty;
                Progress = -1;
                onStatusUpdate(this);
            }
            catch (Exception ex)
            {
                State = WorkerTaskState.Failed;
                Status = $"Error: {ex.Message}";
                Progress = -1;
                onStatusUpdate(this);
            }
        }, token);
    }
}
