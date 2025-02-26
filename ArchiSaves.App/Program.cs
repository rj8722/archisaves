using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;

namespace ArchiSaves.App;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var appBuilder = PhotinoBlazorAppBuilder.CreateDefault(args);

        appBuilder.Services.AddLogging();
        appBuilder.RootComponents.Add<Components.App>("app");

        var app = appBuilder.Build();

        app.MainWindow
            .SetMaximized(true)
            .SetTitle("ArchiSaves");

        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            app.MainWindow.ShowMessage("Fatal exception", error.ExceptionObject.ToString());
        };

        app.Run();
    }
}
