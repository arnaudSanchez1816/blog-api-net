namespace BlogCms.Controls.StateContentPresenter
{
    using System.Windows;
    using System.Windows.Controls;

    public enum LoadState
    {
        Loading,
        Error,
        Empty,
        Loaded
    }

    public partial class StateContentPresenter : ContentControl
    {
        static StateContentPresenter()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(StateContentPresenter),
                new FrameworkPropertyMetadata(typeof(StateContentPresenter)));
        }

        public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
            nameof(State),
            typeof(LoadState),
            typeof(StateContentPresenter),
            new PropertyMetadata(LoadState.Loading));

        public LoadState State
        {
            get => (LoadState)GetValue(StateProperty);
            set => SetValue(StateProperty, value);
        }

        public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(
            nameof(ErrorMessage),
            typeof(string),
            typeof(StateContentPresenter),
            new PropertyMetadata(null));

        public string? ErrorMessage
        {
            get => (string)GetValue(ErrorMessageProperty);
            set => SetValue(ErrorMessageProperty, value);
        }

        public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(
            nameof(EmptyText),
            typeof(string),
            typeof(StateContentPresenter),
            new PropertyMetadata("Nothing to show."));

        public string EmptyText
        {
            get => (string)GetValue(EmptyTextProperty);
            set => SetValue(EmptyTextProperty, value);
        }
    }
}