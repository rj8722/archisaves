using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;
using ArchiSaves.Core.Storage;

namespace ArchiSaves.Core.Tasks;

public class BackupTask : IWorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly SHA1HashValue storedBackupHash;

    private readonly IArchive archive;
    private readonly IStorage storage;

    private readonly Action<IWorkerTask> onStatusUpdate;

    public Guid Id { get; }
    public string Name { get; }
    public WorkerTaskState State { get; private set; }
    public string Status { get; private set; }
    public int Progress { get; private set; }
    public string Type => "Backup";


    public BackupTask(BaseSaveHandler saveHandler, SHA1HashValue storedBackupHash, IArchive archive, IStorage storage, Action<IWorkerTask> onStatusUpdate)
    {
        this.saveHandler = saveHandler;
        this.storedBackupHash = storedBackupHash;

        this.archive = archive;
        this.storage = storage;

        this.onStatusUpdate = onStatusUpdate;

        Id = Guid.NewGuid();
        Name = this.saveHandler.GameName;
        State = WorkerTaskState.Queued;
        Status = "Queued";
        Progress = -1;
    }

    public Task RunAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            try
            {
                State = WorkerTaskState.Running;
                saveHandler.CheckRequirements();

                Status = "Creating Backup";
                onStatusUpdate(this);

                archive.WithArchiveWriter(saveHandler.Backup);

                Status = "Saving Backup";
                storage.Store(archive, 1, null);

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
