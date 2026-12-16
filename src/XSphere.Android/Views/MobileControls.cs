using Avalonia;
using Avalonia.Layout;
using Button = Avalonia.Controls.Button;

namespace XSphere.Android.Views;

internal static class MobileControls
{
    public static Button CreateButton(
        string text,
        Action? action = null,
        double? height = null,
        bool enabled = true)
    {
        var button = new Button
        {
            Content = text,
            MinHeight = height ?? MobileUi.ActionButtonHeight,
            MinWidth = MobileUi.MinimumTouchTarget,
            Padding = new Thickness(12, 8),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            IsEnabled = enabled
        };

        Avalonia.Automation.AutomationProperties.SetName(button, text);

        if (action is not null)
            button.Click += (_, _) => action();

        return button;
    }
}
