using Avalonia.Automation;
using Avalonia.Controls.Templates;
using XSphere.Models;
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
    public GameLibraryView(ArcadeDatabase database, Action<Game> onSelected)
    {
        var games = database.GetGames();

        var searchBox = new TextBox
        {
            PlaceholderText = "Search games...",
            VerticalContentAlignment = VerticalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            TextAlignment = TextAlignment.Left,
            Padding = new Thickness(12, 0),
            MinHeight = MobileUi.MinimumTouchTarget,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        AutomationProperties.SetName(searchBox, "Search games");

        var systems = new[] { "All Systems" }
            .Concat(games.Select(g => g.System)
                .Distinct()
                .OrderBy(s => s))
            .ToArray();

        var consoleFilter = new ComboBox
        {
            ItemsSource = systems,
            SelectedIndex = 0,
            MinHeight = MobileUi.MinimumTouchTarget,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        Avalonia.Automation.AutomationProperties.SetName(
            searchBox, "Search game library");

        Avalonia.Automation.AutomationProperties.SetName(
            consoleFilter, "Filter games by console");

        AutomationProperties.SetName(consoleFilter, "Filter by console");

        var gameCount = new TextBlock
        {
            FontSize = 14
        };

        var gameList = new Avalonia.Controls.ItemsControl
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            ItemsPanel = new FuncTemplate<Panel?>(
                () => new VirtualizingStackPanel()),
            ItemTemplate = new FuncDataTemplate<Game>(
                (game, _) => game is null
                    ? new Avalonia.Controls.Border()
                    : new GameCard(game, onSelected),
                supportsRecycling: false)
        };

        var gameScroll = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            Content = gameList
        };

        var emptyMessage = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = MobileUi.CardPadding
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
            gameList.ItemsSource = filtered;
            gameScroll.IsVisible = filtered.Count > 0;
            emptyMessage.IsVisible = filtered.Count == 0;

            emptyMessage.Text = games.Count == 0
                ? "Your game library is empty. Add ROM folders to get started."
                : "No matching games found.";
        }

        AttachedToVisualTree += (_, _) => RefreshGames();

        searchBox.TextChanged += (_, _) => RefreshGames();
        consoleFilter.SelectionChanged += (_, _) => RefreshGames();

        var layout = new Avalonia.Controls.Grid
        {
            Margin = MobileUi.PageMargin,
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,*"),
            RowSpacing = MobileUi.CardSpacing
        };

        var heading = new TextBlock
        {
            Text = "Game Library",
            FontSize = 28,
            FontWeight = FontWeight.Bold
        };

        var filters = new Avalonia.Controls.Grid
        {
            RowDefinitions = new RowDefinitions("Auto,Auto"),
            ColumnDefinitions = new ColumnDefinitions("*"),
            RowSpacing = MobileUi.CardSpacing,
            ColumnSpacing = MobileUi.CardSpacing
        };

        filters.Children.Add(searchBox);
        filters.Children.Add(consoleFilter);

        void UpdateFilterLayout(double width)
        {
            var wide = width >= MobileUi.WideLayoutThreshold;

            filters.RowDefinitions = new RowDefinitions(
                wide ? "Auto" : "Auto,Auto");

            filters.ColumnDefinitions = new ColumnDefinitions(
                wide ? "2*,*" : "*");

            Avalonia.Controls.Grid.SetRow(consoleFilter, wide ? 0 : 1);
            Avalonia.Controls.Grid.SetColumn(consoleFilter, wide ? 1 : 0);
        }

        UpdateFilterLayout(0);

        SizeChanged += (_, e) =>
            UpdateFilterLayout(e.NewSize.Width);

        Avalonia.Controls.Grid.SetRow(heading, 0);
        Avalonia.Controls.Grid.SetRow(filters, 1);
        Avalonia.Controls.Grid.SetRow(gameCount, 2);
        Avalonia.Controls.Grid.SetRow(gameScroll, 3);
        Avalonia.Controls.Grid.SetRow(emptyMessage, 3);

        layout.Children.Add(heading);
        layout.Children.Add(filters);
        layout.Children.Add(gameCount);
        layout.Children.Add(gameScroll);
        layout.Children.Add(emptyMessage);

        Content = layout;

        RefreshGames();
    }
}
