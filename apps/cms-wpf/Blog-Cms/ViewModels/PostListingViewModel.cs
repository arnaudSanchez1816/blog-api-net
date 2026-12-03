namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Microsoft.Extensions.Logging;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class PostListingViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		private readonly IBlogApiService _service;
		private readonly ILogger<PostListingViewModel> _logger;

		[ObservableProperty]
		public partial ObservableCollection<PostSummaryResponse>? Posts { get; private set; }

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		[ObservableProperty]
		public partial PostsListState State { get; private set; }

		public PostListingViewModel(INavigationService navigationService, IBlogApiService service,
			ILogger<PostListingViewModel> logger)
		{
			_navigationService = navigationService;
			_service = service;
			_logger = logger;
			LoadPostsCommand.Execute(null);
		}

		[RelayCommand]
		private async Task LoadPosts()
		{
			ErrorMessage = null;
			State = PostsListState.Loading;
			try
			{
				GetPostsResponse getPostsResponse = await _service.GetPostsAsync();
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