namespace BlogCms.Services.Navigation
{
	using Microsoft.Extensions.DependencyInjection;
	using ViewModels;

	public class NavigationService : INavigationService
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly Stack<ViewModelBase> _navigationStack;

		public NavigationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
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

			TViewModel rootViewModel = ActivatorUtilities.CreateInstance<TViewModel>(_serviceProvider, parameters);
			if (rootViewModel is INavigationAware navigationAware)
			{
				navigationAware.OnNavigatedTo();
			}
			_navigationStack.Push(rootViewModel);
			CurrentViewModelChanged?.Invoke(rootViewModel);
		}

		public void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase
		{
			TViewModel newViewModel = ActivatorUtilities.CreateInstance<TViewModel>(_serviceProvider, parameters);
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
	}
}