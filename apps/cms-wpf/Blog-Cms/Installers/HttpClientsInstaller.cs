namespace BlogCms.Installers
{
	using Microsoft.Extensions.DependencyInjection;
	using Services.BlogApi;

	public static class HttpClientsInstaller
	{
		public static IServiceCollection InstallBlogApiClient(this IServiceCollection services)
		{
			// Use sockets http handler to set BlogApiClient as long-lived client since it is used in the singleton service IAuthService
			// https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines
			services.AddHttpClient<IBlogApiClient, BlogApiClient>(c => c.BaseAddress = new Uri("http://localhost:3000"))
				.UseSocketsHttpHandler((handler, provider) =>
					handler.PooledConnectionLifetime = TimeSpan.FromMinutes(2))
				.SetHandlerLifetime(Timeout.InfiniteTimeSpan);
			return services;
		}
	}
}