namespace BlogCms.Services.WindowService
{
    public interface ICloseGuard
    {
        bool HasUnsavedChanges { get; }
        Task<bool> ConfirmCloseAsync();
    }
}