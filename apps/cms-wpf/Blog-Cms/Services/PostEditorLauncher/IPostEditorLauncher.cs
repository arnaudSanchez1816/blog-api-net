namespace BlogCms.Services.PostEditorLauncher
{
    public interface IPostEditorLauncher
    {
        public void OpenNew();
        public void Open(Guid postId);
    }
}