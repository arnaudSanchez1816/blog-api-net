namespace BlogCms.Controls.DualPane
{
    using System.Windows;
    using System.Windows.Controls;

    public enum DualPaneMode
    {
        LeftOnly,
        Both,
        RightOnly
    }

    [TemplatePart(Name = PART_LEFT_COLUMN, Type = typeof(ColumnDefinition))]
    [TemplatePart(Name = PART_RIGHT_COLUMN, Type = typeof(ColumnDefinition))]
    public class DualPane : Control
    {
        private const string PART_LEFT_COLUMN = "PART_LeftColumn";
        private const string PART_RIGHT_COLUMN = "PART_RightColumn";

        private ColumnDefinition? _leftColumn;
        private ColumnDefinition? _rightColumn;
        private GridLength _savedLeftWidth = new GridLength(1, GridUnitType.Star);
        private GridLength _savedRightWidth = new GridLength(1, GridUnitType.Star);

        static DualPane()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DualPane),
                new FrameworkPropertyMetadata(typeof(DualPane)));
        }

        public static readonly DependencyProperty LeftContentProperty = DependencyProperty.Register(
            nameof(LeftContent),
            typeof(object),
            typeof(DualPane),
            new PropertyMetadata(null));

        public object? LeftContent
        {
            get => (object?)GetValue(LeftContentProperty);
            set => SetValue(LeftContentProperty, value);
        }

        public static readonly DependencyProperty RightContentProperty = DependencyProperty.Register(
            nameof(RightContent),
            typeof(object),
            typeof(DualPane),
            new PropertyMetadata(null));

        public object? RightContent
        {
            get => (object?)GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }

        public static readonly DependencyProperty PaneModeProperty = DependencyProperty.Register(
            nameof(PaneMode),
            typeof(DualPaneMode),
            typeof(DualPane),
            new PropertyMetadata(DualPaneMode.Both, OnModeChanged));

        public DualPaneMode PaneMode
        {
            get => (DualPaneMode)GetValue(PaneModeProperty);
            set => SetValue(PaneModeProperty, value);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _leftColumn = GetTemplateChild(PART_LEFT_COLUMN) as ColumnDefinition;
            _rightColumn = GetTemplateChild(PART_RIGHT_COLUMN) as ColumnDefinition;
            UpdateColumns();
        }

        private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DualPane pane = (DualPane)d;
            DualPaneMode oldMode = (DualPaneMode)e.OldValue;
            if (oldMode == DualPaneMode.Both)
            {
                pane.SaveSplitWidth();
            }

            pane.UpdateColumns();
        }

        private void UpdateColumns()
        {
            if (_leftColumn == null || _rightColumn == null)
            {
                return;
            }

            GridLength fill = new GridLength(1, GridUnitType.Star);
            GridLength none = new GridLength(0);

            switch (PaneMode)
            {
                case DualPaneMode.LeftOnly:
                    _leftColumn.Width = fill;
                    _rightColumn.Width = none;
                    break;
                case DualPaneMode.RightOnly:
                    _leftColumn.Width = none;
                    _rightColumn.Width = fill;
                    break;
                case DualPaneMode.Both:
                    _rightColumn.Width = _savedRightWidth;
                    _leftColumn.Width = _savedLeftWidth;
                    break;
            }
        }

        private void SaveSplitWidth()
        {
            if (_leftColumn == null || _rightColumn == null)
            {
                return;
            }

            _savedLeftWidth = _leftColumn.Width;
            _savedRightWidth = _rightColumn.Width;
        }
    }
}