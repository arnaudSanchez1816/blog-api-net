namespace BlogCms.Views
{
    using ViewModels;

    public interface IView<out TViewModel> where TViewModel : ViewModelBase
    {
        TViewModel? ViewModel { get; }
    }
}