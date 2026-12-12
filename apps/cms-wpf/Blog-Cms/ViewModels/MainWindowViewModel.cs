namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using Factory;
	using Microsoft.Extensions.DependencyInjection;
	using Services.AuthService;
	using Services.NotificationService;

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
			LoggedInStatusViewModel = new StartupViewModel();
		}

		public async Task InitializeAsync()
		{
			SessionRestoreResult restoreResult = await _authService.TryRestoreSessionAsync();
			if (restoreResult == SessionRestoreResult.Restored)
			{
				ChangeScope<LoggedInShellViewModel>();
			}
			else
			{
				LoginViewModel.LoginReason? loginReason = restoreResult switch
				{
					SessionRestoreResult.Expired => LoginViewModel.LoginReason.SessionExpired,
					SessionRestoreResult.Failed => LoginViewModel.LoginReason.SessionRestoreFailed,
					SessionRestoreResult.NoSession => LoginViewModel.LoginReason.NoSession,
					_ => null
				};
				if (loginReason != null)
				{
					ChangeScope<LoginViewModel>(loginReason);
				}
				else
				{
					ChangeScope<LoginViewModel>();
				}
			}

			_authService.SessionStarted += OnSessionStarted;
			_authService.SessionEnded += OnSessionEnded;
		}

		private void OnSessionStarted(UserSession session)
		{
			ChangeScope<LoggedInShellViewModel>();
		}
		
		private void OnSessionEnded(SessionEndReason reason)
		{
			LoginViewModel.LoginReason? loginReason = reason switch
			{
				SessionEndReason.Logout => LoginViewModel.LoginReason.Logout,
				SessionEndReason.Expired => LoginViewModel.LoginReason.SessionExpired,
				_ => null
			};
			
			if (loginReason != null)
			{
				ChangeScope<LoginViewModel>(loginReason);
			}
			else
			{
				ChangeScope<LoginViewModel>();
			}
		}

		private void ChangeScope<TViewModel>(params object[] args) where TViewModel : ViewModelBase
		{
			IServiceScope newScope = _scopeFactory.CreateScope();
			IViewModelFactory viewModelFactory = newScope.ServiceProvider.GetRequiredService<IViewModelFactory>();

			TViewModel newRoot = viewModelFactory.Create<TViewModel>(args);
			ViewModelBase? previousRoot = LoggedInStatusViewModel;
			LoggedInStatusViewModel = newRoot;
			previousRoot?.Dispose();

			_currentScope?.Dispose();
			_currentScope = newScope;
		}

		public override void Dispose()
		{
			_authService.SessionEnded -= OnSessionEnded;
			_authService.SessionStarted -= OnSessionStarted;
			_currentScope?.Dispose();
			base.Dispose();
		}
	}
}