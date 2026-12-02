using System;
using System.Web.Mvc;
using System.Web.Routing;
using TodoListMVC.Helpers;

namespace TodoListMVC.Filters
{
    /// <summary>
    /// Filter phân quyền cho toàn bộ Area Admin (đăng ký toàn cục, chạy sau LoginRequiredAttribute).
    /// Chỉ tài khoản có IsAdmin = 1 mới vào được; người dùng thường bị chuyển về trang Tổng quan kèm thông báo.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class AdminOnlyAttribute : FilterAttribute, IAuthorizationFilter
    {
        private const string AdminArea = "Admin";
        private const string AdminNamespace = "TodoListMVC.Areas.Admin";

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }

            if (!IsAdminArea(filterContext) || filterContext.Result != null)
            {
                return; // Không thuộc Area Admin, hoặc filter đăng nhập đã chuyển hướng
            }

            var session = filterContext.HttpContext.Session;
            if (session != null && session[SessionKeys.IsAdmin] is bool && (bool)session[SessionKeys.IsAdmin])
            {
                return;
            }

            filterContext.Controller.TempData["Error"] = "Bạn không có quyền vào trang quản trị.";
            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            {
                { "area", "" },
                { "controller", "Dashboard" },
                { "action", "Index" }
            });
        }

        private static bool IsAdminArea(AuthorizationContext filterContext)
        {
            var area = filterContext.RouteData.DataTokens["area"] as string;
            if (string.Equals(area, AdminArea, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Kiểm tra thêm theo namespace để chắc chắn không controller Admin nào bị bỏ sót
            string controllerNamespace = filterContext.Controller.GetType().Namespace ?? string.Empty;
            return controllerNamespace.StartsWith(AdminNamespace, StringComparison.Ordinal);
        }
    }
}
