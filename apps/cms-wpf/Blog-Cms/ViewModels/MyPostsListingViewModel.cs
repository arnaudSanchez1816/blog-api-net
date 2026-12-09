namespace BlogCms.ViewModels
{
	using Factories;
	using PostList;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;

	public class MyPostsListingViewModel : ViewModelBase, INavigationAware
	{
		public PostListViewModel Posts { get; }

		public MyPostsListingViewModel(IBlogApiClient apiClient, UserSession userSession,
			IPostListViewModelFactory postListFactory)
		{
			Posts = postListFactory.Create((filter, pagination, ct) =>
				apiClient.GetOwnedPostsAsync(userSession.AccessToken, filter, pagination, ct));
		}

		public void OnNavigatedTo()
		{
			Posts.LoadPostsCommand.Execute(null);
		}
	}
}