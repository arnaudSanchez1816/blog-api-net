namespace BlogCms.Services.WindowService
{
    using ViewModels;

    public interface IWindowService
    {
        public IEnumerable<IWindowHandle> OpenedWindows { get; }

        IWindowHandle Show<TViewModel>(params object[] args) where TViewModel : WindowViewModel;
    }
}