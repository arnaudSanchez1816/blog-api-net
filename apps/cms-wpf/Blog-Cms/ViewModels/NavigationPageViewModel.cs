namespace BlogCms.ViewModels
{
    using Services.Navigation;

    public abstract class NavigationPageViewModel : ViewModelBase, INavigationAware, IPageViewModel
    {
        public abstract string Title { get; }

        public virtual void OnNavigatedTo()
        {
        }
    }
}