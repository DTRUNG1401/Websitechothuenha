using System.Web.Mvc;
using System.Web.Routing;

namespace TodoListMVC
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            var route = routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "TodoListMVC.Controllers" }
            );

            // Chỉ tìm controller trong TodoListMVC.Controllers.
            // Không cho route mặc định "lọt" vào controller của Area Admin (VD: /Accounts)
            route.DataTokens["UseNamespaceFallback"] = false;
        }
    }
}
