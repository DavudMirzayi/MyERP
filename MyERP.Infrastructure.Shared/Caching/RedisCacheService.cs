using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Abstractions.Caching;
using System.Text.Json;

namespace MyERP.Infrastructure.Shared.Caching
{

    /// <summary>
    /// پیاده‌سازی ICacheService با Redis.
    /// از StackExchange.Redis مستقیماً استفاده می‌کنیم (نه IDistributedCache)
    /// تا به قابلیت‌هایی مثل RemoveByPrefix دسترسی داشته باشیم.
    /// </summary>
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IDatabase _database;
        private readonly IServer _server;
        private readonly RedisCacheOptions _options;
        private readonly ILogger<RedisCacheService> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        //public RedisCacheService(
        //    IConnectionMultiplexer connection,
        //    IOptions<RedisCacheOptions> options,
        //    ILogger<RedisCacheService> logger)
        //{
        //    _database = connection.GetDatabase();
        //    // GetServer برای SCAN (RemoveByPrefix) لازم است
        //    _server = connection.GetServer(connection.GetEndPoints().First());
        //    _options = options.Value;
        //    _logger = logger;
        //}

        /// <inheritdoc/>
        //public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var fullKey = BuildKey(key);
        //        var value = await _database.StringGetAsync(fullKey);

        //        if (value.IsNullOrEmpty)
        //            return default;

        //        return JsonSerializer.Deserialize<T>(value!, JsonOptions);
        //    }
        //    catch (Exception ex)
        //    {
        //        // کش نباید باعث خرابی اصلی برنامه شود — فقط Log می‌کنیم
        //        _logger.LogWarning(ex, "خطا در خواندن از Redis. Key: {Key}", key);
        //        return default;
        //    }
        //}

        /// <inheritdoc/>
        //public async Task SetAsync<T>(
        //    string key,
        //    T value,
        //    TimeSpan? expiry = null,
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var fullKey = BuildKey(key);
        //        var serialized = JsonSerializer.Serialize(value, JsonOptions);
        //        var ttl = expiry ?? _options.DefaultExpiry;

        //        await _database.StringSetAsync(fullKey, serialized, ttl);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogWarning(ex, "خطا در نوشتن به Redis. Key: {Key}", key);
        //    }
        //}

        /// <inheritdoc/>
        //public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        await _database.KeyDeleteAsync(BuildKey(key));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogWarning(ex, "خطا در حذف از Redis. Key: {Key}", key);
        //    }
        //}

        /// <inheritdoc/>
        //public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var fullPrefix = BuildKey(prefix);
        //        // SCAN به جای KEYS برای جلوگیری از Block شدن Redis در Production
        //        var keys = _server
        //            .Keys(pattern: $"{fullPrefix}*")
        //            .ToArray();

        //        if (keys.Length > 0)
        //            await _database.KeyDeleteAsync(keys);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogWarning(ex, "خطا در حذف گروهی از Redis. Prefix: {Prefix}", prefix);
        //    }
        //}

        /// <inheritdoc/>
        //public async Task<T> GetOrSetAsync<T>(
        //    string key,
        //    Func<CancellationToken, Task<T>> factory,
        //    TimeSpan? expiry = null,
        //    CancellationToken cancellationToken = default)
        //{
        //    var cached = await GetAsync<T>(key, cancellationToken);
        //    if (cached is not null)
        //        return cached;

        //    var value = await factory(cancellationToken);
        //    await SetAsync(key, value, expiry, cancellationToken);
        //    return value;
        //}

        // اضافه کردن Prefix سراسری برای جلوگیری از تداخل بین ماژول‌ها
        private string BuildKey(string key) => $"{_options.KeyPrefix}:{key}";

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }

}
