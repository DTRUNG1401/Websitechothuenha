using System.Web.Mvc;
using TodoListMVC.Helpers;

namespace TodoListMVC.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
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
