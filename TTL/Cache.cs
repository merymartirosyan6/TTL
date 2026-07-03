using System;
using System.Collections.Generic;
using System.Text;

namespace TTL
{
    public class CacheItem<T>
    {
        public T value { get; set; }
        public DateTime CreatedAt { get; }
        public CacheItem(T val)
        {
            value = val;
            CreatedAt = DateTime.Now;
        }
    }
    public class Cache<Tkey, Tvalue> where Tkey : notnull
    {
        public Dictionary<Tkey, CacheItem<Tvalue>> storage = new();
        public TimeSpan lifetime;
        public Cache(TimeSpan dur)
        {
            lifetime= dur;
        }
        public void Set(Tkey key, Tvalue value)
        {
            CacheItem<Tvalue> item = new CacheItem<Tvalue>(value);
            storage[key] = item;
        }
        public Tvalue Get(Tkey key)
        {
            if (!storage.TryGetValue(key, out CacheItem<Tvalue>? item))
            {
                throw new KeyNotFoundException($"The key '{key}' was not found in the cache.");
            }
            if (DateTime.Now - item.CreatedAt > lifetime)
            {
                storage.Remove(key);
                throw new InvalidOperationException($"The cache item for key '{key}' has expired.");
            }
            return item.value;
        }
        public bool TryGet(Tkey key, out Tvalue? value)
        {
            if (storage.TryGetValue(key, out CacheItem<Tvalue>? item))
            {
                if ((DateTime.Now - item.CreatedAt <= lifetime))
                {
                    value = item.value;
                    return true;
                }
                storage.Remove(key);
            }
            value = default;
            return false;
        }
    }
}
