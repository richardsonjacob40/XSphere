using Button = Avalonia.Controls.Button;
using ScrollViewer = Avalonia.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using Border = Avalonia.Controls.Border;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using XSphere.Services;

namespace XSphere.Android.Views;

public sealed class EmulatorManagerView : UserControl
{
    public EmulatorManagerView(ArcadeDatabase database)
    {
        var emulators = database.GetEmulators()
            .OrderBy(e => e.System)
            .ThenBy(e => e.Name)
            .ToList();

        var emulatorList = new StackPanel
        {
            Spacing = 8
        };

        if (emulators.Count == 0)
        {
            emulatorList.Children.Add(new TextBlock
            {
                Text = "No emulator profiles configured.",
                FontSize = 18,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
        }

        foreach (var emulator in emulators)
        {
            emulatorList.Children.Add(new Border
            {
                Padding = new Thickness(12),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Gray,
                Child = new StackPanel
                {
                    Spacing = 6,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = emulator.Name,
                            FontSize = 18,
                            FontWeight = FontWeight.SemiBold,
                            TextWrapping = TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = emulator.System,
                            FontSize = 14,
                            TextWrapping = TextWrapping.Wrap
                        },
                        new TextBlock
                        {
                            Text = emulator.ExecutablePath,
                            FontSize = 12,
                            TextWrapping = TextWrapping.Wrap
                        }
                    }
                }
            });
        }

        Content = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new StackPanel
            {
                Margin = new Thickness(12),
                Spacing = 16,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Emulator Manager",
                        FontSize = 28,
                        FontWeight = FontWeight.Bold,
                        TextWrapping = TextWrapping.Wrap
                    },
                    new Button
                    {
                        Content = "Add Emulator Profile",
                        MinHeight = 56,
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        IsEnabled = false
                    },
                    new Button
                    {
                        Content = "Detect Installed Emulators",
                        MinHeight = 56,
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        IsEnabled = false
                    },
                    new TextBlock
                    {
                        Text = $"{emulators.Count} emulator profiles",
                        FontSize = 14
                    },
                    emulatorList
                }
            }
        };
    }
}
