using AutoMapper;
using Microsoft.Extensions.Caching.Memory;

namespace CF.Shared.Services.CacheMemory.Impl
{
    public class CacheMemory : ICacheMemory
    {
        static IMemoryCache _memoryCache;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheMemory"/> class.
        /// </summary>
        /// <param name="memoryCache">The IMemoryCache For ICacheMemory Object.</param>
        /// <param name="mapper">The mapper.</param>
        public CacheMemory(IMemoryCache memoryCache, IMapper mapper)
        {
            _memoryCache = memoryCache;
            _mapper = mapper;
        }

        /// <summary>
        /// Get Value From Cache Memory.
        /// </summary>
        /// <returns>Generic Object with this function call</returns>
        public T GetValue<T>()
        {
            string key = typeof(T).FullName;
            return _mapper.Map<T>(_memoryCache.Get(key));
        }

        /// <summary>
        /// Set Value In Cache Memory.
        /// </summary>
        /// <param name="vlaue">The Generic Object to save in the Cache Memory.</param>
        /// <returns>Generic Object with this function call</returns>
        public void SetValue<T>(T value)
        {
            string key = typeof(T).FullName;
            _memoryCache.Set(key,value);
        }
    }
}
