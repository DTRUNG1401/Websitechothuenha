using System;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Routing;
using TodoListMVC.Controllers;

namespace TodoListMVC
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true;

            AntiForgeryConfig.SuppressXFrameOptionsHeader = true;

            ClientDataTypeModelValidatorProvider.ResourceClassKey = "ValidationMessages";
            DefaultModelBinder.ResourceClassKey = "ValidationMessages";

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            if (exception == null)
            {
                return;
            }

            if (exception is HttpUnhandledException && exception.InnerException != null)
            {
                exception = exception.InnerException;
            }

            int statusCode = 500;
            var httpException = exception as HttpException;
            if (httpException != null)
            {
                statusCode = httpException.GetHttpCode();
            }
            else if (exception is ArgumentException && exception.Source == "System.Web.Mvc")
            {
                statusCode = 404;
            }

            if (statusCode != 404)
            {
                System.Diagnostics.Trace.TraceError("[TodoListMVC] " + exception);
            }

            Server.ClearError();
            Response.Clear();
            Response.TrySkipIisCustomErrors = true;
            Context.Items[ErrorController.ExceptionKey] = exception;

            var routeData = new RouteData();
            routeData.Values["controller"] = "Error";
            routeData.Values["action"] = statusCode == 404 ? "NotFound" : "ServerError";
            routeData.Values["code"] = statusCode;

            try
            {
                IController controller = new ErrorController();
                controller.Execute(new RequestContext(new HttpContextWrapper(Context), routeData));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("[TodoListMVC] Lỗi khi hiển thị trang lỗi: " + ex);
                Response.Clear();
                Response.StatusCode = 500;
                Response.ContentType = "text/plain";
                Response.Write("Đã có lỗi xảy ra. Vui lòng thử lại sau.");
            }
        }
    }
}
