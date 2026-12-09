namespace BlogCms.ViewModels
{
	using BlogApi.Contracts.V1.Responses;
	using Microsoft.Extensions.Logging;
	using Services.BlogApi;
	using Services.Navigation;

	public class PostListingViewModel : PostListingViewModelBase
	{
		private readonly IBlogApiClient _apiClient;

		public PostListingViewModel(INavigationService navigationService, ILogger<PostListingViewModel> logger,
			IBlogApiClient apiClient) : base(navigationService, logger)
		{
			_apiClient = apiClient;
		}

		protected override async Task<GetPostsResponse> FetchPostsAsync(CancellationToken ct)
		{
			return await _apiClient.GetPostsAsync(ct: ct);
		}
	}
}