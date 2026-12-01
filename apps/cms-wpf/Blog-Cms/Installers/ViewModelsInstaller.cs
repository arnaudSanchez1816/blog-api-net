namespace BlogCms.Installers
{
	using Microsoft.Extensions.DependencyInjection;
	using ViewModels;

	public static class ViewModelsInstaller
	{
		public static IServiceCollection InstallViewModels(this IServiceCollection services)
		{
			services.AddSingleton<MainWindowViewModel>();
			services.AddTransient<PostsViewModel>();
			
			return services;
		}
	}
}