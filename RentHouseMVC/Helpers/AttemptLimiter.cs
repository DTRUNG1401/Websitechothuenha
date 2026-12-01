using System;
using System.Web;
using System.Web.Caching;

namespace RentHouseMVC.Helpers
{
    /// <summary>
    /// Giới hạn số lần thử trong một khoảng thời gian (lưu trong bộ nhớ đệm của ứng dụng, không cần database).
    /// Dùng để: khóa đăng nhập quản trị sau nhiều lần nhập sai, chống dò mã lịch hẹn, chống gửi tin nhắn rác.
    /// Khóa (key) nên gồm tên chức năng + địa chỉ IP (+ tên đăng nhập nếu có).
    /// </summary>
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

        /// <summary>
        /// Khóa đang bị chặn không? Nếu có, retryAfter là thời gian còn phải chờ.
        /// </summary>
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

        /// <summary>
        /// Ghi nhận một lần thử. Đủ maxAttempts lần trong khoảng window thì khóa trong lockDuration.
        /// Trả về true nếu sau lần thử này khóa bị chặn.
        /// </summary>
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

        /// <summary>Xóa bộ đếm (VD: đăng nhập thành công)</summary>
        public static void Reset(string key)
        {
            HttpRuntime.Cache.Remove(CachePrefix + key);
        }

        /// <summary>Tạo khóa theo chức năng + IP người dùng (+ giá trị phụ, VD tên đăng nhập)</summary>
        public static string KeyFor(HttpRequestBase request, string feature, string extra = null)
        {
            string ip = request != null ? (request.UserHostAddress ?? string.Empty) : string.Empty;
            return feature + "|" + ip + "|" + (extra ?? string.Empty).Trim().ToLowerInvariant();
        }

        /// <summary>"5 phút" - làm tròn lên, tối thiểu 1 phút</summary>
        public static string FormatWait(TimeSpan retryAfter)
        {
            int minutes = (int)Math.Ceiling(retryAfter.TotalMinutes);
            return (minutes < 1 ? 1 : minutes) + " phút";
        }
    }
}
