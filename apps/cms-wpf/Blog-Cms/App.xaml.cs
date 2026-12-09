namespace BlogCms
{
	using System.Windows;
	using System.Windows.Threading;
	using CommunityToolkit.Mvvm.Messaging;
	using Factories;
	using Installers;
	using Microsoft.Extensions.DependencyInjection;
	using Microsoft.Extensions.Hosting;
	using Microsoft.Extensions.Logging;
	using Stores;
	using ViewModels;
	using ViewModels.PostList;
	using Views;

	public partial class App : Application
	{
		private readonly IHost _host;
		private readonly ILogger<App> _logger;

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
			// Scoped since PostListViewModelFactory has scoped dependency
			builder.Services.AddScoped<IPostListViewModelFactory, PostListViewModelFactory>();
			
			DispatcherUnhandledException += OnDispatcherUnhandledException;
			TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;

			_host = builder.Build();
			_logger = _host.Services.GetRequiredService<ILogger<App>>();
		}

		private void TaskSchedulerOnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
		{
			_logger.LogError(e.Exception, "Unobserved task exception");
			e.SetObserved();
		}

		private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			_logger.LogCritical(e.Exception, "Unhandled UI exception.");
			MessageBox.Show("An unexpected error occured.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			e.Handled = true;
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