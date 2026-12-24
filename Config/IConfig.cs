using StorageManager.Core;

namespace StorageManager.Services.Config;

public interface IConfig : IService
{
    string FilePath { get; set; }
    ConfigData Data { get; set; }
    void Load();
    void Save();
}
