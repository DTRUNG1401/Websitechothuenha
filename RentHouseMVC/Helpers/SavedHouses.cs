using System.Collections.Generic;
using System.Web;

namespace RentHouseMVC.Helpers
{
    /// <summary>
    /// Danh sách "Nhà đã lưu" của khách (không cần tài khoản).
    /// Mã các nhà được lưu trong cookie rh_saved dạng "12-5-3" (lưu sau đứng trước),
    /// JavaScript (Scripts/site.js) thêm / bỏ mã khi khách bấm nút trái tim; server chỉ đọc cookie.
    /// </summary>
    public static class SavedHouses
    {
        public const string CookieName = "rh_saved";
        public const int MaxItems = 50;

        /// <summary>Đọc danh sách mã nhà đã lưu từ cookie (bỏ qua giá trị không hợp lệ)</summary>
        public static List<int> GetIds(HttpRequestBase request)
        {
            var ids = new List<int>();
            HttpCookie cookie = request != null ? request.Cookies[CookieName] : null;
            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
            {
                return ids;
            }

            foreach (string part in cookie.Value.Split('-'))
            {
                int id;
                if (int.TryParse(part, out id) && id > 0 && !ids.Contains(id))
                {
                    ids.Add(id);
                    if (ids.Count >= MaxItems)
                    {
                        break;
                    }
                }
            }
            return ids;
        }
    }
}
