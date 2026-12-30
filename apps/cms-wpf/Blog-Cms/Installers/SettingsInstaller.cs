namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services.ThemeService;
    using Stores.Tags.Settings;

    public static class SettingsInstaller
    {
        public static IServiceCollection InstallSettings(this IServiceCollection services)
        {
            services.AddSingleton<ISettingsStore, SettingsStore>();
            services.AddSingleton<IThemeService, ThemeService>();

            return services;
        }
    }
}