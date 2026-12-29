namespace BlogCms.ViewModels.Dialogs
{
    using System.ComponentModel.DataAnnotations;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using Utils;

    public partial class EditTagDialogViewModel : ViewModelBase, IDialogViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = TagValidation.NAME_REQUIRED_MESSAGE)]
        [MaxLength(TagValidation.NAME_MAX_LENGTH)]
        public partial string TagName { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = TagValidation.SLUG_REQUIRED_MESSAGE)]
        [MaxLength(TagValidation.SLUG_MAX_LENGTH)]
        [RegularExpression(TagValidation.SLUG_PATTERN, ErrorMessage = TagValidation.SLUG_FORMAT_MESSAGE)]
        public partial string TagSlug { get; set; }

        public string Title
        {
            get => "Edit tag";
        }

        public string ConfirmText
        {
            get => "Save";
        }

        public bool CanConfirm
        {
            get => !HasErrors;
        }

        [ObservableProperty]
        public partial string? ErrorMessage { get; set; }

        public EditTagDialogViewModel(TagResponse tag)
        {
            TagName = tag.Name;
            TagSlug = tag.Slug;
        }
    }
}