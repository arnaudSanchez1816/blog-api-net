namespace BlogCms.ViewModels
{
    using System.Globalization;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Controls.StateContentPresenter;
    using Http;
    using Http.Clients;
    using Services.Navigation;

    public partial class PostContentViewModel : NavigationPageViewModel
    {
        private readonly IBlogApiClient _apiClient;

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

        public PostContentViewModel(IBlogApiClient apiClient, string postSlug)
        {
            _apiClient = apiClient;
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
                ErrorMessage = result.Error.Message;
            }
            else
            {
                State = LoadState.Loaded;
                PostDetails = result.Value;
            }
        }
    }
}