namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using Factory;
	using Microsoft.Extensions.DependencyInjection;
	using Services.AuthService;

	public partial class MainWindowViewModel : ViewModelBase
	{
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly IAuthService _authService;

		private IServiceScope? _currentScope;

		[ObservableProperty]
		public partial ViewModelBase? LoggedInStatusViewModel { get; private set; }

		public MainWindowViewModel(IAuthService authService,
			IServiceScopeFactory scopeFactory)
		{
			_authService = authService;
			_scopeFactory = scopeFactory;
			_authService.LoggedInStatusChanged += OnLoggedInStatusChanged;
			OnLoggedInStatusChanged(_authService.IsLoggedIn);
		}

		private void OnLoggedInStatusChanged(bool isLoggedIn)
		{
			if (isLoggedIn)
			{
				ChangeScope<LoggedInShellViewModel>();
			}
			else
			{
				ChangeScope<LoginViewModel>();
			}
		}

		private void ChangeScope<TViewModel>() where TViewModel : ViewModelBase
		{
			IServiceScope newScope = _scopeFactory.CreateScope();
			IViewModelFactory viewModelFactory = newScope.ServiceProvider.GetRequiredService<IViewModelFactory>();

			TViewModel newRoot = viewModelFactory.Create<TViewModel>();
			ViewModelBase? previousRoot = LoggedInStatusViewModel;
			LoggedInStatusViewModel = newRoot;
			previousRoot?.Dispose();
			
			_currentScope?.Dispose();
			_currentScope = newScope;
		}

		public override void Dispose()
		{
			_authService.LoggedInStatusChanged -= OnLoggedInStatusChanged;
			_currentScope?.Dispose();
			base.Dispose();
		}
	}
}