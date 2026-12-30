namespace BlogCms.Services
{
    /// <summary>
    /// Interface used by singleton services that needs to run something during the application startup.
    /// </summary>
    public interface IStartupInitializer
    {
        void Initialize();
    }
}