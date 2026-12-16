using Avalonia.Controls;

namespace XSphere.Android.Services;

public sealed class NavigationService
{
    private readonly Stack<Control> _history = new();

    public Control? CurrentView { get; private set; }

    public bool CanGoBack => _history.Count > 0;

    public event Action? NavigationChanged;

    public void Navigate(Control view)
    {
        if (CurrentView is not null)
            _history.Push(CurrentView);

        CurrentView = view;
        NavigationChanged?.Invoke();
    }

    public bool GoBack()
    {
        if (!CanGoBack)
            return false;

        CurrentView = _history.Pop();
        NavigationChanged?.Invoke();

        return true;
    }

    public void NavigateHome(Control homeView)
    {
        _history.Clear();
        CurrentView = homeView;
        NavigationChanged?.Invoke();
    }
}
