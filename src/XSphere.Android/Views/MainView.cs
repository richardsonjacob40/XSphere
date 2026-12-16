using Button = Avalonia.Controls.Button;
using Grid = Avalonia.Controls.Grid;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using XSphere.Android.Services;

namespace XSphere.Android.Views;

public sealed class MainView : UserControl
{
    private readonly NavigationService _navigation;
    private readonly ContentControl _pageContent;
    private readonly Button _backButton;

    public MainView(NavigationService navigation)
    {
        _navigation = navigation;

        _backButton = MobileControls.CreateButton(
            "← Back",
            () => _navigation.GoBack(),
            MobileUi.MinimumTouchTarget);

        _backButton.MinWidth = 88;
        _backButton.HorizontalAlignment = HorizontalAlignment.Left;
        _backButton.IsVisible = false;

        _pageContent = new ContentControl
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch
        };

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*"),
            Margin = MobileUi.PageMargin,
            RowSpacing = MobileUi.CardSpacing
        };

        Grid.SetRow(_backButton, 0);
        Grid.SetRow(_pageContent, 1);

        layout.Children.Add(_backButton);
        layout.Children.Add(_pageContent);

        Content = layout;

        _navigation.NavigationChanged += UpdatePage;
        UpdatePage();
    }

    public bool TryGoBack()
    {
        return _navigation.GoBack();
    }

    private void UpdatePage()
    {
        _pageContent.Content = _navigation.CurrentView;
        _backButton.IsVisible = _navigation.CanGoBack;
    }
}
