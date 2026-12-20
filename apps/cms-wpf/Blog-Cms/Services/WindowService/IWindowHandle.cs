namespace BlogCms.Services.WindowService
{
    using ViewModels;

    public delegate void OnWindowClosedEventHandler(object sender);

    public interface IWindowHandle
    {
        bool HasUnsavedChanges { get; }
        WindowViewModel ViewModel { get; }
        bool IsClosed { get; }

        event OnWindowClosedEventHandler? Closed;

        void Activate();
        void Close(bool ignoreChanges = false);
    }
}