namespace BlogCms.ViewModels.PostList
{
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;

    public partial class PostListItemViewModel : ViewModelBase
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Description))]
        public partial PostSummaryResponse Post { get; set; }

        [ObservableProperty]
        public partial bool IsExpanded { get; set; }

        /// <summary>
        /// Description of the post on a single line: line breaks and repeated spaces are replaced by one space.
        /// </summary>
        public string Description
        {
            // A null separator splits on any whitespace, line breaks included
            get => string.Join(' ', Post.Description.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        public PostListItemViewModel(PostSummaryResponse post)
        {
            Post = post;
        }
    }
}