using System.Web.Mvc;
using TodoListMVC.Filters;

namespace TodoListMVC
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // 1. Bắt buộc đăng nhập cho toàn bộ website (trừ action / controller có [AllowAnonymous])
            filters.Add(new LoginRequiredAttribute(), 0);

            // 2. Area Admin chỉ dành cho tài khoản quản trị
            filters.Add(new AdminOnlyAttribute(), 1);
        }
    }
}
