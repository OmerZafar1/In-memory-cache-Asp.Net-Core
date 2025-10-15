using Microsoft.Extensions.Caching.Memory;

namespace SimpleMemoryCacheDemo.Services
{
    public class UserService
    {
        private readonly IMemoryCache _cache;
        private const string CacheKey = "user_list";

        public UserService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public List<string> GetUsers()
        {
            if (_cache.TryGetValue(CacheKey, out List<string> cachedUsers))
            {
                Console.WriteLine("✅ Cache hit — returning from memory");
                return cachedUsers;
            }
            
            Console.WriteLine("❌ Cache miss — simulating DB fetch...");

            var users = new List<string> { "Omer", "Ali", "Sara", "Zain" };

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

            _cache.Set(CacheKey, users, cacheOptions);

            return users;
        }

        public void ClearCache()
        {
            _cache.Remove(CacheKey);
            Console.WriteLine("🧹 Cache cleared manually");
        }
    }
}
