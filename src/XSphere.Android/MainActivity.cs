using Avalonia.Android;
using Android.App;
using Android.Content.PM;

namespace XSphere.Android;

[Activity(
    Label = "XSphere",
    Theme = "@style/Theme.AppCompat.NoActionBar",
    MainLauncher = true,
    Exported = true,
    ConfigurationChanges = ConfigChanges.Orientation |
                           ConfigChanges.ScreenSize |
                           ConfigChanges.KeyboardHidden |
                           ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
