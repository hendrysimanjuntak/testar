namespace ARSystem.Application.Interfaces
{
    public interface IRedisCacheService
    {
        Task SetAsync<T>(string key, T data, TimeSpan? expiry = null);
        Task<T?> GetAsync<T>(string key);
        Task RemoveAsync(string key);
        Task<bool> ExistsAsync(string key);
    }
}
