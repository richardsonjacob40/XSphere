using XSphere.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Themes.Fluent;

namespace XSphere.Android;

public class App : Avalonia.Application
{
    public ArcadeDatabase Database { get; private set; } = null!;

    public override void Initialize()
    {
        var databasePath = System.IO.Path.Combine(
            global::Android.App.Application.Context.FilesDir!.AbsolutePath,
            "xsphere.db");

        Database = new ArcadeDatabase(databasePath);

        Styles.Add(new FluentTheme());
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IActivityApplicationLifetime lifetime)
        {
            lifetime.MainViewFactory = () => new ScrollViewer
            {
                Content = new StackPanel
                {
                    Margin = new Thickness(24),
                    Spacing = 16,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "XSphere",
                            FontSize = 32,
                            FontWeight = FontWeight.Bold,
                            HorizontalAlignment = HorizontalAlignment.Center
                        },
                        new TextBlock
                        {
                            Text = "Android Edition v0.1.0",
                            TextWrapping = TextWrapping.Wrap,
                            HorizontalAlignment = HorizontalAlignment.Center
                        },
                        new Avalonia.Controls.Button
                        {
                            Content = "Game Library",
                            HorizontalAlignment = HorizontalAlignment.Stretch,
                            MinHeight = 56
                        },
                        new Avalonia.Controls.Button
                        {
                            Content = "Emulators",
                            HorizontalAlignment = HorizontalAlignment.Stretch,
                            MinHeight = 56
                        },
                        new Avalonia.Controls.Button
                        {
                            Content = "ROM Folders",
                            HorizontalAlignment = HorizontalAlignment.Stretch,
                            MinHeight = 56
                        },
                        new Avalonia.Controls.Button
                        {
                            Content = "Settings",
                            HorizontalAlignment = HorizontalAlignment.Stretch,
                            MinHeight = 56
                        }
                    }
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
