using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Services.CacheMemory.Impl
{
    public class MemoryCacheFactoryDesign : ICacheMemory
    {
        static ICacheMemory _cacheMemory;        
        private IConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="MemoryCacheFactoryDesign"/> class.
        /// </summary>
        /// <param name="config">The Configuration.</param>
        /// <param name="_memoryCache">The IMemoryCache For ICacheMemory Object.</param>
        /// <param name="_cache">The IDistributedCache For Redis DB.</param>
        /// <param name="mapper">The mapper.</param>
        public MemoryCacheFactoryDesign(IConfiguration config,
                                        IMemoryCache _memoryCache,
                                        IDistributedCache _cache,
                                        IMapper mapper)
        {
             _config=config;
            var checkRedisConnectionExsits = _config.GetConnectionString("Redis").ToString();
            if (string.IsNullOrEmpty(checkRedisConnectionExsits))
            {
                _cacheMemory = new CacheMemory(_memoryCache,mapper);
            }
            else
            {
                _cacheMemory = new RedisMemoryCache(_cache);
            }
        }

        /// <summary>
        /// Get Value From Cache Memory.
        /// </summary>
        /// <returns>Generic Object with this function call</returns>
        public T GetValue<T>()
        {
          return _cacheMemory.GetValue<T>();
        }

        /// <summary>
        /// Set Value In Cache Memory.
        /// </summary>
        /// <param name="vlaue">The Generic Object to save in the Cache Memory.</param>
        /// <returns>Generic Object with this function call</returns>
        public void SetValue<T>(T vlaue)
        {
            _cacheMemory.SetValue<T>(vlaue);
        }
    }
}
