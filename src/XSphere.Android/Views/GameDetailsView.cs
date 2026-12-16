using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using XSphere.Models;
using XSphere.Services;
using ScrollViewer = Avalonia.Controls.ScrollViewer;

namespace XSphere.Android.Views;

public sealed class GameDetailsView : UserControl
{
    public GameDetailsView(Game game, ArcadeDatabase database)
    {
        var favoriteButton = MobileControls.CreateButton(
            game.IsFavorite
                ? "★ Remove from Favorites"
                : "☆ Add to Favorites");

        var status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap
        };

        favoriteButton.Click += (_, _) =>
        {
            var previous = game.IsFavorite;

            try
            {
                game.IsFavorite = !previous;
                database.SetFavorite(game);

                favoriteButton.Content = game.IsFavorite
                    ? "★ Remove from Favorites"
                    : "☆ Add to Favorites";

                status.Text = game.IsFavorite
                    ? "Added to favorites."
                    : "Removed from favorites.";
            }
            catch (Exception)
            {
                game.IsFavorite = previous;
                status.Text = "Unable to update favorites.";
            }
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
                        Text = game.Title,
                        FontSize = 28,
                        FontWeight = FontWeight.Bold,
                        TextWrapping = TextWrapping.Wrap
                    },
                    new TextBlock
                    {
                        Text = game.System,
                        FontSize = 18,
                        TextWrapping = TextWrapping.Wrap
                    },
                    MobileControls.CreateButton(
                        "Play Game", enabled: false),
                    favoriteButton,
                    status,
                    new TextBlock
                    {
                        Text = "Game Information",
                        FontSize = 20,
                        FontWeight = FontWeight.SemiBold
                    },
                    new TextBlock
                    {
                        Text = $"Console: {game.System}",
                        TextWrapping = TextWrapping.Wrap
                    },
                    new TextBlock
                    {
                        Text = $"ROM Location:\n{game.FilePath}",
                        TextWrapping = TextWrapping.Wrap
                    }
                }
            }
        };
    }
}
