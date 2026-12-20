namespace BlogCms.ViewModels.Dialogs
{
    using CommunityToolkit.Mvvm.ComponentModel;

    public partial class EditPostTitleDialogViewModel : ViewModelBase, IDialogViewModel
    {
        private readonly string _originalTitle;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        public partial string PostTitle { get; set; }

        public string Title
        {
            get => $"Edit Post Title: {_originalTitle}";
        }

        public string ConfirmText
        {
            get => "Edit";
        }

        public bool CanConfirm
        {
            get => string.IsNullOrEmpty(PostTitle) == false;
        }

        public EditPostTitleDialogViewModel(string postTitle)
        {
            _originalTitle = postTitle;
            PostTitle = postTitle;
        }
    }
}