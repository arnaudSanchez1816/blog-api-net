namespace BlogCms.Stores.Settings
{
    using BlogCms.Settings;

    public interface ISettingsStore
    {
        AppSettings Current { get; }

        bool Save(AppSettings newSettings);
    }
}