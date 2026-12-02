using System.Web.Mvc;
using TodoListMVC.Helpers;

namespace TodoListMVC.Controllers
{
    /// <summary>
    /// Các trang công khai (không cần đăng nhập): trang giới thiệu chính, giới thiệu, liên hệ.
    /// </summary>
    [AllowAnonymous]
    public class HomeController : Controller
    {
        // GET: / - Trang giới thiệu website; đã đăng nhập thì vào thẳng trang Tổng quan
        public ActionResult Index()
        {
            if (Session[SessionKeys.AccountId] != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        // GET: /Home/About
        public ActionResult About()
        {
            return View();
        }

        // GET: /Home/Contact
        public ActionResult Contact()
        {
            return View();
        }
    }
}
