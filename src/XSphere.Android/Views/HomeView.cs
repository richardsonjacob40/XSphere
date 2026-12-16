using Button = Avalonia.Controls.Button;
using ScrollViewer = Avalonia.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace XSphere.Android.Views;

public sealed class HomeView : UserControl
{
    public HomeView(Action<string> navigate)
    {
        var menu = new UniformGrid
        {
            Columns = 1,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        foreach (var page in new[]
        {
            "Game Library",
            "Emulators",
            "ROM Folders",
            "Settings"
        })
        {
            var button = MobileControls.CreateButton(
                page,
                () => navigate(page),
                MobileUi.MenuButtonHeight);

            button.Margin = MobileUi.MenuButtonMargin;

            menu.Children.Add(button);
        }

        SizeChanged += (_, e) =>
        {
            menu.Columns = e.NewSize.Width >= MobileUi.WideLayoutThreshold ? 2 : 1;
        };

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
                    menu
                }
            }
        };
    }
}
