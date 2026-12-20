namespace BlogCms.Installers
{
    using Http;
    using Http.Clients;
    using Microsoft.Extensions.DependencyInjection;

    public static class HttpClientsInstaller
    {
        public static IServiceCollection InstallBlogApiClient(this IServiceCollection services)
        {
            services.AddSingleton<ApiCookieContainer>();

            Uri apiBaseAddress = new Uri("https://localhost:4000");
            // Use sockets http handler to set BlogApiClient as long-lived client since it is used in the singleton service IAuthService
            // https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines
            services.AddHttpClient<IAuthApiClient, AuthApiClient>(c => c.BaseAddress = apiBaseAddress)
                .UseSocketsHttpHandler((handler, sp) =>
                {
                    handler.PooledConnectionLifetime = TimeSpan.FromMinutes(2);
                    handler.CookieContainer = sp.GetRequiredService<ApiCookieContainer>();
                })
                .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

            services.AddTransient<BearerTokenHandler>();
            services.AddHttpClient<IBlogApiClient, BlogApiClient>(c => c.BaseAddress = apiBaseAddress)
                .AddHttpMessageHandler<BearerTokenHandler>();
            return services;
        }
    }
}