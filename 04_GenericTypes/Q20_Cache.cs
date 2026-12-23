using System;
using System.Collections.Generic;

namespace GenericsAssignment
{
    public class CacheItem<TValue>
    {
        public TValue Value;
        public DateTime Expiration;

        public CacheItem(TValue value, DateTime expiration)
        {
            Value = value;
            Expiration = expiration;
        }
    }

    public class Cache<TKey, TValue> where TKey : notnull
    {
        private Dictionary<TKey, CacheItem<TValue>> items =
            new Dictionary<TKey, CacheItem<TValue>>();

        public void Add(TKey key, TValue value, int seconds)
        {
            DateTime expiration = DateTime.Now.AddSeconds(seconds);
            items[key] = new CacheItem<TValue>(value, expiration);
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
                return items[key].Value;

            return default(TValue);
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (items.ContainsKey(key))
            {
                if (DateTime.Now < items[key].Expiration)
                    return true;

                items.Remove(key);
            }

            return false;
        }
    }
}
