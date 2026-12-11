namespace BlogCms.ViewModels
{
	using System.Globalization;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Http;
	using Http.Clients;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.Navigation;

	public partial class PostContentViewModel : NavigationPageViewModel
	{
		private readonly IBlogApiClient _apiClient;
		private readonly INavigationService _navigationService;
		private readonly UserSession _userSession;
		private readonly ILogger<PostContentViewModel> _logger;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(Title), nameof(Body), nameof(PublicationDate), nameof(ReadingTime))]
		public partial PostResponse? PostDetails { get; private set; }

		public override string Title
		{
			get => PostDetails?.Title ?? string.Empty;
		}

		public string Body
		{
			get => PostDetails?.Body ?? string.Empty;
		}

		public string PublicationDate
		{
			get => PostDetails is null
				? string.Empty
				: PostDetails.PublishedAt?.ToString("d", CultureInfo.InvariantCulture) ?? "Unpublished";
		}

		public string ReadingTime
		{
			get => PostDetails is null ? string.Empty : $"{PostDetails.ReadingTime} min read";
		}

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial PostContentState State { get; private set; }

		public PostContentViewModel(INavigationService navigationService, IBlogApiClient apiClient, string postSlug,
			ILogger<PostContentViewModel> logger, UserSession userSession)
		{
			_apiClient = apiClient;
			_logger = logger;
			_userSession = userSession;
			_navigationService = navigationService;
			LoadPostDetailsCommand.Execute(postSlug);
		}

		[RelayCommand]
		private async Task LoadPostDetails(string slug)
		{
			State = PostContentState.Loading;
			ErrorMessage = null;
			ApiResult<PostResponse> result = await _apiClient.GetPostAsync(slug, _userSession.AccessToken);
			if (result.IsSuccess == false)
			{
				State = PostContentState.Error;
				ErrorMessage = result.Error.Message;
			}
			else
			{
				State = PostContentState.Loaded;
				PostDetails = result.Value;
			}
		}

		[RelayCommand]
		private void GoBack()
		{
			_navigationService.GoBack();
		}

		public enum PostContentState
		{
			Loading,
			Error,
			Loaded
		}
	}
}