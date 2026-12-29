namespace BlogCms.ViewModels
{
    using System.Globalization;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Controls.StateContentPresenter;
    using Extensions;
    using Http;
    using Http.Clients;
    using Microsoft.Extensions.Logging;
    using Services.Navigation;

    public partial class PostContentViewModel : NavigationPageViewModel
    {
        private readonly IBlogApiClient _apiClient;
        private readonly ILogger<PostContentViewModel> _logger;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Title), nameof(Body), nameof(PublicationDate), nameof(ReadingTime))]
        public partial PostResponse? PostDetails { get; private set; }

        public override string Title
        {
            get => PostDetails?.Title ?? string.Empty;
        }

        public string Body
        {
            get => PostDetails?.Body ?? string.Empty;
        }

        public string PublicationDate
        {
            get => PostDetails is null
                ? string.Empty
                : PostDetails.PublishedAt?.ToString("MMM d, yyyy", CultureInfo.InvariantCulture) ?? "Unpublished";
        }

        public string ReadingTime
        {
            get => PostDetails is null ? string.Empty : $"{PostDetails.ReadingTime} min read";
        }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        [ObservableProperty]
        public partial LoadState State { get; private set; }

        public PostContentViewModel(IBlogApiClient apiClient, string postSlug, ILogger<PostContentViewModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
            LoadPostDetailsCommand.Execute(postSlug);
        }

        [RelayCommand]
        private async Task LoadPostDetails(string slug)
        {
            State = LoadState.Loading;
            ErrorMessage = null;
            ApiResult<PostResponse> result = await _apiClient.GetPostAsync(slug);
            if (result.IsSuccess == false)
            {
                State = LoadState.Error;
                ErrorMessage = ToPostUserMessage(result.Error);
                _logger.LogError("Failed to load post {Slug} : {ErrorKind} {ErrorMessage}",
                    slug,
                    result.Error.Kind,
                    result.Error.Message);
                return;
            }

            State = LoadState.Loaded;
            PostDetails = result.Value;
        }

        private static string ToPostUserMessage(ApiError error)
        {
            return error.Kind switch
            {
                ApiErrorKind.NotFound => "This post no longer exists.",
                _ => error.ToUserMessage()
            };
        }
    }
}