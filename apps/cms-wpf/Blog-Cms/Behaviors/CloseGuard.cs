namespace BlogCms.Behaviors
{
    using System.ComponentModel;
    using System.Windows;
    using Services.WindowService;

    // Custom behaviors reference, useful to add behaviors to a wpf controls that you can't or don't want to subclass.
    // In this case, the Window class.

    /// <summary>
    /// Asks the window's DataContext (if it is an ICloseGuard) to confirm before the window closes.
    /// Usage: behaviors:CloseGuard.IsEnabled="True" on a Window.
    /// </summary>
    public static class CloseGuard
    {
        public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(CloseGuard),
            new PropertyMetadata(false, OnIsEnabledChanged));

        // Private per window state
        // If true, the close operation is confirmed
        private static readonly DependencyProperty IsCloseConfirmedProperty =
            DependencyProperty.RegisterAttached(
                "IsCloseConfirmed",
                typeof(bool),
                typeof(CloseGuard),
                new PropertyMetadata(false));

        public static bool GetIsEnabled(Window window)
        {
            return (bool)window.GetValue(IsEnabledProperty);
        }

        public static void SetIsEnabled(Window window, bool value)
        {
            window.SetValue(IsEnabledProperty, value);
        }

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Window window)
            {
                throw new InvalidOperationException($"{nameof(CloseGuard)} can only be attached to a Window.");
            }

            // unsubscribe to avoid duplicate subscription
            window.Closing -= OnWindowClosing;
            if ((bool)e.NewValue)
            {
                window.Closing += OnWindowClosing;
            }
        }

        private static bool GetIsCloseConfirmed(Window window)
        {
            return (bool)window.GetValue(IsCloseConfirmedProperty);
        }

        private static void SetIsCloseConfirmed(Window window, bool value)
        {
            window.SetValue(IsCloseConfirmedProperty, value);
        }

        public static void ForceClose(Window window)
        {
            SetIsCloseConfirmed(window, true);
            window.Close();
        }

        private static async void OnWindowClosing(object? sender, CancelEventArgs e)
        {
            Window window = (Window)sender!;
            if (e.Cancel
                || GetIsCloseConfirmed(window)
                || window.DataContext is not ICloseGuard { HasUnsavedChanges: true } guard)
            {
                return;
            }

            e.Cancel = true;
            if (await guard.ConfirmCloseAsync())
            {
                SetIsCloseConfirmed(window, true);
                await window.Dispatcher.InvokeAsync(window.Close);
            }
        }
    }
}