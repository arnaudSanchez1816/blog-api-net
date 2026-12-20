namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services.DialogService;
    using Wpf.Ui;

    public static class ContentDialogsInstaller
    {
        public static IServiceCollection InstallContentDialogs(this IServiceCollection services)
        {
            services.AddSingleton<IContentDialogService, ContentDialogService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IDialogServiceFactory, DialogServiceFactory>();

            return services;
        }
    }
}