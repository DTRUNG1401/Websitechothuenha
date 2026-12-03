using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using TodoListMVC.Helpers;
using TodoListMVC.Models;

namespace TodoListMVC.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class LoginRequiredAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }

            bool allowAnonymous =
                filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) ||
                filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true);
            if (allowAnonymous || filterContext.IsChildAction)
            {
                return;
            }

            var session = filterContext.HttpContext.Session;
            object id = session != null ? session[SessionKeys.AccountId] : null;
            if (id is int)
            {
                int accountId = (int)id;
                bool stillActive;
                using (var db = new TodoListDBContext())
                {
                    stillActive = db.Accounts.Any(a => a.AccountId == accountId && !a.IsLocked);
                }
                if (stillActive)
                {
                    return;
                }

                session.Clear();
                filterContext.Controller.TempData["Error"] = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.";
            }

            var request = filterContext.HttpContext.Request;
            string returnUrl = request.HttpMethod == "GET" ? request.RawUrl : null;

            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            {
                { "area", "" },
                { "controller", "Account" },
                { "action", "Login" },
                { "returnUrl", returnUrl }
            });
        }
    }
}
