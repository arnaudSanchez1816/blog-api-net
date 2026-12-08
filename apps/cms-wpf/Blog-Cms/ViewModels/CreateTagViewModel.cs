namespace BlogCms.ViewModels
{
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;
	using Utils;

	public partial class CreateTagViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		private readonly IBlogApiClient _apiClient;
		private readonly IAuthService _authService;
		private readonly ILogger<CreateTagViewModel> _logger;

		[ObservableProperty]
		[NotifyCanExecuteChangedFor(nameof(CreateNewTagCommand))]
		public partial string TagName { get; set; } = string.Empty;

		[ObservableProperty]
		[NotifyCanExecuteChangedFor(nameof(CreateNewTagCommand))]
		public partial string TagSlug { get; set; } = string.Empty;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(HasErrorMessage))]
		public partial string? ErrorMessage { get; private set; }

		public bool HasErrorMessage
		{
			get => string.IsNullOrEmpty(ErrorMessage) == false;
		}

		public CreateTagViewModel(IBlogApiClient apiClient, IAuthService authService,
			INavigationService navigationService, ILogger<CreateTagViewModel> logger)
		{
			_apiClient = apiClient;
			_authService = authService;
			_navigationService = navigationService;
			_logger = logger;
		}

		[RelayCommand(CanExecute = nameof(CanExecuteCreateNewTag))]
		private async Task CreateNewTag(CancellationToken ct)
		{
			ErrorMessage = null;
			try
			{
				if (SlugValidationUtils.IsValidSlug(TagSlug) == false)
				{
					ErrorMessage =
						"Tag slug must be 30 characters or less and includes only alphanumeric and \'-\' characters";
					return;
				}

				CreateTagRequest createTagRequest = new CreateTagRequest
				{
					Name = TagName,
					Slug = TagSlug
				};
				TagResponse tagResponse =
					await _apiClient.CreateTagAsync(_authService.AccessToken!, createTagRequest, ct);
				_navigationService.GoBack();
			}
			catch (Exception e)
			{
				_logger.LogError(e, "Failed to create new tag.");
				ErrorMessage = $"Failed to create new tag: {e.Message}";
			}
		}

		private bool CanExecuteCreateNewTag()
		{
			return string.IsNullOrEmpty(TagName) == false && string.IsNullOrEmpty(TagSlug) == false;
		}
	}
}