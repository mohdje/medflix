
using Medflix.Services;
using Medflix.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medflix.Controls.VideoPlayer
{
    public class VideoPlayerControls : ContentView
    {
        VideoTimeBar TimeBar;
        VideoTimeIndicator VideoTimeIndicator;
        ImageButton PlayPauseButton;
        ImageButton SubtitlesButton;
        ImageButton QualitiesButton;
        ImageButton ToggleFullscreenButton;

        public event EventHandler OnPlayPauseButtonClick;
        public event EventHandler OnSubtitlesButtonClick;
        public event EventHandler OnQualitiesButtonClick;
        public event EventHandler OnEnterFullscreenButtonClick;
        public event EventHandler OnExitFullscreenButtonClick;
        public event EventHandler OnTimeBarStartNavigating;
        public event EventHandler<double> OnTimeBarNavigated;
        public event EventHandler<bool> OnVisibilityChanged;

        public bool IsShown => this.Opacity == 1;

        public VideoPlayerControls()
        {
            Content = BuildContent();
        }

        private VerticalStackLayout BuildContent()
        {
            BuildControls();

            var buttonsLayout = new FlexLayout
            {
                HorizontalOptions = LayoutOptions.Fill,
                JustifyContent = Microsoft.Maui.Layouts.FlexJustify.SpaceBetween,
                Children =
                {
                     new StackLayout { PlayPauseButton },
                     new HorizontalStackLayout { SubtitlesButton, QualitiesButton, ToggleFullscreenButton }
                }
            };

            var mainLayout = new VerticalStackLayout
            {
                Padding = new Thickness(20),
                VerticalOptions = LayoutOptions.End,
                HorizontalOptions = LayoutOptions.Fill,
                Children =
                {
                    VideoTimeIndicator,
                    TimeBar,
                    buttonsLayout
                }
            };

            return mainLayout;
        }


        private void BuildControls()
        {
            TimeBar = new VideoTimeBar();
            TimeBar.OnNavigationStart += (s, timeInMs) =>
            {
                VideoTimeIndicator.Update(timeInMs);
                OnTimeBarStartNavigating?.Invoke(s, EventArgs.Empty);
            };

            TimeBar.OnNavigationPreview += (s, timeInMs) => VideoTimeIndicator.Update(timeInMs);

            TimeBar.OnNavigationEnd += (s, percentage) => OnTimeBarNavigated?.Invoke(s, percentage);

            VideoTimeIndicator = new VideoTimeIndicator();

            PlayPauseButton = new VideoPlayerControlButton(Icons.PauseIcon);
            PlayPauseButton.Clicked += (s, e) => OnPlayPauseButtonClick?.Invoke(this, EventArgs.Empty);

            SubtitlesButton = new VideoPlayerControlButton(Icons.SubtitlesIcon);
            SubtitlesButton.Clicked += (s, e) => OnSubtitlesButtonClick?.Invoke(this, EventArgs.Empty);

            QualitiesButton = new VideoPlayerControlButton(Icons.QualitiesIcon);
            QualitiesButton.Margin = new Thickness(30, 0, 0, 0);
            QualitiesButton.Clicked += (s, e) => OnQualitiesButtonClick?.Invoke(this, EventArgs.Empty);

            if (DeviceInfo.Current.Platform == DevicePlatform.WinUI)
            {
                ToggleFullscreenButton = new VideoPlayerControlButton(Icons.FullscreenIcon);
                ToggleFullscreenButton.Margin = new Thickness(30, 0, 0, 0);
                ToggleFullscreenButton.Clicked += (s, e) =>
                {
                    if ((ToggleFullscreenButton.Source as FileImageSource)?.File == (Icons.FullscreenIcon as FileImageSource)?.File)
                    {

                        ToggleFullscreenButton.Source = Icons.FullscreenExitIcon;
                        OnEnterFullscreenButtonClick?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        ToggleFullscreenButton.Source = Icons.FullscreenIcon;
                        OnExitFullscreenButtonClick?.Invoke(this, EventArgs.Empty);
                    }
                };
            }
        }

        public void NotifyTimeUpdated(long timeInMs, long totalTimeInMs)
        {
            VideoTimeIndicator.Update(timeInMs, totalTimeInMs);

            TimeBar.UpdateProgress(timeInMs, totalTimeInMs);

            if ((PlayPauseButton.Source as FileImageSource)?.File != (Icons.PauseIcon as FileImageSource)?.File)
                PlayPauseButton.Source = Icons.PauseIcon;
        }

        public void NotifyPaused()
        {
            PlayPauseButton.Source = Icons.PlayIcon;
        }

        public void DisableTimeBarNavigation()
        {
            TimeBar.IsEnabled = false;
        }

        public void SetSubtitlesButtonVisibility(bool visible)
        {
            SubtitlesButton.IsVisible = visible;
        }

        public async void Show()
        {
            if (IsShown)
                return;

            await this.FadeToAsync(1, 250, Easing.CubicOut);

            PlayPauseButton.IsEnabled = true;
            SubtitlesButton.IsEnabled = true;
            QualitiesButton.IsEnabled = true;
            TimeBar.IsEnabled = true;

            OnVisibilityChanged?.Invoke(this, true);
        }

        public async void Hide()
        {
            await this.FadeToAsync(0, 250, Easing.CubicOut);

            PlayPauseButton.IsEnabled = false;
            SubtitlesButton.IsEnabled = false;
            QualitiesButton.IsEnabled = false;
            DisableTimeBarNavigation();
            OnVisibilityChanged?.Invoke(this, false);
        }
    }
}
