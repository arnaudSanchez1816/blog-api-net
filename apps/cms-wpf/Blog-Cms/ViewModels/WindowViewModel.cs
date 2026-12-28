namespace BlogCms.ViewModels
{
    using Services.Navigation;
    using Settings;

    public abstract class WindowViewModel : ViewModelBase, IPageViewModel
    {
        public abstract string Title { get; }

        public virtual WindowSettings WindowSettings
        {
            get => WindowSettings.Default;
        }

        public event Action<bool>? CloseRequested;

        protected void RequestClose(bool ignoreChanges = false)
        {
            CloseRequested?.Invoke(ignoreChanges);
        }
    }
}