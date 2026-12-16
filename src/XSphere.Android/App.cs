using XSphere.Android.Services;
using XSphere.Android.Views;
using XSphere.Services;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;

namespace XSphere.Android;

public class App : Avalonia.Application
{
    public ArcadeDatabase Database { get; private set; } = null!;

    public override void Initialize()
    {
        var databasePath = System.IO.Path.Combine(
            global::Android.App.Application.Context.FilesDir!.AbsolutePath,
            "xsphere.db");

        Database = new ArcadeDatabase(databasePath);

        Styles.Add(new FluentTheme());
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IActivityApplicationLifetime lifetime)
        {
            lifetime.MainViewFactory = () =>
            {
                var navigation = new NavigationService();

                var home = new HomeView(page =>
                {
                    switch (page)
                    {
                        case "Game Library":
                            navigation.Navigate(new GameLibraryView(
                                Database,
                                game => navigation.Navigate(
                                    new GameDetailsView(game, Database))));
                            break;
                        case "Emulators":
                            navigation.Navigate(new EmulatorManagerView(Database));
                            break;
                        case "ROM Folders":
                            navigation.Navigate(new RomFoldersView(Database));
                            break;
                        case "Settings":
                            navigation.Navigate(new SettingsView(Database));
                            break;
                    }
                });

                navigation.NavigateHome(home);

                return new MainView(navigation);
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
