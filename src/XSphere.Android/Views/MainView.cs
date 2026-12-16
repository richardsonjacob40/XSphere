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

        _backButton = new Button
        {
            Content = "← Back",
            MinHeight = 48,
            MinWidth = 88,
            IsVisible = false
        };

        _backButton.Click += (_, _) => _navigation.GoBack();

        _pageContent = new ContentControl
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch
        };

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*"),
            Margin = new Thickness(12),
            RowSpacing = 8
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
