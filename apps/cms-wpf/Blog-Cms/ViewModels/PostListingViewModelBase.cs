namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.BlogApi;
	using Services.Navigation;

	public abstract partial class PostListingViewModelBase : ViewModelBase, INavigationAware
	{
		private readonly INavigationService _navigationService;
		private readonly ILogger<PostListingViewModelBase> _logger;

		[ObservableProperty]
		public partial ObservableCollection<PostSummaryResponse>? Posts { get; private set; }

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial PostsListState State { get; private set; }
		
		protected PostListingViewModelBase(INavigationService navigationService,
			ILogger<PostListingViewModelBase> logger)
		{
			_navigationService = navigationService;
			_logger = logger;
		}

		public void OnNavigatedTo()
		{
			LoadPostsCommand.Execute(null);
		}
		
		protected abstract Task<GetPostsResponse> FetchPostsAsync(CancellationToken ct);

		[RelayCommand]
		private async Task LoadPosts()
		{
			ErrorMessage = null;
			State = PostsListState.Loading;
			try
			{
				// Todo : handle cancel token
				GetPostsResponse getPostsResponse = await FetchPostsAsync(CancellationToken.None);
				Posts = new ObservableCollection<PostSummaryResponse>(getPostsResponse.Posts);
				State = Posts.Count > 0 ? PostsListState.Loaded : PostsListState.Empty;
			}
			catch (Exception e)
			{
				ErrorMessage = $"Failed to load posts: {e.Message}";
				_logger.LogError(e, "Failed to load posts.");
				State = PostsListState.Error;
			}
		}

		[RelayCommand]
		private void OpenPost(PostSummaryResponse postSummary)
		{
			_navigationService.NavigateTo<PostContentViewModel>(postSummary.Slug);
		}

		public enum PostsListState
		{
			Loading,
			Error,
			Empty,
			Loaded
		}
	}
}