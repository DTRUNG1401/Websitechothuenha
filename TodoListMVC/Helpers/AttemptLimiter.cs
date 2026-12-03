using System;
using System.Web;
using System.Web.Caching;

namespace TodoListMVC.Helpers
{
    public static class AttemptLimiter
    {
        private const string CachePrefix = "AttemptLimiter|";
        private static readonly object SyncRoot = new object();

        private sealed class Counter
        {
            public int Attempts;
            public DateTime ExpiresUtc;
            public DateTime? LockedUntilUtc;
        }

        public static bool IsLocked(string key, out TimeSpan retryAfter)
        {
            retryAfter = TimeSpan.Zero;
            var counter = HttpRuntime.Cache[CachePrefix + key] as Counter;
            if (counter == null)
            {
                return false;
            }

            lock (SyncRoot)
            {
                DateTime now = DateTime.UtcNow;
                if (counter.LockedUntilUtc.HasValue && counter.LockedUntilUtc.Value > now)
                {
                    retryAfter = counter.LockedUntilUtc.Value - now;
                    return true;
                }
            }
            return false;
        }

        public static bool Register(string key, int maxAttempts, TimeSpan window, TimeSpan lockDuration)
        {
            string cacheKey = CachePrefix + key;
            lock (SyncRoot)
            {
                DateTime now = DateTime.UtcNow;
                var counter = HttpRuntime.Cache[cacheKey] as Counter;
                if (counter == null || counter.ExpiresUtc <= now)
                {
                    counter = new Counter { Attempts = 0, ExpiresUtc = now.Add(window) };
                }

                counter.Attempts++;
                if (counter.Attempts >= maxAttempts)
                {
                    counter.LockedUntilUtc = now.Add(lockDuration);
                    if (counter.LockedUntilUtc.Value > counter.ExpiresUtc)
                    {
                        counter.ExpiresUtc = counter.LockedUntilUtc.Value;
                    }
                }

                HttpRuntime.Cache.Insert(cacheKey, counter, null, counter.ExpiresUtc, Cache.NoSlidingExpiration);
                return counter.LockedUntilUtc.HasValue && counter.LockedUntilUtc.Value > now;
            }
        }

        public static void Reset(string key)
        {
            HttpRuntime.Cache.Remove(CachePrefix + key);
        }

        public static string KeyFor(HttpRequestBase request, string feature, string extra = null)
        {
            string ip = request != null ? (request.UserHostAddress ?? string.Empty) : string.Empty;
            return feature + "|" + ip + "|" + (extra ?? string.Empty).Trim().ToLowerInvariant();
        }

        public static string FormatWait(TimeSpan retryAfter)
        {
            int minutes = (int)Math.Ceiling(retryAfter.TotalMinutes);
            return (minutes < 1 ? 1 : minutes) + " phút";
        }
    }
}
