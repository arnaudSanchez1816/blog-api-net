namespace BlogCms.Services.ThemeService
{
    public enum AppTheme
    {
        System,
        Light,
        Dark
    }

    public interface IThemeService
    {
        public AppTheme CurrentTheme { get; }

        public void SetTheme(AppTheme theme);
    }
}