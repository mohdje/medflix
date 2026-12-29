using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using Google.Android.Material.BottomNavigation;
using Medflix.Services;
using System.Diagnostics;

namespace Medflix
{

    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, Exported = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]

    [IntentFilter(new[] { "android.intent.action.MAIN" }, Categories = new[] { "android.intent.category.LEANBACK_LAUNCHER", "android.intent.category.LAUNCHER" })]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Window.SetNavigationBarColor(Android.Graphics.Color.Black);
        }

        public override bool OnTouchEvent(MotionEvent? e)
        {
            RemoteCommandActionNotifier.Instance.NotifyRemoteCommandButtonPressed();
            return base.OnTouchEvent(e);
        }

        public override bool DispatchKeyEvent(KeyEvent? e)
        {
            if (e?.Action == KeyEventActions.Down)
            {
                if (e?.KeyCode == Keycode.Back && RemoteCommandActionNotifier.Instance.PreventBackButton)
                {
                    RemoteCommandActionNotifier.Instance.NotifyRemoteCommandBackButtonPressed();
                    return true;
                }
                else if (e?.KeyCode == Keycode.DpadLeft && RemoteCommandActionNotifier.Instance.PreventLeftButton)
                {
                    RemoteCommandActionNotifier.Instance.NotifyRemoteCommandLeftButtonPressed();
                    return true;
                }
                else if (e?.KeyCode == Keycode.DpadRight && RemoteCommandActionNotifier.Instance.PreventRightButton)
                {
                    RemoteCommandActionNotifier.Instance.NotifyRemoteCommandRightButtonPressed();
                    return true;
                }
                else
                {
                    RemoteCommandActionNotifier.Instance.NotifyRemoteCommandButtonPressed();
                }
            }

            return base.DispatchKeyEvent(e);
        }
    }
}