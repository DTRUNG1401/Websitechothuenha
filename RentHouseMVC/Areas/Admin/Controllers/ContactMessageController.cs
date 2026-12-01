using System.Linq;
using System.Web.Mvc;
using RentHouseMVC.Helpers;
using RentHouseMVC.Models;
using RentHouseMVC.Models.ViewModels;

namespace RentHouseMVC.Areas.Admin.Controllers
{
    /// <summary>
    /// Quản lý tin nhắn khách gửi từ trang Liên hệ: xem, đánh dấu đã đọc / chưa đọc, xóa.
    /// </summary>
    public class ContactMessageController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/ContactMessage?unread=true&page=1
        public ActionResult Index(bool unread = false, int page = 1)
        {
            IQueryable<ContactMessage> messages = db.ContactMessages;
            if (unread)
            {
                messages = messages.Where(m => !m.IsRead);
            }

            var model = new AdminMessageListViewModel
            {
                OnlyUnread = unread,
                Messages = new PagedList<ContactMessage>(
                    messages.OrderByDescending(m => m.CreatedDate).ThenByDescending(m => m.MessageId), page, PageSize),
                TotalCount = db.ContactMessages.Count(),
                UnreadCount = db.ContactMessages.Count(m => !m.IsRead)
            };
            return View(model);
        }

        // GET: /Admin/ContactMessage/Details/5 - Mở tin nhắn thì tự đánh dấu đã đọc
        public ActionResult Details(int id)
        {
            ContactMessage message = db.ContactMessages.Find(id);
            if (message == null)
            {
                return HttpNotFound();
            }

            if (!message.IsRead)
            {
                message.IsRead = true;
                db.SaveChanges();
            }
            return View(message);
        }

        // POST: /Admin/ContactMessage/MarkUnread/5 - Đánh dấu chưa đọc để xử lý sau
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkUnread(int id)
        {
            ContactMessage message = db.ContactMessages.Find(id);
            if (message == null)
            {
                return HttpNotFound();
            }

            message.IsRead = false;
            db.SaveChanges();
            SetSuccess("Đã đánh dấu tin nhắn của " + message.FullName + " là chưa đọc.");
            return RedirectToAction("Index");
        }

        // POST: /Admin/ContactMessage/MarkAllRead - Đánh dấu tất cả đã đọc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkAllRead()
        {
            var unread = db.ContactMessages.Where(m => !m.IsRead).ToList();
            foreach (var message in unread)
            {
                message.IsRead = true;
            }
            db.SaveChanges();
            SetSuccess(unread.Count == 0 ? "Không có tin nhắn chưa đọc." : "Đã đánh dấu " + unread.Count + " tin nhắn là đã đọc.");
            return RedirectToAction("Index");
        }

        // POST: /Admin/ContactMessage/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, string returnUrl)
        {
            ContactMessage message = db.ContactMessages.Find(id);
            if (message == null)
            {
                return HttpNotFound();
            }

            db.ContactMessages.Remove(message);
            db.SaveChanges();
            SetSuccess("Đã xóa tin nhắn của " + message.FullName + ".");

            // Sau khi xóa không quay lại trang chi tiết của chính tin nhắn đó
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("/Details/"))
            {
                returnUrl = null;
            }
            return RedirectToLocal(returnUrl, "Index");
        }
    }
}
