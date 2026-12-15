namespace BlogCms.ViewModels
{
	using Factories;
	using PostList;
	using Stores.Posts;

	public class MyPostsListingViewModel : NavigationPageViewModel
	{
		public PostListViewModel Posts { get; }

		public override string Title
		{
			get => "My Posts";
		}

		public MyPostsListingViewModel(IPostStore postStore,
			IPostListViewModelFactory postListFactory)
		{
			Posts = postListFactory.Create(postStore.GetMyPostsAsync);
		}

		public override void OnNavigatedTo()
		{
			Posts.LoadPosts();
		}
	}
}