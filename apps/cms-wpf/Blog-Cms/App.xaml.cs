namespace BlogCms
{
    using System.Diagnostics;
    using System.Windows;
    using System.Windows.Threading;
    using Diagnostics;
    using Factories;
    using Installers;
    using Messages.Messengers;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Services;
    using Services.PostEditorLauncher;
    using Services.WindowService;
    using ViewModels;
    using ViewModels.Factory;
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
            builder.Services.InstallNotifications();
            builder.Services.InstallSettings();
            builder.Services.AddSingleton<MainWindow>();
            builder.Services.AddSingleton<MainWindowViewModel>();

            // Scoped to logged-in user scope
            builder.Services.InstallStores();
            builder.Services.AddScoped<IViewModelFactory, ViewModelFactory>();
            builder.Services.AddScoped<IUserSessionMessenger, UserSessionMessenger>();
            // Scoped since PostListViewModelFactory has scoped dependency
            builder.Services.AddScoped<IPostListViewModelFactory, PostListViewModelFactory>();
            builder.Services.AddScoped<IWindowService, WindowService>();
            builder.Services.AddScoped<IPostEditorLauncher, PostEditorLauncher>();

            DispatcherUnhandledException += OnDispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;

            builder.Services.InstallStartupInitializers(); // Must be called just before Build()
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
            ViewRegistry.RegisterViews(Resources, typeof(App).Assembly);
            InitializeServices();
            await _host.StartAsync();

            // Print binding errors to the log
            PresentationTraceSources.Refresh();
            PresentationTraceSources.DataBindingSource.Listeners.Add(
                new BindingErrorTraceListener(_host.Services.GetRequiredService<ILogger<BindingErrorTraceListener>>()));
            PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;

            MainWindow mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
            await mainWindow.ViewModel!.InitializeAsync();
        }

        private void InitializeServices()
        {
            IEnumerable<IStartupInitializer> startupInitializers = _host.Services.GetServices<IStartupInitializer>();
            foreach (IStartupInitializer startupInitializer in startupInitializers)
            {
                startupInitializer.Initialize();
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }
}