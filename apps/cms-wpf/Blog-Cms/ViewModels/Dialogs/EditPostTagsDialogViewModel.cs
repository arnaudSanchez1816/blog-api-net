namespace BlogCms.ViewModels.Dialogs
{
    using System.Collections.ObjectModel;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CommunityToolkit.Mvvm.Messaging;
    using Controls.StateContentPresenter;
    using Http;
    using Messages.Tags;
    using Stores;

    public partial class EditPostTagsDialogViewModel : ViewModelBase, IDialogViewModel
    {
        private readonly ITagStore _tagStore;
        private readonly HashSet<Guid> _initialSelectedTags;

        public string Title
        {
            get => "Manage Tags";
        }

        public string ConfirmText
        {
            get => "Confirm";
        }

        public bool CanConfirm
        {
            get => State == LoadState.Loaded;
        }

        public ObservableCollection<TagResponse> SelectedTags { get; }

        public ObservableCollection<TagResponse> AvailableTags { get; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfirm))]
        public partial LoadState State { get; private set; }

        [ObservableProperty]
        public partial string? ErrorMessage { get; private set; }

        public EditPostTagsDialogViewModel(List<TagResponse> initialSelectedTags, ITagStore tagStore)
        {
            _tagStore = tagStore;
            _initialSelectedTags = initialSelectedTags.Select(t => t.Id).ToHashSet();
            SelectedTags = new ObservableCollection<TagResponse>();
            AvailableTags = new ObservableCollection<TagResponse>();
            LoadTagsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadTags(CancellationToken ct)
        {
            State = LoadState.Loading;
            ErrorMessage = null;
            ApiResult result = await _tagStore.LoadAsync(ct: ct);
            if (result.IsSuccess == false)
            {
                State = LoadState.Error;
                ErrorMessage = result.Error.Message;
                return;
            }

            foreach (TagResponse tag in _tagStore.Tags)
            {
                if (_initialSelectedTags.Contains(tag.Id))
                {
                    SelectedTags.Add(tag);
                }
                else
                {
                    AvailableTags.Add(tag);
                }
            }

            State = LoadState.Loaded;
        }

        [RelayCommand]
        private void SelectTag(TagResponse tag)
        {
            if (AvailableTags.Remove(tag))
            {
                SelectedTags.Add(tag);
            }
        }

        [RelayCommand]
        private void DeselectTag(TagResponse tag)
        {
            if (SelectedTags.Remove(tag))
            {
                AvailableTags.Add(tag);
            }
        }
    }
}