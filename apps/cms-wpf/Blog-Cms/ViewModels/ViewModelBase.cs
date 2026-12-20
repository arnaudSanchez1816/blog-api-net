namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.ComponentModel;

    public abstract class ViewModelBase : ObservableObject, IDisposable
    {
        public virtual void Dispose()
        {
        }
    }
}