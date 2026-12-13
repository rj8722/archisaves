using ArchiSaves.App.Dialogs;
using ArchiSaves.Core;
using ArchiSaves.Core.Configurations;
using Microsoft.Extensions.DependencyInjection;
using NPWindows = ArchiSaves.Core.NonPortable.Windows;
using NPMacOS = ArchiSaves.Core.NonPortable.MacOS;

namespace ArchiSaves.App;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAppServices()
        {
            if (OperatingSystem.IsWindows())
            {
                services.AddSingleton<IEnvironmentPathsResolver, NPWindows.EnvironmentPathsResolver>();
                services.AddSingleton<IOSFunctions, NPWindows.OSFunctions>();
                services.AddSingleton<IConfigLoader<SteamConfig>, NPWindows.SteamConfigLoader>();
                services.AddSingleton<IConfigLoader<UplayConfig>, NPWindows.UplayConfigLoader>();
            }

            if (OperatingSystem.IsMacOS())
            {
                services.AddSingleton<IEnvironmentPathsResolver, NPMacOS.EnvironmentPathsResolver>();
                services.AddSingleton<IOSFunctions, NPMacOS.OSFunctions>();
                services.AddSingleton<IConfigLoader<SteamConfig>, NPMacOS.SteamConfigLoader>();
                services.AddSingleton<IConfigLoader<UplayConfig>, NPMacOS.UplayConfigLoader>();
            }

            services.AddSingleton<IUserConfigStore, JsonFileUserConfigStore>();
            services.AddSingleton<ProviderRegistry>();
            services.AddSingleton<TaskProcessor>();
            services.AddSingleton<DialogService>();
            services.AddSingleton<ConfigurationService>();
            services.AddSingleton<AppService>();

            return services;
        }
    }
}
