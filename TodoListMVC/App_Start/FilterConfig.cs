using System.Web.Mvc;
using TodoListMVC.Filters;

namespace TodoListMVC
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new LoginRequiredAttribute(), 0);

            // Area Admin chỉ dành cho tài khoản quản trị
            filters.Add(new AdminOnlyAttribute(), 1);
        }
    }
}
