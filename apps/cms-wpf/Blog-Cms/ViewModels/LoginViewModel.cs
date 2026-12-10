namespace BlogCms.ViewModels
{
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;
	using Wpf.Ui.Controls;

	public partial class LoginViewModel : ViewModelBase, IPageViewModel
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

		public string Title
		{
			get => "Login";
		}

		public LoginViewModel(ILogger<LoginViewModel> logger, IAuthService authService)
		{
			_logger = logger;
			_authService = authService;
		}

		// PasswordBox is passed as a parameter as reference as one way to get the password value if using built int PasswordBox control in other projects.
		[RelayCommand]
		private async Task Login(PasswordBox passwordBox, CancellationToken ct)
		{
			ErrorMessage = null;
			try
			{
				if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(passwordBox.Password))
				{
					ErrorMessage = "Email and Password are required.";
					return;
				}

				ApiResult result = await _authService.Login(Email, passwordBox.Password, ct);
				if (result.IsSuccess == false)
				{
					ApiError error = result.Error;
					ErrorMessage = error.Kind switch
					{
						ApiErrorKind.BadRequest when error.ValidationErrors is { Count: > 0 } validationErrors
							=> string.Join("\n", validationErrors.Values.SelectMany(m => m)),
						ApiErrorKind.BadRequest => error.Message ?? "Invalid email or password.",
						ApiErrorKind.TooManyRequests => error.RetryAfter is { } wait
							? $"Too manu attempts. Try again in {wait.TotalSeconds:0} seconds."
							: "Too many attempts. Please try again later.",
						ApiErrorKind.Network => "Can't reach the server. Check you connection.",
						ApiErrorKind.Timeout => "Server took too long to respond.",
						ApiErrorKind.ServerError => "Server error.",
						_ => "Login failed for unexpected reason."
					};
				}
			}
			catch (OperationCanceledException)
			{
				// Operation canceled
			}
		}
	}
}