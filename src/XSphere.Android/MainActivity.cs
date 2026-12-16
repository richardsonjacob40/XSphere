using Android.OS;
using XSphere.Android.Views;
using Avalonia.Android;
using Android.App;
using Android.Content.PM;

namespace XSphere.Android;

[Activity(
    Label = "XSphere",
    Theme = "@style/Theme.AppCompat.NoActionBar",
    MainLauncher = true,
    Exported = true,
    WindowSoftInputMode = global::Android.Views.SoftInput.AdjustResize |
                          global::Android.Views.SoftInput.StateAlwaysHidden,
    ConfigurationChanges = ConfigChanges.Orientation |
                           ConfigChanges.ScreenSize |
                           ConfigChanges.KeyboardHidden |
                           ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        BackRequested += (_, e) =>
        {
            if (Content is MainView mainView)
                e.Handled = mainView.TryGoBack();
        };
    }
}
