namespace BlogCms.ViewModels
{
	using Factories;
	using PostList;
	using Services.BlogApi;
	using Services.Navigation;

	public class PostListingViewModel : ViewModelBase, INavigationAware
	{
		public PostListViewModel Posts { get; }

		public PostListingViewModel(IPostListViewModelFactory postListFactory,
			IBlogApiClient apiClient)
		{
			Posts = postListFactory.Create(apiClient.GetPostsAsync);
		}

		public void OnNavigatedTo()
		{
			Posts.LoadPostsCommand.Execute(null);
		}
	}
}