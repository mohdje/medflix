using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebHostStreaming.Models;
namespace WebHostStreaming.Providers
{
    public class CacheProvider<T> : ICacheProvider<T>
    {
        private readonly ConcurrentDictionary<string, CacheEntry<T>> cache = new();
        private readonly int MaxCacheSize;

        public CacheProvider(int maxCacheSize)
        {
            MaxCacheSize = maxCacheSize;
        }

        public async Task<T> GetOrAddAsync(string key, CacheEntryLifeTime lifeTime, Func<Task<T>> getValueAsync)
        {
            if (cache.TryGetValue(key, out var value))
                return value.Value;

            var valueToStore = await getValueAsync();
            if (valueToStore == null)
                return default;

            CheckSizeAndRemove();

            var cacheEntry = new CacheEntry<T>(valueToStore, lifeTime);
            cache.TryAdd(key, cacheEntry);

            Task.Delay(cacheEntry.TimeToLive).ContinueWith(t => cache.TryRemove(key, out _));

            return valueToStore;
        }

        public void RemoveFromCache(string key)
        {
            cache.TryRemove(key, out _);
        }

        private void CheckSizeAndRemove()
        {
            if (cache.Count >= MaxCacheSize)
            {
                KeyValuePair<string, CacheEntry<T>>? entryToRemove = null;

                foreach (var entry in cache)
                {
                    if (entry.Value.LifeTime == CacheEntryLifeTime.Short)
                    {
                        entryToRemove = entry;
                        break;
                    }
                    else if (entry.Value.LifeTime == CacheEntryLifeTime.Medium)
                        entryToRemove = entry;
                    else if (!entryToRemove.HasValue)
                        entryToRemove = entry;
                }

                if (entryToRemove.HasValue)
                    cache.TryRemove(entryToRemove.Value);

            }
        }
    }
}