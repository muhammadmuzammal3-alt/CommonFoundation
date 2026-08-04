using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
namespace CF.Shared.Services.CacheMemory.Impl
{
    public class RedisMemoryCache : ICacheMemory
    {
        static IDistributedCache _cache;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheMemory"/> class.
        /// </summary>
        /// <param name="cache">The IDistributedCache For Redis DB.</param>
        public RedisMemoryCache(IDistributedCache cache)
        {
           _cache = cache;
        }

        /// <summary>
        /// Get Value From Cache Memory.
        /// </summary>
        /// <returns>Generic Object with this function call</returns>
        public T GetValue<T>()
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            string key = typeof(T).FullName;
            var result = _cache.GetString(key);
            if (result != null)
               return JsonSerializer.Deserialize<T>(result,options);
            else 
               return default; 
        }

        /// <summary>
        /// Set Value In Cache Memory.
        /// </summary>
        /// <param name="vlaue">The Generic Object to save in the Cache Memory.</param>
        /// <returns>Generic Object with this function call</returns>
        public void SetValue<T>(T value)
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            string key = typeof(T).FullName;
            var jsonObject = JsonSerializer.Serialize(value,options);
            _cache.SetString(key, jsonObject);
        }
    }
}
