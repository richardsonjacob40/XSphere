using Button = Avalonia.Controls.Button;
using ScrollViewer = Avalonia.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using XSphere.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace XSphere.Android.Views;

public sealed class SettingsView : UserControl
{
    public SettingsView(ArcadeDatabase database)
    {
        var profiles = database.GetUserProfiles();

        var panel = new StackPanel
        {
            Margin = new Thickness(12),
            Spacing = 16
        };

        panel.Children.Add(new TextBlock
        {
            Text = "Settings",
            FontSize = 28,
            FontWeight = FontWeight.Bold
        });

        foreach (var setting in new[]
        {
            "Appearance",
            $"User Profiles ({profiles.Count})",
            "Controller Settings",
            "Storage Settings",
            "Application Information"
        })
        {
            panel.Children.Add(new Button
            {
                Content = setting,
                MinHeight = 56,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                IsEnabled = false
            });
        }

        panel.Children.Add(new TextBlock
        {
            Text = "Application Information",
            FontSize = 20,
            FontWeight = FontWeight.SemiBold
        });

        panel.Children.Add(new TextBlock
        {
            Text = $"Android {(global::Android.OS.Build.VERSION.Release)}",
            TextWrapping = TextWrapping.Wrap
        });

        panel.Children.Add(new TextBlock
        {
            Text = "Database: SQLite (Local Storage)",
            TextWrapping = TextWrapping.Wrap
        });

        panel.Children.Add(new TextBlock
        {
            Text = "XSphere Android Edition v0.1.0",
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center
        });

        Content = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = panel
        };
    }
}
