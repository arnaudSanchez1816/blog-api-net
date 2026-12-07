namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Wpf.Ui.Controls;

	public partial class LoginViewModel : ViewModelBase
	{
		private readonly IAuthService _authService;
		private readonly ILogger<LoginViewModel> _logger;

		[ObservableProperty]
		public partial string? Email { get; set; }

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(HasErrorMessage))]
		public partial string? ErrorMessage { get; private set; }

		public bool HasErrorMessage
		{
			get => string.IsNullOrEmpty(ErrorMessage) == false;
		}

		public LoginViewModel(ILogger<LoginViewModel> logger, IAuthService authService)
		{
			_logger = logger;
			_authService = authService;
		}

		// PasswordBox is passed as a parameter as reference as one way to get the password value if using built int PasswordBox control in other projects.
		[RelayCommand]
		private async Task Login(PasswordBox passwordBox)
		{
			ErrorMessage = null;
			try
			{
				if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(passwordBox.Password))
				{
					ErrorMessage = "Email and Password are required.";
					return;
				}

				await _authService.Login(Email, passwordBox.Password);
			}
			catch (Exception e)
			{
				ErrorMessage = $"Failed to login: {e.Message}";
				_logger.LogError(e, "Failed to login.");
			}
		}
	}
}