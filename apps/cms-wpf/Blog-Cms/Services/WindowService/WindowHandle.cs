namespace BlogCms.Services.WindowService
{
    using System.Windows;
    using Behaviors;
    using ViewModels;
    using Views.Windows;

    public sealed class WindowHandle : IWindowHandle
    {
        private readonly HostWindow _window;

        public bool HasUnsavedChanges
        {
            get => ViewModel is ICloseGuard { HasUnsavedChanges: true };
        }

        public WindowViewModel ViewModel { get; }

        public bool IsClosed { get; private set; }

        public WindowHandle(HostWindow window, WindowViewModel viewModel)
        {
            _window = window;
            ViewModel = viewModel;
            _window.Closed += OnHostWindowClosed;
            ViewModel.CloseRequested += OnViewModelCloseRequested;
        }

        public event OnWindowClosedEventHandler? Closed;

        public void Activate()
        {
            if (_window.WindowState == WindowState.Minimized)
            {
                _window.WindowState = WindowState.Normal;
            }

            _window.Activate();
        }

        public void Close(bool ignoreChanges = false)
        {
            if (ignoreChanges)
            {
                CloseGuard.ForceClose(_window);
                return;
            }

            _window.Close();
        }

        private void OnViewModelCloseRequested(bool ignoreChanges)
        {
            Close(ignoreChanges);
        }

        private void OnHostWindowClosed(object? sender, EventArgs e)
        {
            IsClosed = true;
            _window.Closed -= OnHostWindowClosed;
            ViewModel.CloseRequested -= OnViewModelCloseRequested;
            Closed?.Invoke(this);
        }
    }
}