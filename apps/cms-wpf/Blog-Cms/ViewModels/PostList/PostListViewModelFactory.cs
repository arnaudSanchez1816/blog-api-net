namespace BlogCms.ViewModels.PostList
{
	using Factories;
	using Microsoft.Extensions.DependencyInjection;

	public class PostListViewModelFactory : IPostListViewModelFactory
	{
		private readonly IServiceProvider _serviceProvider;

		public PostListViewModelFactory(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public PostListViewModel Create(FetchPostsDelegate fetchPostsDelegate, PostListOptions? options = null)
		{
			return ActivatorUtilities.CreateInstance<PostListViewModel>(_serviceProvider,
				fetchPostsDelegate,
				options ?? new PostListOptions());
		}
	}
}