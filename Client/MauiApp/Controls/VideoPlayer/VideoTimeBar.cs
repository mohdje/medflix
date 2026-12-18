
using Medflix.Services;
using Microsoft.Maui.Controls.Shapes;

namespace Medflix.Controls.VideoPlayer
{
    public class VideoTimeBar : ContentView
    {
        public event EventHandler<long> OnNavigationStart;
        public event EventHandler<long> OnNavigationPreview;
        public event EventHandler<double> OnNavigationEnd;

        public new bool IsEnabled
        {
            get
            {
                return Slider.IsEnabled;
            }
            set
            {
                Slider.IsEnabled = value;
            }
        }

        Border Container;
        Slider Slider;

        long totalDurationInMs;
        long navigationAmountInMs = 10000; //navigate 10 seconds per left/right button click
        double pourcentNavigation => totalDurationInMs > 0 ? (double)navigationAmountInMs / totalDurationInMs : 0;

        bool isUserManipulating;
        bool isUpdatingSlider;
        CancellationTokenSource pendingNavigationEndCancellation;

        public VideoTimeBar()
        {
            Slider = new Slider
            {
                Minimum = 0,
                Maximum = 1,
                Value = 0,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Center,
                HeightRequest = 40,
                Style = CreateSliderStyle(),
            };
            Slider.DragStarted += OnSliderDragStarted;
            Slider.DragCompleted += OnSliderDragCompleted;
            Slider.ValueChanged += OnSliderValueChanged;
            Slider.Focused += OnSliderFocused;
            Slider.Unfocused += OnSliderUnfocused;

            Container = new Border
            {
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 10
                },
                StrokeThickness = 0,
                Padding = new Thickness(0),
                Content = Slider
            };
            Content = Container;
        }

        private static Style CreateSliderStyle()
        {
            var style = new Style(typeof(Slider));
            style.Setters.Add(new Setter { Property = Slider.MinimumTrackColorProperty, Value = Brush.Red.Color });
            style.Setters.Add(new Setter { Property = Slider.MaximumTrackColorProperty, Value = Brush.Gray.Color.WithAlpha(0.5f) });
            style.Setters.Add(new Setter { Property = Slider.ThumbColorProperty, Value = Brush.White.Color });

            var commonStates = new VisualStateGroup();
            commonStates.States.Add(new VisualState { Name = "Normal" });

            var disabledState = new VisualState { Name = "Disabled" };
            disabledState.Setters.Add(new Setter { Property = Slider.MinimumTrackColorProperty, Value = Brush.Gray.Color.WithAlpha(0.6f) });
            disabledState.Setters.Add(new Setter { Property = Slider.MaximumTrackColorProperty, Value = Brush.Gray.Color.WithAlpha(0.3f) });
            disabledState.Setters.Add(new Setter { Property = Slider.ThumbColorProperty, Value = Brush.Gray.Color.WithAlpha(0.6f) });
            commonStates.States.Add(disabledState);

            var visualStateGroups = new VisualStateGroupList { commonStates };
            style.Setters.Add(new Setter { Property = VisualStateManager.VisualStateGroupsProperty, Value = visualStateGroups });

            return style;
        }

        private void OnSliderDragStarted(object? sender, EventArgs e)
        {
            CancelPendingNavigationEnd();

            isUserManipulating = true;
            OnNavigationStart?.Invoke(this, (long)(Slider.Value * totalDurationInMs));
        }

        private void OnSliderDragCompleted(object? sender, EventArgs e)
        {
            isUserManipulating = false;
            CommitNavigation();
        }

        private void OnSliderValueChanged(object? sender, ValueChangedEventArgs e)
        {
            if (isUpdatingSlider)
                return;

            if (isUserManipulating)
            {
                OnNavigationPreview?.Invoke(this, (long)(e.NewValue * totalDurationInMs));
                return;
            }

            // The value changed without a drag (track tap, keyboard or remote input), so commit the seek.
            CommitNavigation();
        }

        private void CommitNavigation()
        {
            OnNavigationEnd?.Invoke(this, Slider.Value);
        }

        private void SetSliderValue(double value)
        {
            isUpdatingSlider = true;
            Slider.Value = Math.Clamp(value, Slider.Minimum, Slider.Maximum);
            isUpdatingSlider = false;
        }

        private void CancelPendingNavigationEnd()
        {
            pendingNavigationEndCancellation?.Cancel();
            pendingNavigationEndCancellation = null;
        }

        private void OnSliderFocused(object? sender, FocusEventArgs e)
        {
            Container.BackgroundColor = Brush.DarkGray.Color.WithAlpha(0.4f);

            RemoteCommandActionNotifier.Instance.PreventRightButton = true;
            RemoteCommandActionNotifier.Instance.PreventLeftButton = true;
            RemoteCommandActionNotifier.Instance.OnLeftButtonPressed += OnLeftButtonPressed;
            RemoteCommandActionNotifier.Instance.OnRightButtonPressed += OnRightButtonPressed;
        }

        private void OnSliderUnfocused(object? sender, FocusEventArgs e)
        {
            Container.BackgroundColor = Brush.Transparent.Color;

            RemoteCommandActionNotifier.Instance.PreventLeftButton = false;
            RemoteCommandActionNotifier.Instance.PreventRightButton = false;
            RemoteCommandActionNotifier.Instance.OnLeftButtonPressed -= OnLeftButtonPressed;
            RemoteCommandActionNotifier.Instance.OnRightButtonPressed -= OnRightButtonPressed;
        }

        private async void OnLeftButtonPressed(object? sender, EventArgs e)
        {
            await NavigateAsync(-pourcentNavigation);
        }

        private async void OnRightButtonPressed(object? sender, EventArgs e)
        {
            await NavigateAsync(pourcentNavigation);
        }

        private async Task NavigateAsync(double offset)
        {
            if (totalDurationInMs <= 0)
                return;

            isUserManipulating = true;
            SetSliderValue(Slider.Value + offset);

            var navigationTimeInMs = (long)(Slider.Value * totalDurationInMs);
            OnNavigationStart?.Invoke(this, navigationTimeInMs);

            CancelPendingNavigationEnd();
            var cancellation = new CancellationTokenSource();
            pendingNavigationEndCancellation = cancellation;

            try
            {
                await Task.Delay(2500, cancellation.Token);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            if (pendingNavigationEndCancellation != cancellation)
                return;

            pendingNavigationEndCancellation = null;
            isUserManipulating = false;
            CommitNavigation();
        }

        public void UpdateProgress(long timeInMs, long totalTimeInMs)
        {
            if (totalTimeInMs <= 0)
                return;

            totalDurationInMs = totalTimeInMs;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (isUserManipulating)
                    return;

                SetSliderValue(timeInMs / (double)totalTimeInMs);
            });
        }
    }
}
