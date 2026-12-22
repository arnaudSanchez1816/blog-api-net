namespace BlogCms.Services.WindowService
{
    using System.Windows;
    using DialogService;
    using NotificationService;
    using Settings;
    using ViewModels;
    using ViewModels.Factory;
    using Views.Windows;

    public class WindowService : IWindowService, IDisposable
    {
        private readonly List<IWindowHandle> _activeWindows;
        private readonly IDialogServiceFactory _dialogServiceFactory;
        private readonly INotificationServiceFactory _notificationServiceFactory;
        private readonly IViewModelFactory _viewModelFactory;

        public IEnumerable<IWindowHandle> OpenedWindows
        {
            get => _activeWindows;
        }

        public WindowService(IViewModelFactory viewModelFactory, IDialogServiceFactory dialogServiceFactory,
            INotificationServiceFactory notificationServiceFactory)
        {
            _activeWindows = new List<IWindowHandle>();
            _viewModelFactory = viewModelFactory;
            _dialogServiceFactory = dialogServiceFactory;
            _notificationServiceFactory = notificationServiceFactory;
        }

        public void Dispose()
        {
            for (int i = _activeWindows.Count - 1; i >= 0; i--)
            {
                IWindowHandle activeWindow = _activeWindows[i];
                _activeWindows.RemoveAt(i);
                activeWindow.Close(true);
            }
        }

        public IWindowHandle Show<TViewModel>(params object[] args) where TViewModel : WindowViewModel
        {
            HostWindow hostWindow = new HostWindow
            {
                Owner = Application.Current.MainWindow
            };
            IDialogService dialogService = _dialogServiceFactory.Create(hostWindow.DialogHost);
            INotificationService notificationService =
                _notificationServiceFactory.CreateSnackbarService(hostWindow.SnackbarPresenter);
            TViewModel windowViewModel =
                _viewModelFactory.CreateForWindow<TViewModel>(dialogService, notificationService, args);
            hostWindow.DataContext = windowViewModel;

            WindowHandle handle = new WindowHandle(hostWindow, windowViewModel);
            _activeWindows.Add(handle);
            handle.Closed += sender =>
            {
                IWindowHandle window = (IWindowHandle)sender;
                _activeWindows.Remove(window);
            };

            WindowSettings windowSettings = windowViewModel.WindowSettings;
            hostWindow.Width = windowSettings.Width;
            hostWindow.Height = windowSettings.Height;
            hostWindow.WindowState = windowSettings.State;
            hostWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            hostWindow.Show();
            return handle;
        }
    }
}