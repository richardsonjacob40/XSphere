using Avalonia.Automation;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using XSphere.Models;
using Button = Avalonia.Controls.Button;

namespace XSphere.Android.Views;

public sealed class GameCard : Button
{
    public Game Game { get; }

    public GameCard(Game game, Action<Game> onSelected)
    {
        Game = game;

        AutomationProperties.SetName(
            this,
            $"{game.Title}, {game.System}" +
            (game.IsFavorite ? ", Favorite" : ""));

        MinHeight = MobileUi.GameCardHeight;
        Padding = MobileUi.CardPadding;
        CornerRadius = MobileUi.CardCornerRadius;

        HorizontalAlignment = HorizontalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Center;

        Content = new StackPanel
        {
            Spacing = MobileUi.CompactSpacing,
            Children =
            {
                new TextBlock
                {
                    Text = game.IsFavorite
                        ? $"★ {game.Title}"
                        : game.Title,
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
        };

        Avalonia.Automation.AutomationProperties.SetName(
            this, $"{game.Title}, {game.System}");

        Click += (_, _) => onSelected(Game);
    }
}
