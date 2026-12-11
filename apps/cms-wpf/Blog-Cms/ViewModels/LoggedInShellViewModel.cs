namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using CommunityToolkit.Mvvm.Messaging;
	using Factory;
	using Messages.Auth;
	using Services.AuthService;
	using Services.NotificationService;
	using Wpf.Ui.Controls;
	using INavigationService = Services.Navigation.INavigationService;

	public partial class LoggedInShellViewModel : ViewModelBase, IRecipient<SessionEndedMessage>
	{
		private readonly INavigationService _navigationService;
		private readonly INotificationService _notificationService;
		private readonly IMessenger _messenger;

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

		public LoggedInShellViewModel(IMessenger messenger, INavigationService navigationService,
			IViewModelFactory viewModelFactory, INotificationService notificationService)
		{
			_messenger = messenger;
			_navigationService = navigationService;
			_notificationService = notificationService;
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
			_messenger.RegisterAll(this);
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
			_messenger.UnregisterAll(this);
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

		public void Receive(SessionEndedMessage message)
		{
			SessionEndReason reason = message.Reason;
			switch (reason)
			{
				case SessionEndReason.Logout:
					_notificationService.ShowSuccess("Logged out",
						"You have successfully logged out.",
						TimeSpan.FromSeconds(2));
					break;
				case SessionEndReason.Expired:
					_notificationService.ShowWarning("Session expired",
						"Your session has expired, please login again.",
						TimeSpan.FromSeconds(5));
					break;
			}
		}
	}
}