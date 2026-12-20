namespace BlogCms.Services.Navigation
{
    /// <summary>
    /// For View models created in the NavigationService.
    /// </summary>
    public interface INavigationAware
    {
        /// <summary>
        /// Called when a view model is navigated to in the NavigationService
        /// </summary>
        void OnNavigatedTo();
    }
}