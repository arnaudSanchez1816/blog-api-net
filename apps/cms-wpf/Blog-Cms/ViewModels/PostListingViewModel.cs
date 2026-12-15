namespace BlogCms.ViewModels
{
	using Factories;
	using PostList;
	using Stores.Posts;

	public class PostListingViewModel : NavigationPageViewModel
	{
		public PostListViewModel Posts { get; }

		public override string Title
		{
			get => "All Posts";
		}

		public PostListingViewModel(IPostListViewModelFactory postListFactory,
			IPostStore postStore)
		{
			Posts = postListFactory.Create(postStore.GetPostsAsync);
		}

		public override void OnNavigatedTo()
		{
			Posts.LoadPosts();
		}
	}
}