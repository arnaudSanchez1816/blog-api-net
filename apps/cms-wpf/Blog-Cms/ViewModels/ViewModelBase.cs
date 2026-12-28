namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.ComponentModel;

    public abstract class ViewModelBase : ObservableValidator, IDisposable
    {
        public virtual void Dispose()
        {
        }
    }
}