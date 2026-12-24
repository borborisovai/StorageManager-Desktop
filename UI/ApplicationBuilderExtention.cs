using StorageManager.Core;

namespace StorageManager.Services.UI;

public static class ApplicationBuilderExtensions
{
    public static ApplicationBuilder AddUI(this ApplicationBuilder builder)
    {
        builder.Services.AddSingletonService<IUI>(new UI());
        return builder;
    }
}
