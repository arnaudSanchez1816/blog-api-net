namespace BlogCms.Services.WindowService
{
    using System.Windows;
    using DialogService;
    using ViewModels;
    using ViewModels.Factory;
    using Views.Windows;

    public class WindowService : IWindowService, IDisposable
    {
        private readonly List<IWindowHandle> _activeWindows;
        private readonly IViewModelFactory _viewModelFactory;
        private readonly IDialogServiceFactory _dialogServiceFactory;

        public IEnumerable<IWindowHandle> OpenedWindows
        {
            get => _activeWindows;
        }

        public WindowService(IViewModelFactory viewModelFactory, IDialogServiceFactory dialogServiceFactory)
        {
            _activeWindows = new List<IWindowHandle>();
            _viewModelFactory = viewModelFactory;
            _dialogServiceFactory = dialogServiceFactory;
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
            TViewModel windowViewModel = _viewModelFactory.CreateForWindow<TViewModel>(dialogService, args);
            hostWindow.DataContext = windowViewModel;

            WindowHandle handle = new WindowHandle(hostWindow, windowViewModel);
            _activeWindows.Add(handle);
            handle.Closed += sender =>
            {
                IWindowHandle window = (IWindowHandle)sender;
                _activeWindows.Remove(window);
            };
            hostWindow.Show();
            return handle;
        }
    }
}