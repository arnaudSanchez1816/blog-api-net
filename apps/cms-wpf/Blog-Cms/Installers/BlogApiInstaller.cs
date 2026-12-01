namespace BlogCms.Installers
{
	using Microsoft.Extensions.DependencyInjection;
	using Services.BlogApi;

	public static class BlogApiInstaller
	{
		public static IServiceCollection InstallBlogApi(this IServiceCollection services)
		{
			services.AddHttpClient<IBlogApiService, BlogApiService>(client =>
			{
				client.BaseAddress = new Uri("http://localhost:3000/");
			});
			return services;
		}
	}
}