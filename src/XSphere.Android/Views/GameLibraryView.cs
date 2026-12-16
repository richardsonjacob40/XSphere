using TextBox = Avalonia.Controls.TextBox;
using ComboBox = Avalonia.Controls.ComboBox;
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

public sealed class GameLibraryView : UserControl
{
    public GameLibraryView(ArcadeDatabase database)
    {
        var games = database.GetGames();

        var searchBox = new TextBox
        {
            PlaceholderText = "Search games...",
            MinHeight = 48,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var systems = new[] { "All Systems" }
            .Concat(games.Select(g => g.System)
                .Distinct()
                .OrderBy(s => s))
            .ToArray();

        var consoleFilter = new ComboBox
        {
            ItemsSource = systems,
            SelectedIndex = 0,
            MinHeight = 48,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var gameCount = new TextBlock
        {
            FontSize = 14
        };

        var gameList = new StackPanel
        {
            Spacing = 8
        };

        void RefreshGames()
        {
            var search = searchBox.Text?.Trim() ?? "";
            var system = consoleFilter.SelectedItem as string;

            var filtered = games
                .Where(g => g.Title.Contains(
                    search, StringComparison.OrdinalIgnoreCase))
                .Where(g => system == null ||
                    system == "All Systems" ||
                    g.System == system)
                .OrderBy(g => g.Title)
                .ToList();

            gameCount.Text = $"{filtered.Count} of {games.Count} games";
            gameList.Children.Clear();

            if (filtered.Count == 0)
            {
                gameList.Children.Add(new TextBlock
                {
                    Text = games.Count == 0
                        ? "Your game library is empty. Add ROM folders to get started."
                        : "No matching games found.",
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(8)
                });

                return;
            }

            foreach (var game in filtered)
            {
                gameList.Children.Add(new Border
                {
                    Padding = new Thickness(12),
                    CornerRadius = new CornerRadius(8),
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Child = new StackPanel
                    {
                        Spacing = 4,
                        Children =
                        {
                            new TextBlock
                            {
                                Text = game.Title,
                                FontSize = 18,
                                FontWeight = FontWeight.SemiBold,
                                TextWrapping = TextWrapping.Wrap
                            },
                            new TextBlock
                            {
                                Text = game.System,
                                FontSize = 14,
                                TextWrapping = TextWrapping.Wrap
                            }
                        }
                    }
                });
            }
        }

        searchBox.TextChanged += (_, _) => RefreshGames();
        consoleFilter.SelectionChanged += (_, _) => RefreshGames();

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
                        Text = "Game Library",
                        FontSize = 28,
                        FontWeight = FontWeight.Bold
                    },
                    searchBox,
                    consoleFilter,
                    gameCount,
                    gameList
                }
            }
        };

        RefreshGames();
    }
}
