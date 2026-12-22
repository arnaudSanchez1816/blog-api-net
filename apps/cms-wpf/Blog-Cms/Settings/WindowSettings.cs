namespace BlogCms.Settings
{
    using System.Windows;

    public class WindowSettings
    {
        public static readonly WindowSettings Default = new WindowSettings
        {
            Width = 1200,
            Height = 800,
            State = WindowState.Maximized
        };

        public double Width { get; set; }
        public double Height { get; set; }
        public WindowState State { get; set; }
    }
}