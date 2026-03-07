using ArchiSaves.Core;
using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;
using Photino.NET;

namespace ArchiSaves.App;

class Program
{
    static PhotinoWindow? mainWindow;
    static Task? cleanUpTask;

    [STAThread]
    static void Main(string[] args)
    {
        var appBuilder = PhotinoBlazorAppBuilder.CreateDefault(args);

        appBuilder.Services.AddLogging();
        appBuilder.Services.AddSingleton<IFileSelector, PhotinoFileSelector>(_ => new PhotinoFileSelector(mainWindow!));

        appBuilder.Services.AddAppServices();
        appBuilder.RootComponents.Add<Components.App>("app");

        var app = appBuilder.Build();

        mainWindow = app.MainWindow
            .SetSize(1600, 900)
            .Center()
            .SetTitle("ArchiSaves")
            .RegisterWindowCreatedHandler((sender, evtArgs) =>
            {
                var taskProcessor = app.Services.GetRequiredService<TaskProcessor>();
                taskProcessor.Start();
            })
            .RegisterWindowClosingHandler((sender, evtArgs) =>
            {
                if (cleanUpTask == null)
                {
                    cleanUpTask = Task.Run(() =>
                    {
                        var taskProcessor = app.Services.GetRequiredService<TaskProcessor>();
                        taskProcessor.Stop();
                        taskProcessor.Wait();
                    });
                    cleanUpTask.ContinueWith(t => mainWindow!.Close());
                }

                return !cleanUpTask.IsCompleted;
            });

        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            app.MainWindow.ShowMessage("Fatal exception", error.ExceptionObject.ToString());
        };

        app.Run();
    }
}
