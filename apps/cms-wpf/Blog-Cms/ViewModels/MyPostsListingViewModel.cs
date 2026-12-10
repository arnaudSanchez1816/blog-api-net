namespace BlogCms.ViewModels
{
	using Factories;
	using PostList;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;

	public class MyPostsListingViewModel : NavigationPageViewModel
	{
		public PostListViewModel Posts { get; }

		public override string Title
		{
			get => "My Posts";
		}

		public MyPostsListingViewModel(IBlogApiClient apiClient, UserSession userSession,
			IPostListViewModelFactory postListFactory)
		{
			Posts = postListFactory.Create((filter, pagination, ct) =>
				apiClient.GetOwnedPostsAsync(userSession.AccessToken, filter, pagination, ct));
		}

		public override void OnNavigatedTo()
		{
			Posts.LoadPostsCommand.Execute(null);
		}
	}
}