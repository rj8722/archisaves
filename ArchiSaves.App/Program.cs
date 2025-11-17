using ArchiSaves.App.Dialogs;
using ArchiSaves.Core;
using ArchiSaves.Core.Configurations;
using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;
using Photino.NET;

namespace ArchiSaves.App;

class Program
{
    static PhotinoWindow? mainWindow;

    [STAThread]
    static void Main(string[] args)
    {
        var appBuilder = PhotinoBlazorAppBuilder.CreateDefault(args);

        appBuilder.Services.AddLogging();
        appBuilder.Services.AddSingleton<IFileSelector, PhotinoFileSelector>(_ => new PhotinoFileSelector(mainWindow!));
        appBuilder.Services.AddSingleton<IEnvironmentPathsResolver, WindowsEnvironmentPathsResolver>();
        appBuilder.Services.AddSingleton<DeviceConfig>();

        appBuilder.Services.AddSingleton(serviceProvider => new EnvironmentConfig(serviceProvider.GetRequiredService<IEnvironmentPathsResolver>(), ConfigLoader.GetSteamConfig(new WindowsEnvironmentPathsResolver()), UplayConfig.Load(), null));
        appBuilder.Services.AddSingleton<TaskProcessor>();
        appBuilder.Services.AddSingleton<DialogService>();
        appBuilder.Services.AddSingleton<AppService>();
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
                var taskProcessor = app.Services.GetRequiredService<TaskProcessor>();
                taskProcessor.Stop();
                taskProcessor.Wait();

                return false;
            });

        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            app.MainWindow.ShowMessage("Fatal exception", error.ExceptionObject.ToString());
        };

        app.Run();
    }
}
