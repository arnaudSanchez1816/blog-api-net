namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services.AuthService;
    using Stores.Tags.RefreshToken;

    public static class AuthInstaller
    {
        public static IServiceCollection InstallAuthentication(this IServiceCollection services)
        {
            services.AddSingleton<IAuthService, AuthService>();
            services.AddScoped<UserSession>(provider =>
            {
                UserSession? currentSession = provider.GetRequiredService<IAuthService>().CurrentSession;
                return currentSession ??
                       throw new InvalidOperationException("UserSession requested while no user is logged in.");
            });
            services.AddSingleton<IRefreshTokenStore, RefreshTokenStore>();
            return services;
        }
    }
}