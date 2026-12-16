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

public sealed class RomFoldersView : UserControl
{
    public RomFoldersView(ArcadeDatabase database)
    {
        var folders = database.GetRomFolders()
            .OrderBy(f => f)
            .ToList();

        var folderList = new StackPanel
        {
            Spacing = MobileUi.CardSpacing
        };

        if (folders.Count == 0)
        {
            folderList.Children.Add(new TextBlock
            {
                Text = "No ROM folders have been added.",
                FontSize = 18,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });

            folderList.Children.Add(new TextBlock
            {
                Text = "Add folders containing your ROM files to automatically populate your game library.",
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
        }

        foreach (var folder in folders)
        {
            folderList.Children.Add(new Border
            {
                Padding = MobileUi.CardPadding,
                CornerRadius = MobileUi.CardCornerRadius,
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Gray,
                Child = new StackPanel
                {
                    Spacing = 6,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "ROM Folder",
                            FontSize = 18,
                            FontWeight = FontWeight.SemiBold
                        },
                        new TextBlock
                        {
                            Text = folder,
                            FontSize = 14,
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
                Margin = MobileUi.PageMargin,
                Spacing = MobileUi.PageSpacing,
                Children =
                {
                    new TextBlock
                    {
                        Text = "ROM Folders",
                        FontSize = 28,
                        FontWeight = FontWeight.Bold
                    },
                    MobileControls.CreateButton("Add ROM Folder", enabled: false),
                    MobileControls.CreateButton("Scan All Folders", enabled: false),
                    new TextBlock
                    {
                        Text = $"{folders.Count} ROM folders configured",
                        FontSize = 14
                    },
                    folderList
                }
            }
        };
    }
}
