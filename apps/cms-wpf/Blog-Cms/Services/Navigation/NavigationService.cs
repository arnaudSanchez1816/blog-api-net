namespace BlogCms.Services.Navigation
{
    using System.Collections.ObjectModel;
    using Messages.Messengers;
    using ViewModels;
    using ViewModels.Factory;

    public class NavigationService : INavigationService, IDisposable
    {
        private readonly Stack<NavigationPageViewModel> _navigationStack;
        private readonly ObservableCollection<NavigationPageViewModel> _navigationHistory;
        private readonly IViewModelFactory _viewModelFactory;

        public NavigationService(IViewModelFactory viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
            _navigationStack = new Stack<NavigationPageViewModel>();
            _navigationHistory = new ObservableCollection<NavigationPageViewModel>();
            History = new ReadOnlyObservableCollection<NavigationPageViewModel>(_navigationHistory);
        }

        public ReadOnlyObservableCollection<NavigationPageViewModel> History { get; }

        public NavigationPageViewModel? CurrentViewModel
        {
            get => _navigationStack.Count <= 0 ? null : _navigationStack.Peek();
        }

        public bool CanGoBack
        {
            get => _navigationStack.Count > 1;
        }

        public event Action<NavigationPageViewModel>? CurrentViewModelChanged;
        public event Action<NavigationPageViewModel>? NavigationRootChanged;

        public void SetNavigationRoot<TViewModel>(params object[] parameters)
            where TViewModel : NavigationPageViewModel
        {
            while (_navigationStack.Count > 0)
            {
                ViewModelBase viewModel = _navigationStack.Pop();
                viewModel.Dispose();
            }

            _navigationHistory.Clear();

            TViewModel rootViewModel = _viewModelFactory.Create<TViewModel>(parameters);
            if (rootViewModel is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo();
            }

            _navigationStack.Push(rootViewModel);
            _navigationHistory.Add(rootViewModel);
            CurrentViewModelChanged?.Invoke(rootViewModel);
            NavigationRootChanged?.Invoke(rootViewModel);
        }

        public void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : NavigationPageViewModel
        {
            TViewModel newViewModel = _viewModelFactory.Create<TViewModel>(parameters);
            if (newViewModel is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo();
            }

            _navigationStack.Push(newViewModel);
            _navigationHistory.Add(newViewModel);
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
            _navigationHistory.RemoveAt(_navigationHistory.Count - 1);
            if (CurrentViewModel == null)
            {
                throw new InvalidOperationException("Navigation stack is unexpectedly empty !");
            }

            if (CurrentViewModel is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo();
            }

            CurrentViewModelChanged?.Invoke(CurrentViewModel);
        }

        public void GoBackTo(NavigationPageViewModel target)
        {
            if (_navigationHistory.Contains(target) == false)
            {
                throw new InvalidOperationException("Target view model is not in navigation stack.");
            }

            while (CurrentViewModel != target)
            {
                GoBack();
            }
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