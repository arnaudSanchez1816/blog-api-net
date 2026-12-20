namespace BlogCms.Services.WindowService
{
    using System.Windows;
    using Behaviors;
    using ViewModels;
    using Views.Windows;

    public sealed class WindowHandle : IWindowHandle
    {
        private readonly HostWindow _window;
        private readonly WindowViewModel _viewModel;
        private bool _isClosed;

        public WindowHandle(HostWindow window, WindowViewModel viewModel)
        {
            _window = window;
            _viewModel = viewModel;
            _window.Closed += OnHostWindowClosed;
        }

        public bool HasUnsavedChanges
        {
            get => _viewModel is ICloseGuard { HasUnsavedChanges: true };
        }

        public WindowViewModel ViewModel
        {
            get => _viewModel;
        }

        public bool IsClosed
        {
            get => _isClosed;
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

        private void OnHostWindowClosed(object? sender, EventArgs e)
        {
            _isClosed = true;
            _window.Closed -= OnHostWindowClosed;
            Closed?.Invoke(this);
        }
    }
}