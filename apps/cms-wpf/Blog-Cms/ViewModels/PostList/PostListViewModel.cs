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
    using Http;
    using Messages.Messengers;
    using Messages.Posts;
    using Services.Navigation;

    public delegate Task<ApiResult<GetPostsResponse>> FetchPostsDelegate(GetPostsFilterQuery filter,
        PaginationQuery pagination,
        CancellationToken ct);

    public delegate void OpenPostDelegate(PostSummaryResponse post);

    public sealed record PostListOptions
    {
        public int PageSize { get; init; } = PaginationQuery.DefaultPageSize;
        public PostSortOption SortBy { get; init; } = GetPostsFilterQuery.DefaultSortOption;
        public bool ShowUnpublished { get; init; }
    }

    public partial class PostListViewModel : ViewModelBase, IRecipient<PostCreatedMessage>,
        IRecipient<PostUpdatedMessage>, IRecipient<PostDeletedMessage>
    {
        private readonly FetchPostsDelegate _fetchPosts;
        private readonly IUserSessionMessenger _messenger;
        private readonly INavigationService _navigationService;
        private readonly OpenPostDelegate _openPostDelegate;
        private readonly PostListOptions _options;
        private bool _isStale = true;

        [ObservableProperty]
        public partial LoadState State { get; private set; }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public ObservableCollection<PostSummaryResponse> Posts { get; } = [];

        public PostListViewModel(FetchPostsDelegate fetchPosts, INavigationService navigationService,
            PostListOptions options, IUserSessionMessenger messenger, OpenPostDelegate openPostDelegate)
        {
            _fetchPosts = fetchPosts;
            _openPostDelegate = openPostDelegate;
            _navigationService = navigationService;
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
                PostSummaryResponse post = Posts[i];
                if (post.Id == updated.Id)
                {
                    Posts[i] = new PostSummaryResponse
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
            _isStale = false;
        }

        [RelayCommand]
        private async Task LoadPosts(CancellationToken ct)
        {
            ErrorMessage = null;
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
                State = LoadState.Error;
                ErrorMessage = getPostsResponse.Error.Message;
                return;
            }

            Posts.Clear();
            foreach (PostSummaryResponse post in getPostsResponse.Value.Posts)
            {
                Posts.Add(post);
            }

            State = Posts.Count > 0 ? LoadState.Loaded : LoadState.Empty;
        }

        [RelayCommand]
        private void OpenPost(PostSummaryResponse post)
        {
            _openPostDelegate.Invoke(post);
        }
    }
}