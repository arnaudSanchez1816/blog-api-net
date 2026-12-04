namespace BlogCms.Installers
{
	using Microsoft.Extensions.DependencyInjection;
	using Services.AuthService;

	public static class AuthInstaller
	{
		public static IServiceCollection InstallAuthentication(this IServiceCollection services)
		{
			services.AddSingleton<IAuthService, AuthService>();
			return services;
		}
	}
}