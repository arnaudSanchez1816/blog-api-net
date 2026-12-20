namespace BlogCms.Services.PostEditorLauncher
{
    using ViewModels;
    using WindowService;

    public class PostEditorLauncher : IPostEditorLauncher
    {
        private readonly Dictionary<Guid, IWindowHandle> _openEditors;
        private readonly IWindowService _windowService;

        public PostEditorLauncher(IWindowService windowService)
        {
            _windowService = windowService;
            _openEditors = [];
        }

        public void OpenNew()
        {
            _windowService.Show<PostEditorViewModel>();
        }

        public void Open(Guid postId)
        {
            if (_openEditors.TryGetValue(postId, out IWindowHandle? existing))
            {
                existing.Activate();
                return;
            }

            IWindowHandle handle = _windowService.Show<PostEditorViewModel>(postId);
            _openEditors[postId] = handle;
            handle.Closed += _ => _openEditors.Remove(postId);
        }
    }
}