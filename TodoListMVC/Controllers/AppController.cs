using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;

namespace TodoListMVC.Controllers
{
    /// <summary>
    /// Lớp cha của các controller cần đăng nhập: dùng chung DbContext, thông tin người đang đăng nhập
    /// và các truy vấn CHỈ lấy dữ liệu của chính người đó (chống xem / sửa dữ liệu của người khác).
    /// Việc kiểm tra đăng nhập do LoginRequiredAttribute (đăng ký toàn cục) đảm nhận.
    /// </summary>
    public abstract class AppController : Controller
    {
        protected readonly TodoListDBContext db = new TodoListDBContext();

        /// <summary>Mã tài khoản đang đăng nhập (lấy từ Session)</summary>
        protected int CurrentAccountId
        {
            get
            {
                object id = Session[SessionKeys.AccountId];
                return id is int ? (int)id : 0;
            }
        }

        /// <summary>Các danh sách công việc của người đang đăng nhập</summary>
        protected IQueryable<Category> MyCategories
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.Categories.Where(c => c.AccountId == accountId);
            }
        }

        /// <summary>Các công việc của người đang đăng nhập</summary>
        protected IQueryable<TodoItem> MyTodos
        {
            get
            {
                int accountId = CurrentAccountId;
                return db.TodoItems.Where(t => t.Category.AccountId == accountId);
            }
        }

        protected void SetSuccess(string message)
        {
            TempData["Success"] = message;
        }

        protected void SetError(string message)
        {
            TempData["Error"] = message;
        }

        /// <summary>
        /// Quay lại trang trước (chỉ chấp nhận URL nội bộ để chống Open Redirect).
        /// </summary>
        protected ActionResult RedirectToLocal(string returnUrl, string fallbackAction, string fallbackController = null)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return fallbackController == null ? RedirectToAction(fallbackAction) : RedirectToAction(fallbackAction, fallbackController);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
