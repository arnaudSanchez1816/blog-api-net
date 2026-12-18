namespace BlogCms.Services.WindowService
{
	using System.Windows;
	using ViewModels;
	using ViewModels.Factory;
	using Views.Windows;

	public class WindowService : IWindowService, IDisposable
	{
		private readonly List<IWindowHandle> _activeWindows;
		private readonly IViewModelFactory _viewModelFactory;

		public IEnumerable<IWindowHandle> OpenedWindows
		{
			get => _activeWindows;
		}

		public WindowService(IViewModelFactory viewModelFactory)
		{
			_activeWindows = new List<IWindowHandle>();
			_viewModelFactory = viewModelFactory;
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
			TViewModel windowViewModel = _viewModelFactory.Create<TViewModel>(args);
			HostWindow hostWindow = new HostWindow
			{
				DataContext = windowViewModel,
				Owner = Application.Current.MainWindow
			};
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