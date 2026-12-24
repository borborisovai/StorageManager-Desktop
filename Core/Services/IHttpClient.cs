namespace StorageManager.Core;

public interface IHttpClient : IService
{
    Task<HttpResponseMessage> GetAsync(string url);
    Task<byte[]> GetByteArrayAsync(string url);
}
