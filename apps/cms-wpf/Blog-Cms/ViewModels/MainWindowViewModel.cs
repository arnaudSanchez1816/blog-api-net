namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Services.Navigation;
	using Wpf.Ui.Controls;

	public partial class MainWindowViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;

		public IReadOnlyList<NavigationItem> NavigationItems { get; }

		public ViewModelBase? CurrentViewModel
		{
			get => _navigationService.CurrentViewModel;
		}

		private bool CanGoBack
		{
			get => _navigationService.CanGoBack;
		}

		[ObservableProperty]
		public partial NavigationItem? SelectedNavigationItem { get; set; }

		public MainWindowViewModel(INavigationService navigationService)
		{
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
					Title = "Tags",
					Icon = SymbolRegular.Tag24,
					NavigateCallback = (n) => n.SetNavigationRoot<TagListingViewModel>()
				}
			];

			_navigationService = navigationService;
			_navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
			SelectedNavigationItem = NavigationItems[0];
		}

		private void OnCurrentViewModelChanged(ViewModelBase viewModel)
		{
			OnPropertyChanged(nameof(CurrentViewModel));
			GoBackCommand.NotifyCanExecuteChanged();
		}

		partial void OnSelectedNavigationItemChanged(NavigationItem? value)
		{
			value?.NavigateCallback(_navigationService);
		}

		public override void Dispose()
		{
			_navigationService.CurrentViewModelChanged -= OnCurrentViewModelChanged;
			base.Dispose();
		}

		[RelayCommand(CanExecute = nameof(CanGoBack))]
		private void GoBack()
		{
			_navigationService.GoBack();
		}

		public record NavigationItem
		{
			public required string Title { get; init; }
			public required SymbolRegular Icon { get; init; }
			public required Action<INavigationService> NavigateCallback { get; init; }
		}
	}
}