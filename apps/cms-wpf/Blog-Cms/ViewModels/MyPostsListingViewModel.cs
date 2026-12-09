namespace BlogCms.ViewModels
{
	using BlogApi.Contracts.V1.Responses;
	using Microsoft.Extensions.Logging;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;

	public class MyPostsListingViewModel : PostListingViewModelBase
	{
		private readonly IBlogApiClient _apiClient;
		private readonly UserSession _userSession;

		public MyPostsListingViewModel(INavigationService navigationService, ILogger<MyPostsListingViewModel> logger,
			IBlogApiClient apiClient, UserSession userSession) : base(navigationService, logger)
		{
			_apiClient = apiClient;
			_userSession = userSession;
		}

		protected override async Task<GetPostsResponse> FetchPostsAsync(CancellationToken ct)
		{
			return await _apiClient.GetOwnedPostsAsync(_userSession.AccessToken, ct: ct);
		}
	}
}