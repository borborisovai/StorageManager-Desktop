using StorageManager.Core;

namespace StorageManager.Services.UI;

public static class ApplicationExtensions
{
    public static IUI GetUI(this Application application)
    {
        return application.Services.Get<IUI>();
    }
}
