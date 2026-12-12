namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Factory;
	using Services.AuthService;
	using Services.NotificationService;
	using Wpf.Ui.Controls;
	using INavigationService = Services.Navigation.INavigationService;

	public partial class LoggedInShellViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;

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

		public LoggedInShellViewModel(INavigationService navigationService,
			IViewModelFactory viewModelFactory)
		{
			_navigationService = navigationService;
			_navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
			NavigationItems =
			[
				new NavigationItem
				{
					Title = "Home",
					Icon = SymbolRegular.Home24,
					NavigateCallback = (n) => n.SetNavigationRoot<HomepageViewModel>()
				},
				new NavigationItem
				{
					Title = "Posts",
					Icon = SymbolRegular.Document24,
					NavigateCallback = (n) => n.SetNavigationRoot<PostListingViewModel>()
				},
				new NavigationItem
				{
					Title = "My Posts",
					Icon = SymbolRegular.Document24,
					NavigateCallback = (n) => n.SetNavigationRoot<MyPostsListingViewModel>()
				},
				new NavigationItem
				{
					Title = "Tags",
					Icon = SymbolRegular.Tag24,
					NavigateCallback = (n) => n.SetNavigationRoot<TagListingViewModel>()
				}
			];
			SelectedNavigationItem = NavigationItems[0];
			Breadcrumb = viewModelFactory.Create<BreadcrumbViewModel>();
			CurrentUser = viewModelFactory.Create<LoggedInUserDetailsViewModel>();
		}

		private void OnCurrentViewModelChanged(ViewModelBase obj)
		{
			OnPropertyChanged(nameof(CurrentViewModel));
			GoBackCommand.NotifyCanExecuteChanged();
		}

		partial void OnSelectedNavigationItemChanged(NavigationItem? value)
		{
			value?.NavigateCallback(_navigationService);
		}

		[RelayCommand(CanExecute = nameof(CanGoBack))]
		private void GoBack()
		{
			_navigationService.GoBack();
		}

		public override void Dispose()
		{
			_navigationService.CurrentViewModelChanged -= OnCurrentViewModelChanged;
			_navigationService.Clear();
			base.Dispose();
		}

		public record NavigationItem
		{
			public required string Title { get; init; }
			public required SymbolRegular Icon { get; init; }
			public required Action<INavigationService> NavigateCallback { get; init; }
		}
	}
}