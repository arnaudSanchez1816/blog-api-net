namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class HomepageViewModel : ViewModelBase, INavigationAware
	{
		private readonly UserSession _userSession;
		private readonly INavigationService _navigationService;
		private readonly IBlogApiClient _apiClient;
		private readonly ILogger<HomepageViewModel> _logger;

		public string Username
		{
			get => _userSession.Username!;
		}

		public HomepageViewModel(INavigationService navigationService, IBlogApiClient apiClient,
			ILogger<HomepageViewModel> logger, UserSession userSession)
		{
			_navigationService = navigationService;
			_apiClient = apiClient;
			_logger = logger;
			_userSession = userSession;
		}

		[ObservableProperty]
		public partial ObservableCollection<PostSummaryResponse>? RecentPosts { get; private set; }

		public void OnNavigatedTo()
		{
			LoadRecentPostsCommand.Execute(null);
		}

		[RelayCommand]
		private async Task LoadRecentPosts(CancellationToken ct)
		{
			try
			{
				GetPostsResponse recentPostsResponse = await _apiClient.GetPostsAsync(new GetPostsFilterQuery
					{
						SortBy = PostSortOption.PublishedAtDescending,
						IncludeUnpublished = false
					},
					new PaginationQuery
					{
						PageSize = 5
					},
					ct);
				RecentPosts = new ObservableCollection<PostSummaryResponse>(recentPostsResponse.Posts);
			}
			catch (Exception e)
			{
				_logger.LogError(e, "Failed to fetch recent posts");
			}
		}

		[RelayCommand]
		private void CreateTag()
		{
			_navigationService.NavigateTo<CreateTagViewModel>();
		}

		[RelayCommand]
		private void CreatePost()
		{
			throw new NotImplementedException();
		}

		public enum HomePageState
		{
			Loading,
			Error,
			Loaded
		}
	}
}