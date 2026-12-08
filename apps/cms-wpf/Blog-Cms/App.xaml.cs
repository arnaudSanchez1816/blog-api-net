namespace BlogCms
{
	using System.Windows;
	using CommunityToolkit.Mvvm.Messaging;
	using Installers;
	using Microsoft.Extensions.DependencyInjection;
	using Microsoft.Extensions.Hosting;
	using Stores;
	using ViewModels;
	using Views;

	public partial class App : Application
	{
		private readonly IHost _host;

		public App()
		{
			HostApplicationBuilder builder = Host.CreateApplicationBuilder();

			builder.Services.InstallBlogApiClient();
			builder.Services.InstallNavigation();
			builder.Services.InstallAuthentication();
			builder.Services.InstallContentDialogs();
			builder.Services.AddSingleton<MainWindow>();
			builder.Services.AddSingleton<MainWindowViewModel>();

			// Both scoped since the MainWindowViewModel will create a different scope depending on the AuthService loggedIn status
			builder.Services.AddScoped<LoginViewModel>();
			builder.Services.AddScoped<LoggedInShellViewModel>();
			// Scoped to logged-in user scope
			builder.Services.AddScoped<ITagStore, TagStore>();
			// To send message between stores/view models without references/events.
			builder.Services.AddScoped<IMessenger, WeakReferenceMessenger>();

			_host = builder.Build();
		}

		protected override async void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);
			await _host.StartAsync();

			_host.Services.GetRequiredService<MainWindow>().Show();
		}

		protected override async void OnExit(ExitEventArgs e)
		{
			await _host.StopAsync();
			_host.Dispose();
			base.OnExit(e);
		}
	}
}