using ARSystem.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace ARSystem.Application.Services
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _db;

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        // Set data ke Redis
        public async Task SetAsync<T>(string key, T data, TimeSpan? expiry = null)
        {
            if (data == null) return;

            var json = JsonSerializer.Serialize(data);
            await _db.StringSetAsync(key, json, expiry, When.Always, CommandFlags.None);
        }

        // Get data dari Redis
        public async Task<T?> GetAsync<T>(string key)
        {
            var value = await _db.StringGetAsync(key);
            if (value.IsNullOrEmpty) return default;

            return JsonSerializer.Deserialize<T>(value);
        }

        // Hapus data dari Redis
        public async Task RemoveAsync(string key)
        {
            await _db.KeyDeleteAsync(key);
        }

        // Cek apakah key ada
        public async Task<bool> ExistsAsync(string key)
        {
            return await _db.KeyExistsAsync(key);
        }
    }
}
