namespace BlogCms.ViewModels
{
    using Services.Navigation;

    public abstract class WindowViewModel : ViewModelBase, IPageViewModel
    {
        public abstract string Title { get; }
    }
}