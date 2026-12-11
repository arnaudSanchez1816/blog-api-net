namespace BlogCms.ViewModels
{
	using Factories;
	using Http.Clients;
	using PostList;

	public class PostListingViewModel : NavigationPageViewModel
	{
		public PostListViewModel Posts { get; }

		public override string Title
		{
			get => "All Posts";
		}

		public PostListingViewModel(IPostListViewModelFactory postListFactory,
			IBlogApiClient apiClient)
		{
			Posts = postListFactory.Create(apiClient.GetPostsAsync);
		}

		public override void OnNavigatedTo()
		{
			Posts.LoadPostsCommand.Execute(null);
		}
	}
}