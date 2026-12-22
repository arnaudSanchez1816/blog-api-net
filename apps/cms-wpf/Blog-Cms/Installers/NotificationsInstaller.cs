namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services.NotificationService;
    using Wpf.Ui;

    public static class NotificationsInstaller
    {
        public static IServiceCollection InstallNotifications(this IServiceCollection services)
        {
            services.AddSingleton<ISnackbarService, SnackbarService>();
            services.AddSingleton<INotificationService, SnackbarNotificationService>();
            services.AddSingleton<INotificationServiceFactory, NotificationServiceFactory>();

            return services;
        }
    }
}