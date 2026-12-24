using StorageManager.Core;
using StorageManager.Services.UI.Windows;

namespace StorageManager.Services.UI;

public class UI : IUI
{
    ServiceLocator _serviceLocator = null!;

    public void Initialize(ServiceLocator serviceLocator)
    {
        _serviceLocator = serviceLocator;
    }

    public async void StartUI()
    {
        Gtk.Application application = Gtk.Application.New("ru.storage-manager.desktop", Gio.ApplicationFlags.FlagsNone);

        application.OnActivate += (sender, args) =>
        {
            Console.WriteLine("Waking up a GUI");
            LoadingScreen loadingScreen = new(_serviceLocator, application);
            BaseWindow window = loadingScreen.CreateWindow();
            window.Present();
        };

        application.RunWithSynchronizationContext(null);

    }
}
