namespace BlogCms.ViewModels.Dialogs
{
    using System.ComponentModel.DataAnnotations;
    using CommunityToolkit.Mvvm.ComponentModel;
    using Utils;

    public partial class EditPostTitleDialogViewModel : ViewModelBase, IDialogViewModel
    {
        // Validated on each change and not on submit like the pages: the dialog service only reads CanConfirm,
        // so it must be up to date before the user confirms
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = PostValidation.TITLE_REQUIRED_MESSAGE)]
        [MaxLength(PostValidation.TITLE_MAX_LENGTH)]
        public partial string PostTitle { get; set; }

        public string Title
        {
            get => "Edit title";
        }

        public string ConfirmText
        {
            get => "Apply";
        }

        public bool CanConfirm
        {
            get => !HasErrors;
        }

        public EditPostTitleDialogViewModel(string postTitle)
        {
            PostTitle = postTitle;
        }
    }
}