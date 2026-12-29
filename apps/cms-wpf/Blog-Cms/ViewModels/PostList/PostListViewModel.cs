namespace BlogCms.ViewModels.PostList
{
    using System.Collections.ObjectModel;
    using BlogApi.Contracts.V1.Requests;
    using BlogApi.Contracts.V1.Requests.Queries;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CommunityToolkit.Mvvm.Messaging;
    using Controls.StateContentPresenter;
    using Extensions;
    using Factory;
    using Http;
    using Messages.Messengers;
    using Messages.Posts;
    using Microsoft.Extensions.Logging;

    public delegate Task<ApiResult<GetPostsResponse>> FetchPostsDelegate(GetPostsFilterQuery filter,
        PaginationQuery pagination,
        CancellationToken ct);

    public delegate void ViewPostDelegate(PostSummaryResponse post);

    public delegate void EditPostDelegate(PostSummaryResponse post);

    public sealed record PostListOptions
    {
        public int PageSize { get; init; } = PaginationQuery.DefaultPageSize;
        public PostSortOption SortBy { get; init; } = GetPostsFilterQuery.DefaultSortOption;
        public bool ShowUnpublished { get; init; }
        public ViewPostDelegate? ViewPostHandler { get; init; }
        public EditPostDelegate? EditPostHandler { get; init; }
    }

    public partial class PostListViewModel : ViewModelBase, IRecipient<PostCreatedMessage>,
        IRecipient<PostUpdatedMessage>, IRecipient<PostDeletedMessage>
    {
        private readonly ILogger<PostListViewModel> _logger;
        private readonly FetchPostsDelegate _fetchPosts;
        private readonly IUserSessionMessenger _messenger;
        private readonly PostListOptions _options;
        private readonly IViewModelFactory _viewModelFactory;
        private bool _isStale = true;

        [ObservableProperty]
        public partial LoadState State { get; private set; }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public ObservableCollection<PostListItemViewModel> Posts { get; } = [];

        public bool CanViewPost
        {
            get => _options.ViewPostHandler is not null;
        }

        public bool CanEditPost
        {
            get => _options.EditPostHandler is not null;
        }

        public PostListViewModel(FetchPostsDelegate fetchPosts,
            PostListOptions options, IUserSessionMessenger messenger, IViewModelFactory viewModelFactory,
            ILogger<PostListViewModel> logger)
        {
            _fetchPosts = fetchPosts;
            _viewModelFactory = viewModelFactory;
            _logger = logger;
            _options = options;
            _messenger = messenger;
            _messenger.RegisterAll(this);
        }

        public void Receive(PostCreatedMessage message)
        {
            _isStale = true;
        }

        public void Receive(PostDeletedMessage message)
        {
            _isStale = true;
        }

        public void Receive(PostUpdatedMessage message)
        {
            PostResponse updated = message.Post;
            for (int i = 0; i < Posts.Count; i++)
            {
                PostListItemViewModel postViewModel = Posts[i];
                PostSummaryResponse post = postViewModel.Post;
                if (post.Id == updated.Id)
                {
                    Posts[i].Post = new PostSummaryResponse
                    {
                        Id = updated.Id,
                        Author = updated.Author,
                        CommentsCount = updated.CommentsCount,
                        Description = updated.Description,
                        PublishedAt = updated.PublishedAt,
                        ReadingTime = updated.ReadingTime,
                        Slug = updated.Slug,
                        Tags = updated.Tags,
                        Title = updated.Title
                    };
                    return;
                }
            }
        }

        public override void Dispose()
        {
            _messenger.UnregisterAll(this);
            base.Dispose();
        }

        public void LoadPosts()
        {
            if (!_isStale)
            {
                return;
            }

            LoadPostsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadPosts(CancellationToken ct)
        {
            ErrorMessage = null;
            _isStale = false;
            State = LoadState.Loading;
            ApiResult<GetPostsResponse> getPostsResponse = await _fetchPosts(new GetPostsFilterQuery
                {
                    SortBy = _options.SortBy,
                    IncludeUnpublished = _options.ShowUnpublished
                },
                new PaginationQuery
                {
                    PageSize = _options.PageSize
                },
                ct);

            if (!getPostsResponse.IsSuccess)
            {
                _isStale = true;
                State = LoadState.Error;
                ErrorMessage = getPostsResponse.Error.ToUserMessage();
                _logger.LogError("Failed to load posts : {ErrorKind} {ErrorMessage}",
                    getPostsResponse.Error.Kind,
                    getPostsResponse.Error.Message);
                return;
            }

            Posts.Clear();
            foreach (PostSummaryResponse post in getPostsResponse.Value.Posts)
            {
                Posts.Add(_viewModelFactory.Create<PostListItemViewModel>(post));
            }

            State = Posts.Count > 0 ? LoadState.Loaded : LoadState.Empty;
        }

        [RelayCommand]
        private void ViewPost(PostSummaryResponse post)
        {
            _options.ViewPostHandler?.Invoke(post);
        }

        [RelayCommand]
        private void EditPost(PostSummaryResponse post)
        {
            _options.EditPostHandler?.Invoke(post);
        }
    }
}