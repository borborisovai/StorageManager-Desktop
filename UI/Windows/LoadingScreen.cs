using StorageManager.Core;

namespace StorageManager.Services.UI.Windows;

internal class LoadingScreen : Window
{
    private Gtk.Label _testLabel = null!;
    private Gtk.WindowHandle _windowHandle = null!;
    private Gtk.Overlay _windowOverlay = null!;
    private Gtk.Box _verticalBox = null!;

    public LoadingScreen(ServiceLocator services, Gtk.Application application) : base(services, application){}

    protected override void CreateControls(BaseWindow window)
    {
        //
        // _testLabel
        //
        _testLabel = Gtk.Label.New("Hello World! There is nothing to load for now...");

        //
        // _windowOverlay
        //
        _windowOverlay = Gtk.Overlay.New();
        //_windowOverlay.SetChild(_splashImage);
        //_windowOverlay.AddOverlay(_loadingLabel);
        _windowOverlay.SetChild(_testLabel);

        //
        // _windowHandle
        //
        _windowHandle = Gtk.WindowHandle.New();
        _windowHandle.SetChild(_windowOverlay);
        _windowHandle.SetHexpand(true);
        _windowHandle.SetVexpand(true);

        //
        // _verticalBox
        //
        _verticalBox = Gtk.Box.New(Gtk.Orientation.Vertical, 0);
        _verticalBox.Append(_windowHandle);

        //
        // window
        //
        window.Title = "Loading...";
        window.SetDefaultSize(600, 120);
        window.SetSizeRequest(600, 120);
        window.SetResizable(false);
        window.SetDecorated(false);
        window.SetChild(_verticalBox);
    }

    protected override async Task HandleWindowOpenAsync(BaseWindow window)
    {
        // Собственно отсюда мы открывает главное окно...
        // Ну или окно авторизации если юзер не авторизован
        //
        // IAuthManager authManager = Services.Get<IAuthManager >();
        //
        // _loadingLabel.SetMarkup("<span foreground='black'>Loading...</span>");
        //
        // if (authManager.HasCachedCredentials())
        // {
        //     Console.WriteLine("HasCachedCredentials");
        //     bool authResult = await authManager.LoginWithCachedCredentials();
        //
        //     if (authResult)
        //     {
        //          Console.WriteLine("Main Window should open");
        //          Open<MainWindow>;
        //     }
        //     else
        //     {
        //         Console.WriteLine("Logon should open");
        //         Open<Logon>();
        //     }
        // }
        // else
        // {
        //     Console.WriteLine("Logon should open");
        //     Open<Logon>();
        // }
        // window.Close();
    }
}
