using StorageManager.Core;

namespace StorageManager.Services.Config;

public static class ApplicationExtensions
{
    public static IConfig GetConfig(this Application application)
    {
        return application.Services.Get<IConfig>();
    }
}
