namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services.Navigation;

    public static class NavigationInstaller
    {
        public static IServiceCollection InstallNavigation(this IServiceCollection services)
        {
            // Scoped since this service is only relevant inside the scope where AuthService.IsLoggedIn is true
            services.AddScoped<INavigationService, NavigationService>();
            return services;
        }
    }
}