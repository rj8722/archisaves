using ArchiSaves.Core.Compression;
using ArchiSaves.Core.Games;

namespace ArchiSaves.Core.Tasks;

public class RestoreTask : WorkerTask
{
    private readonly BaseSaveHandler saveHandler;
    private readonly IArchive archive;

    public RestoreTask(BaseSaveHandler saveHandler, IArchive archive) : base("Restore", saveHandler.GameName)
    {
        this.saveHandler = saveHandler;
        this.archive = archive;
    }

    protected override Step[] Steps =>
    [
        new() { Name = "Restoring Backup", Action = async () => {
            archive.WithArchiveReader(saveHandler.Restore);
        }}
    ];
}
