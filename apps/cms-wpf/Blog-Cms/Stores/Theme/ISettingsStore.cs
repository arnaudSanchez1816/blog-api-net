namespace BlogCms.Stores.Tags.Settings
{
    using BlogCms.Settings;

    public interface ISettingsStore
    {
        AppSettings Current { get; }

        bool Save(AppSettings newSettings);
    }
}