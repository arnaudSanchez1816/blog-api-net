namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Factory;
    using Services.WindowService;
    using Wpf.Ui.Controls;
    using INavigationService = Services.Navigation.INavigationService;

    public partial class LoggedInShellViewModel : ViewModelBase, ICloseGuard
    {
        private readonly INavigationService _navigationService;
        private readonly IWindowService _windowService;

        public IReadOnlyList<NavigationItem> NavigationItems { get; }

        [ObservableProperty]
        public partial NavigationItem? SelectedNavigationItem { get; set; }

        public ViewModelBase? CurrentViewModel
        {
            get => _navigationService.CurrentViewModel;
        }

        public BreadcrumbViewModel Breadcrumb { get; private set; }
        public LoggedInUserDetailsViewModel CurrentUser { get; private set; }

        private bool CanGoBack
        {
            get => _navigationService.CanGoBack;
        }

        public bool HasUnsavedChanges
        {
            get
            {
                foreach (IWindowHandle windowHandle in _windowService.OpenedWindows)
                {
                    if (windowHandle.HasUnsavedChanges)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public LoggedInShellViewModel(INavigationService navigationService,
            IViewModelFactory viewModelFactory, IWindowService windowService)
        {
            _navigationService = navigationService;
            _windowService = windowService;
            _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
            _navigationService.NavigationRootChanged += OnNavigationRootChanged;
            NavigationItems =
            [
                new NavigationItem
                {
                    Title = "Home",
                    Icon = SymbolRegular.Home24,
                    PageViewModel = typeof(HomepageViewModel),
                    NavigateCallback = n => n.SetNavigationRoot<HomepageViewModel>()
                },
                new NavigationItem
                {
                    Title = "Posts",
                    Icon = SymbolRegular.Document24,
                    PageViewModel = typeof(PostListingViewModel),
                    NavigateCallback = n => n.SetNavigationRoot<PostListingViewModel>()
                },
                new NavigationItem
                {
                    Title = "My Posts",
                    Icon = SymbolRegular.DocumentEdit24,
                    PageViewModel = typeof(MyPostsListingViewModel),
                    NavigateCallback = n => n.SetNavigationRoot<MyPostsListingViewModel>()
                },
                new NavigationItem
                {
                    Title = "Tags",
                    Icon = SymbolRegular.Tag24,
                    PageViewModel = typeof(TagListingViewModel),
                    NavigateCallback = n => n.SetNavigationRoot<TagListingViewModel>()
                },
                new NavigationItem
                {
                    Title = "Settings",
                    Icon = SymbolRegular.Settings24,
                    PageViewModel = typeof(SettingsViewModel),
                    NavigateCallback = n => n.SetNavigationRoot<SettingsViewModel>(),
                    IsFooter = true
                }
            ];
            SelectedNavigationItem = NavigationItems[0];
            Breadcrumb = viewModelFactory.Create<BreadcrumbViewModel>();
            CurrentUser = viewModelFactory.Create<LoggedInUserDetailsViewModel>();
        }

        public async Task<bool> ConfirmCloseAsync()
        {
            // ToList to make a copy of the original opened windows list since we will be closing them as we go
            foreach (IWindowHandle windowHandle in _windowService.OpenedWindows.ToList())
            {
                if (windowHandle.IsClosed)
                {
                    continue;
                }

                if (windowHandle.ViewModel is ICloseGuard { HasUnsavedChanges: true } guard)
                {
                    windowHandle.Activate();
                    if (!await guard.ConfirmCloseAsync())
                    {
                        // User canceled the close operation
                        return false;
                    }
                }

                // User confirmed the close operation
                windowHandle.Close(true);
            }

            return true;
        }

        private void OnNavigationRootChanged(NavigationPageViewModel newRoot)
        {
            if (SelectedNavigationItem == null || SelectedNavigationItem.PageViewModel != newRoot.GetType())
            {
                SelectedNavigationItem = NavigationItems.FirstOrDefault(n => n.PageViewModel == newRoot.GetType());
            }
        }

        private void OnCurrentViewModelChanged(ViewModelBase obj)
        {
            OnPropertyChanged(nameof(CurrentViewModel));
            GoBackCommand.NotifyCanExecuteChanged();
        }

        partial void OnSelectedNavigationItemChanged(NavigationItem? value)
        {
            // The selection also changes to follow a navigation started elsewhere, the page is already there in that case
            if (value == null || _navigationService.History.FirstOrDefault()?.GetType() == value.PageViewModel)
            {
                return;
            }

            value?.NavigateCallback(_navigationService);
        }

        [RelayCommand(CanExecute = nameof(CanGoBack))]
        private void GoBack()
        {
            _navigationService.GoBack();
        }

        public override void Dispose()
        {
            _navigationService.NavigationRootChanged -= OnNavigationRootChanged;
            _navigationService.CurrentViewModelChanged -= OnCurrentViewModelChanged;
            _navigationService.Clear();
            base.Dispose();
        }

        public record NavigationItem
        {
            public required string Title { get; init; }
            public required SymbolRegular Icon { get; init; }
            public required Action<INavigationService> NavigateCallback { get; init; }
            public required Type PageViewModel { get; init; }
            public bool IsFooter { get; init; }
        }
    }
}