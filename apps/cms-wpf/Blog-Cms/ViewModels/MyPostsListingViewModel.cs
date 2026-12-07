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
		private readonly IAuthService _authService;

		public MyPostsListingViewModel(INavigationService navigationService, ILogger<MyPostsListingViewModel> logger,
			IBlogApiClient apiClient, IAuthService authService) : base(navigationService, logger)
		{
			_apiClient = apiClient;
			_authService = authService;
		}

		protected override async Task<GetPostsResponse> FetchPostsAsync(CancellationToken ct)
		{
			if (string.IsNullOrEmpty(_authService.AccessToken))
			{
				throw new InvalidOperationException("Access token is null.");
			}

			return await _apiClient.GetOwnedPostsAsync(_authService.AccessToken, ct: ct);
		}
	}
}