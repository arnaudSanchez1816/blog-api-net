namespace BlogCms.ViewModels.PostList
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Services.Navigation;

	public delegate Task<GetPostsResponse> FetchPostsDelegate(GetPostsFilterQuery filter, PaginationQuery pagination,
		CancellationToken ct);

	public sealed record PostListOptions
	{
		public int PageSize { get; init; } = PaginationQuery.DefaultPageSize;
		public PostSortOption SortBy { get; init; } = GetPostsFilterQuery.DefaultSortOption;
		public bool ShowUnpublished { get; init; }
	}

	public partial class PostListViewModel : ViewModelBase
	{
		private readonly FetchPostsDelegate _fetchPosts;
		private readonly PostListOptions _options;
		private readonly INavigationService _navigationService;

		[ObservableProperty]
		public partial PostListState State { get; private set; }

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		public ObservableCollection<PostSummaryResponse> Posts { get; } = [];

		public PostListViewModel(FetchPostsDelegate fetchPosts, INavigationService navigationService,
			PostListOptions options)
		{
			_fetchPosts = fetchPosts;
			_navigationService = navigationService;
			_options = options;
		}

		[RelayCommand]
		private async Task LoadPosts(CancellationToken ct)
		{
			ErrorMessage = null;
			State = PostListState.Loading;
			try
			{
				GetPostsResponse getPostsResponse = await _fetchPosts(new GetPostsFilterQuery
					{
						SortBy = _options.SortBy,
						IncludeUnpublished = _options.ShowUnpublished
					},
					new PaginationQuery
					{
						PageSize = _options.PageSize
					},
					ct);
				Posts.Clear();
				foreach (PostSummaryResponse post in getPostsResponse.Posts)
				{
					Posts.Add(post);
				}

				State = Posts.Count > 0 ? PostListState.Loaded : PostListState.Empty;
			}
			catch (Exception)
			{
				State = PostListState.Error;
				ErrorMessage = "Failed to load posts";
			}
		}

		[RelayCommand]
		private void OpenPost(PostSummaryResponse post)
		{
			_navigationService.NavigateTo<PostContentViewModel>(post.Slug);
		}

		public enum PostListState
		{
			Loading,
			Loaded,
			Empty,
			Error
		}
	}
}