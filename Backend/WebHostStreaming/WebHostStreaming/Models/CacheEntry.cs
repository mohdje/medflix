using System;

namespace WebHostStreaming.Models
{
    public enum CacheEntryLifeTime
    {
        Short,
        Medium,
        Long
    }
    public class CacheEntry<T>
    {
        public CacheEntry(T value, CacheEntryLifeTime lifeTime)
        {
            Value = value;
            LifeTime = lifeTime;
        }

        public T Value { get; }
        public CacheEntryLifeTime LifeTime { get; }
        public TimeSpan TimeToLive
        {
            get
            {
                return LifeTime switch
                {
                    CacheEntryLifeTime.Short => TimeSpan.FromMinutes(5),
                    CacheEntryLifeTime.Medium => TimeSpan.FromHours(1),
                    CacheEntryLifeTime.Long => TimeSpan.FromDays(1),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
        }
    }
}