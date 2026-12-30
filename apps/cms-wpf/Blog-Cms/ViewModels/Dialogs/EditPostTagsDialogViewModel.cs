namespace BlogCms.ViewModels.Dialogs
{
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using BlogApi.Contracts.V1.Responses;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Controls.StateContentPresenter;
    using Extensions;
    using Http;
    using Stores.Tags;

    public partial class EditPostTagsDialogViewModel : ViewModelBase, IDialogViewModel
    {
        private readonly ITagStore _tagStore;
        private readonly HashSet<Guid> _selectedTagIds;

        public string Title
        {
            get => "Edit tags";
        }

        public string ConfirmText
        {
            get => "Apply";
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

        public EditPostTagsDialogViewModel(IReadOnlySet<Guid> initialSelectedTags, ITagStore tagStore)
        {
            _tagStore = tagStore;
            _selectedTagIds = new HashSet<Guid>(initialSelectedTags);
            SelectedTags = new ObservableCollection<TagResponse>();
            AvailableTags = new ObservableCollection<TagResponse>();
            LoadTagsCommand.Execute(null);
        }

        private void OnTagsStoreCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                {
                    if (e.NewItems != null)
                    {
                        foreach (TagResponse tag in e.NewItems)
                        {
                            AddTag(tag);
                        }
                    }

                    break;
                }
                case NotifyCollectionChangedAction.Remove:
                    if (e.OldItems != null)
                    {
                        foreach (TagResponse tag in e.OldItems)
                        {
                            // Should be the same instances
                            AvailableTags.Remove(tag);
                            SelectedTags.Remove(tag);
                            _selectedTagIds.Remove(tag.Id);
                        }
                    }

                    break;
                case NotifyCollectionChangedAction.Replace:
                {
                    TagResponse oldTag = (TagResponse)e.OldItems![0]!;
                    TagResponse newTag = (TagResponse)e.NewItems![0]!;
                    ReplaceIn(AvailableTags, oldTag, newTag);
                    ReplaceIn(SelectedTags, oldTag, newTag);
                    break;
                }
                case NotifyCollectionChangedAction.Reset:
                    AvailableTags.Clear();
                    SelectedTags.Clear();
                    break;
            }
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
                AddTag(tag);
            }

            _tagStore.Tags.RegisterCollectionChanged(OnTagsStoreCollectionChanged);
            State = LoadState.Loaded;
        }

        [RelayCommand]
        private void SelectTag(TagResponse tag)
        {
            if (AvailableTags.Remove(tag))
            {
                SelectedTags.Add(tag);
                _selectedTagIds.Add(tag.Id);
            }
        }

        [RelayCommand]
        private void DeselectTag(TagResponse tag)
        {
            if (SelectedTags.Remove(tag))
            {
                AvailableTags.Add(tag);
                _selectedTagIds.Remove(tag.Id);
            }
        }

        private void AddTag(TagResponse tag)
        {
            if (_selectedTagIds.Contains(tag.Id))
            {
                SelectedTags.Add(tag);
            }
            else
            {
                AvailableTags.Add(tag);
            }
        }

        public override void Dispose()
        {
            _tagStore.Tags.UnregisterCollectionChanged(OnTagsStoreCollectionChanged);
            base.Dispose();
        }

        private static void ReplaceIn(ObservableCollection<TagResponse> list, TagResponse oldTag, TagResponse newTag)
        {
            // index of should be fine since these are small collections
            int indexOf = list.IndexOf(oldTag);
            if (indexOf >= 0)
            {
                list[indexOf] = newTag;
            }
        }
    }
}