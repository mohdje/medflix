using System;
using System.Threading.Tasks;
using WebHostStreaming.Models;

namespace WebHostStreaming.Providers
{
    public interface ICacheProvider<T>
    {
        Task<T> GetOrAddAsync(string key, CacheEntryLifeTime lifeTime, Func<Task<T>> getValueAsync);
        void RemoveFromCache(string key);
    }
}
