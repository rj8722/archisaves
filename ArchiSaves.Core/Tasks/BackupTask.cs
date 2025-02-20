using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;

namespace ArchiSaves.Core.Tasks;

public class BackupTask : IWorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly SHA1HashValue storedBackupHash;

    private readonly ISaveHandlerStreamFactory saveHandlerStreamFactory;

    private readonly Action<IWorkerTask> onStatusUpdate;

    public Guid Id { get; }
    public string Name { get; }
    public WorkerTaskState State { get; private set; }
    public string Status { get; private set; }
    public int Progress { get; private set; }
    public string Type => "Backup";


    public BackupTask(BaseSaveHandler saveHandler, SHA1HashValue storedBackupHash, ISaveHandlerStreamFactory saveHandlerStreamFactory, Action<IWorkerTask> onStatusUpdate)
    {
        this.saveHandler = saveHandler;
        this.storedBackupHash = storedBackupHash;

        this.saveHandlerStreamFactory = saveHandlerStreamFactory;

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

                using (var bufferStream = new MemoryStream())
                {
                    using (var archive = new MemoryZipWriter(bufferStream))
                    {
                        saveHandler.Backup(archive);
                    }
                    bufferStream.Seek(0, SeekOrigin.Begin);

                    var sha1Hash = saveHandlerStreamFactory.WithCompressionStream(saveHandler.GameId, writer =>
                    {
                        bufferStream.CopyTo(writer);
                    });

                    if (sha1Hash == storedBackupHash)
                    {
                        Status = "Latest version is already backed up.";
                        onStatusUpdate(this);
                        return;
                    }

                    var archiveDetailsCollector = new ArchiveDetailsCollector();
                    saveHandler.Backup(archiveDetailsCollector);
                }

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
