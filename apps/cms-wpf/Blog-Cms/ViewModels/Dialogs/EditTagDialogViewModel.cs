namespace BlogCms.ViewModels.Dialogs
{
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;

    public partial class EditTagDialogViewModel : ViewModelBase, IDialogViewModel
    {
        private readonly string _originalName;
        private readonly TagResponse _tag;

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        public partial string TagName { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        public partial string TagSlug { get; set; }

        public bool HasErrorMessage
        {
            get => !string.IsNullOrEmpty(ErrorMessage);
        }

        public string Title
        {
            get => $"Edit Tag: {_originalName}";
        }

        public string ConfirmText
        {
            get => "Edit";
        }

        public bool CanConfirm
        {
            get => !string.IsNullOrEmpty(TagName) && !string.IsNullOrEmpty(TagSlug);
        }

        public EditTagDialogViewModel(TagResponse tag)
        {
            _tag = tag;
            _originalName = tag.Name;
            TagName = tag.Name;
            TagSlug = tag.Slug;
        }
    }
}