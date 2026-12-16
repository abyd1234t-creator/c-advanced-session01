using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    internal class Cache<TKey, TValue>
    {
        private Dictionary<TKey, TValue> values = new Dictionary<TKey, TValue>();
        private Dictionary<TKey, DateTime> expirations = new Dictionary<TKey, DateTime>();
        private TimeSpan DefaultExpiration;
        public Cache(TimeSpan defaultExpiration)
        {
            if (defaultExpiration <= TimeSpan.Zero)
                throw new ArgumentException("Expiration must be positive");

            DefaultExpiration = defaultExpiration;
        }
        public void Add(TKey key, TValue value, TimeSpan expiration)
        {
            TimeSpan lifetime = expiration;
            if (lifetime <= TimeSpan.Zero)
                throw new ArgumentException("Expiration must be positive.");

            values[key] = value;
            expirations[key] = DateTime.UtcNow.Add(lifetime);
        }
        public bool TryGet(TKey key, out TValue value)
        {

            if (values.ContainsKey (key))
            {
                if (DateTime.UtcNow < expirations[key])
                {
                    value = values[key];
                    return true;
                }

                values.Remove(key);
                expirations.Remove(key);
            }

            value = default!;
            return false;
        }

        public TValue Get(TKey key)
        {
            TryGet(key, out TValue value);
            return value;
        }
        public bool Contains(TKey key)
        {
            return TryGet(key, out _);//_  Discard
        }
        public bool Remove(TKey key)
        {
            expirations.Remove(key);
            return values.Remove(key);
        }
    }
}
