using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RentHouseMVC.Helpers;
using RentHouseMVC.Models;
using RentHouseMVC.Models.ViewModels;

namespace RentHouseMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly RentHouseDBContext db = new RentHouseDBContext();

        // GET: / hoặc /Home/Index - Trang chủ
        public ActionResult Index()
        {
            var model = new HomeViewModel
            {
                // 6 nhà còn trống mới đăng gần nhất
                LatestHouses = db.Houses
                    .Include(h => h.Category)
                    .Where(h => h.Status == HouseStatus.Available)
                    .OrderByDescending(h => h.PostedDate)
                    .ThenByDescending(h => h.HouseId)
                    .Take(6)
                    .ToList(),
                Categories = db.GetCategorySummaries(),
                TotalHouses = db.Houses.Count(),
                AvailableHouses = db.Houses.Count(h => h.Status == HouseStatus.Available),
                TotalDistricts = db.Houses.Select(h => h.District).Distinct().Count(),
                TotalRequests = db.RentalRequests.Count()
            };
            return View(model);
        }

        // GET: /Home/About - Giới thiệu
        public ActionResult About()
        {
            ViewBag.TotalHouses = db.Houses.Count();
            ViewBag.TotalCategories = db.Categories.Count();
            ViewBag.TotalRequests = db.RentalRequests.Count();
            return View();
        }

        // GET: /Home/Contact - Liên hệ (thông tin văn phòng + form gửi tin nhắn)
        public ActionResult Contact()
        {
            return View(new ContactFormModel());
        }

        // POST: /Home/Contact - Lưu tin nhắn vào bảng ContactMessage để quản trị viên xem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactFormModel model)
        {
            // Honeypot: ô "Website" bị ẩn với người dùng; nếu có dữ liệu thì là bot => giả vờ thành công, không lưu
            if (!string.IsNullOrEmpty(model.Website))
            {
                TempData["Success"] = "Cảm ơn bạn đã liên hệ!";
                return RedirectToAction("Contact");
            }

            if (!string.IsNullOrEmpty(model.Subject) && !ContactSubjects.All.Contains(model.Subject))
            {
                ModelState.AddModelError("Subject", "Chủ đề không hợp lệ");
            }

            // Chống gửi liên tục: tối đa 5 tin nhắn / 10 phút cho mỗi địa chỉ IP
            string limitKey = AttemptLimiter.KeyFor(Request, "contact");
            TimeSpan retryAfter;
            if (AttemptLimiter.IsLocked(limitKey, out retryAfter))
            {
                ModelState.AddModelError(string.Empty, "Bạn đã gửi nhiều tin nhắn liên tiếp. Vui lòng thử lại sau "
                    + AttemptLimiter.FormatWait(retryAfter) + ".");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var message = new ContactMessage
            {
                FullName = model.FullName.Trim(),
                Phone = model.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                Subject = model.Subject,
                Content = model.Content.Trim(),
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            db.ContactMessages.Add(message);
            db.SaveChanges();
            AttemptLimiter.Register(limitKey, 5, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));

            TempData["Success"] = "Cảm ơn " + message.FullName + "! Tin nhắn đã được gửi, chúng tôi sẽ phản hồi qua số "
                + message.Phone + " trong giờ làm việc.";
            return RedirectToAction("Contact");
        }

        // Child action: menu "Loại nhà" trên thanh điều hướng (_Layout)
        [ChildActionOnly]
        public ActionResult CategoryMenu()
        {
            List<CategorySummary> categories;
            try
            {
                categories = db.GetCategorySummaries();
            }
            catch (Exception ex)
            {
                // Không để lỗi kết nối database làm hỏng cả layout
                System.Diagnostics.Trace.TraceError("[RentHouseMVC] CategoryMenu: " + ex.Message);
                categories = new List<CategorySummary>();
            }
            return PartialView("_CategoryMenu", categories);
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
