namespace BlogCms.ViewModels
{
	using Factories;
	using Http.Clients;
	using PostList;
	using Services.AuthService;

	public class MyPostsListingViewModel : NavigationPageViewModel
	{
		public PostListViewModel Posts { get; }

		public override string Title
		{
			get => "My Posts";
		}

		public MyPostsListingViewModel(IBlogApiClient apiClient,
			IPostListViewModelFactory postListFactory)
		{
			Posts = postListFactory.Create(apiClient.GetOwnedPostsAsync);
		}

		public override void OnNavigatedTo()
		{
			Posts.LoadPostsCommand.Execute(null);
		}
	}
}