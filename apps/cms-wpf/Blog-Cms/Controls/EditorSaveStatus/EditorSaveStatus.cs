namespace BlogCms.Controls.EditorSaveStatus
{
    using System.Diagnostics;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Threading;

    public enum EditorSaveState
    {
        None,
        Dirty,
        Saving,
        Failed,
        Saved
    }

    public class EditorSaveStatus : Control
    {
        private DispatcherTimer? _updateStatusTimer;

        public EditorSaveState State
        {
            get => (EditorSaveState)GetValue(StateProperty);
            set => SetValue(StatePropertyKey, value);
        }

        public string? StatusText
        {
            get => (string?)GetValue(StatusTextProperty);
            set => SetValue(StatusTextPropertyKey, value);
        }

        public bool IsSaving
        {
            get => (bool)GetValue(IsSavingProperty);
            set => SetValue(IsSavingProperty, value);
        }

        public bool HasUnsavedChanges
        {
            get => (bool)GetValue(HasUnsavedChangesProperty);
            set => SetValue(HasUnsavedChangesProperty, value);
        }

        public DateTimeOffset? LastSavedAt
        {
            get => (DateTimeOffset?)GetValue(LastSavedAtProperty);
            set => SetValue(LastSavedAtProperty, value);
        }

        public string? ErrorMessage
        {
            get => (string?)GetValue(ErrorMessageProperty);
            set => SetValue(ErrorMessageProperty, value);
        }

        public string? ErrorDetails
        {
            get => (string?)GetValue(ErrorDetailsProperty);
            set => SetValue(ErrorDetailsProperty, value);
        }

        static EditorSaveStatus()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(EditorSaveStatus),
                new FrameworkPropertyMetadata(typeof(EditorSaveStatus)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _updateStatusTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            _updateStatusTimer.Tick += OnUpdateStatusTimerTick;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnUpdateStatusTimerTick(object? sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            Unloaded -= OnUnloaded;
            _updateStatusTimer?.Stop();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            _updateStatusTimer?.Start();
        }

        private static void OnEditorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            EditorSaveStatus editorSaveStatus = (EditorSaveStatus)d;
            editorSaveStatus.UpdateStatus();
        }

        private string LastSavedAtToString()
        {
            if (LastSavedAt == null)
            {
                return string.Empty;
            }

            TimeSpan? timeDiff = DateTimeOffset.UtcNow - LastSavedAt;
            if (timeDiff == null)
            {
                throw new UnreachableException();
            }

            return timeDiff.Value.TotalMinutes switch
            {
                < 1 => "just now",
                < 60 => $"{(int)timeDiff.Value.TotalMinutes} min ago",
                _ => LastSavedAt.Value.Date == DateTimeOffset.Now.Date
                    ? $"at {LastSavedAt:HH:mm}"
                    : $"on {LastSavedAt:d}"
            };
        }

        private void UpdateStatus()
        {
            if (IsSaving)
            {
                State = EditorSaveState.Saving;
                StatusText = "Saving...";
                return;
            }

            if (ErrorMessage != null)
            {
                State = EditorSaveState.Failed;
                StatusText = $"Save failed: {ErrorMessage}";
                return;
            }

            if (HasUnsavedChanges)
            {
                State = EditorSaveState.Dirty;

                StatusText = "Unsaved changes";
                if (LastSavedAt != null)
                {
                    StatusText += $" · last saved {LastSavedAtToString()}";
                }

                return;
            }

            if (LastSavedAt != null)
            {
                State = EditorSaveState.Saved;
                StatusText = $"Saved · {LastSavedAtToString()}";
                _updateStatusTimer?.Stop();
                _updateStatusTimer?.Start();
                return;
            }

            _updateStatusTimer?.Stop();
            State = EditorSaveState.None;
            StatusText = null;
        }

        #region Dependency Properties
        #region Readonly
        private static readonly DependencyPropertyKey StatePropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(State),
            typeof(EditorSaveState),
            typeof(EditorSaveStatus),
            new PropertyMetadata(EditorSaveState.None));

        public static readonly DependencyProperty StateProperty = StatePropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey StatusTextPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(StatusText),
            typeof(string),
            typeof(EditorSaveStatus),
            new PropertyMetadata(null));

        public static readonly DependencyProperty StatusTextProperty = StatusTextPropertyKey.DependencyProperty;

        public static readonly DependencyProperty IsSavingProperty = DependencyProperty.Register(
            nameof(IsSaving),
            typeof(bool),
            typeof(EditorSaveStatus),
            new PropertyMetadata(false, OnEditorPropertyChanged));
        #endregion

        #region Editor Properties
        public static readonly DependencyProperty HasUnsavedChangesProperty = DependencyProperty.Register(
            nameof(HasUnsavedChanges),
            typeof(bool),
            typeof(EditorSaveStatus),
            new PropertyMetadata(false, OnEditorPropertyChanged));

        public static readonly DependencyProperty LastSavedAtProperty = DependencyProperty.Register(
            nameof(LastSavedAt),
            typeof(DateTimeOffset?),
            typeof(EditorSaveStatus),
            new PropertyMetadata(null, OnEditorPropertyChanged));

        public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(
            nameof(ErrorMessage),
            typeof(string),
            typeof(EditorSaveStatus),
            new PropertyMetadata(null, OnEditorPropertyChanged));

        public static readonly DependencyProperty ErrorDetailsProperty = DependencyProperty.Register(
            nameof(ErrorDetails),
            typeof(string),
            typeof(EditorSaveStatus),
            new PropertyMetadata(null, OnEditorPropertyChanged));
        #endregion
        #endregion
    }
}