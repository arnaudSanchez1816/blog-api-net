namespace BlogCms.Installers
{
	using Microsoft.Extensions.DependencyInjection;
	using Services.Navigation;

	public static class NavigationInstaller
	{
		public static IServiceCollection InstallNavigation(this IServiceCollection services)
		{
			services.AddSingleton<INavigationService, NavigationService>();
			return services;
		}
	}
}