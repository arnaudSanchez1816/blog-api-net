namespace BlogCms.Services.Navigation
{
	using ViewModels;
	using ViewModels.Factory;

	public class NavigationService : INavigationService, IDisposable
	{
		private readonly Stack<ViewModelBase> _navigationStack;
		private readonly IViewModelFactory _viewModelFactory;

		public NavigationService(IViewModelFactory viewModelFactory)
		{
			_viewModelFactory = viewModelFactory;
			_navigationStack = new Stack<ViewModelBase>();
		}

		public ViewModelBase? CurrentViewModel
		{
			get => _navigationStack.Count <= 0 ? null : _navigationStack.Peek();
		}

		public bool CanGoBack
		{
			get => _navigationStack.Count > 1;
		}

		public event Action<ViewModelBase>? CurrentViewModelChanged;

		public void SetNavigationRoot<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase
		{
			while (_navigationStack.Count > 0)
			{
				ViewModelBase viewModel = _navigationStack.Pop();
				viewModel.Dispose();
			}

			TViewModel rootViewModel = _viewModelFactory.Create<TViewModel>(parameters);
			if (rootViewModel is INavigationAware navigationAware)
			{
				navigationAware.OnNavigatedTo();
			}

			_navigationStack.Push(rootViewModel);
			CurrentViewModelChanged?.Invoke(rootViewModel);
		}

		public void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase
		{
			TViewModel newViewModel = _viewModelFactory.Create<TViewModel>(parameters);
			if (newViewModel is INavigationAware navigationAware)
			{
				navigationAware.OnNavigatedTo();
			}

			_navigationStack.Push(newViewModel);
			CurrentViewModelChanged?.Invoke(newViewModel);
		}

		public void GoBack()
		{
			if (_navigationStack.Count <= 1)
			{
				// Keep at least 1 item in the stack
				return;
			}

			ViewModelBase poppedModel = _navigationStack.Pop();
			poppedModel.Dispose();
			if (CurrentViewModel == null)
			{
				throw new InvalidOperationException("Navigation stack is unexpectedly empty !");
			}

			CurrentViewModelChanged?.Invoke(CurrentViewModel);
		}

		public void Clear()
		{
			while (_navigationStack.Count > 0)
			{
				ViewModelBase vm = _navigationStack.Pop();
				vm.Dispose();
			}
		}

		public void Dispose()
		{
			Clear();
		}
	}
}