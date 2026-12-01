using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RentHouseMVC.Helpers;
using RentHouseMVC.Models;
using RentHouseMVC.Models.ViewModels;

namespace RentHouseMVC.Controllers
{
    /// <summary>
    /// Khách tra cứu và tự hủy lịch hẹn xem nhà (không cần tài khoản):
    /// nhập mã lịch hẹn + số điện thoại đã dùng khi đặt, phải khớp cả hai.
    /// </summary>
    public class BookingController : Controller
    {
        // Chống dò mã: sai 10 lần trong 10 phút thì khóa tra cứu 10 phút (theo IP)
        private const int MaxFailedLookups = 10;
        private static readonly TimeSpan LookupWindow = TimeSpan.FromMinutes(10);

        private readonly RentHouseDBContext db = new RentHouseDBContext();

        // GET: /Booking/Lookup?code=13 - Form tra cứu (mã có thể điền sẵn từ đường link sau khi đặt lịch)
        public ActionResult Lookup(int? code)
        {
            var model = new BookingLookupViewModel { Code = code };

            // Vừa hủy lịch xong (Post/Redirect/Get): hiện lại kết quả
            int? lookupId = TempData["LookupId"] as int?;
            string lookupPhone = TempData["LookupPhone"] as string;
            if (lookupId.HasValue && !string.IsNullOrEmpty(lookupPhone))
            {
                model.Code = lookupId;
                model.Phone = lookupPhone;
                model.Result = FindRequest(lookupId.Value, lookupPhone);
            }
            return View(model);
        }

        // POST: /Booking/Lookup - Tra cứu theo mã + số điện thoại
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Lookup(BookingLookupViewModel model)
        {
            model.Result = null;
            string limitKey = AttemptLimiter.KeyFor(Request, "booking-lookup");
            TimeSpan retryAfter;
            if (AttemptLimiter.IsLocked(limitKey, out retryAfter))
            {
                ModelState.AddModelError(string.Empty, "Bạn đã tra cứu sai quá nhiều lần. Vui lòng thử lại sau "
                    + AttemptLimiter.FormatWait(retryAfter) + ".");
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Result = FindRequest(model.Code.Value, model.Phone);
            if (model.Result == null)
            {
                AttemptLimiter.Register(limitKey, MaxFailedLookups, LookupWindow, LookupWindow);
                ModelState.AddModelError(string.Empty, "Không tìm thấy lịch hẹn khớp với mã và số điện thoại này. Bạn kiểm tra lại giúp nhé.");
            }
            return View(model);
        }

        // POST: /Booking/Cancel - Khách tự hủy lịch hẹn đang chờ duyệt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int? code, string phone)
        {
            RentalRequest request = code.HasValue ? FindRequest(code.Value, phone) : null;
            if (request == null)
            {
                TempData["Error"] = "Không tìm thấy lịch hẹn cần hủy.";
                return RedirectToAction("Lookup");
            }

            if (request.Status != RequestStatus.Pending)
            {
                TempData["Error"] = "Lịch hẹn #" + code + " đang ở trạng thái \"" + request.Status
                    + "\" nên không tự hủy được. Vui lòng gọi 1900 6868 nếu cần đổi lịch.";
            }
            else if (request.ViewingDate <= DateTime.Now)
            {
                TempData["Error"] = "Lịch hẹn #" + code + " đã qua giờ hẹn nên không hủy được.";
            }
            else
            {
                request.Status = RequestStatus.Cancelled;
                db.SaveChanges();
                TempData["Success"] = "Đã hủy lịch hẹn #" + code + ". Bạn có thể đặt lịch khác bất cứ lúc nào.";
            }

            TempData["LookupId"] = request.RequestId;
            TempData["LookupPhone"] = phone;
            return RedirectToAction("Lookup");
        }

        // Tìm theo mã, sau đó so khớp số điện thoại đã chuẩn hóa (0901 234 567 = +84901234567)
        private RentalRequest FindRequest(int code, string phone)
        {
            RentalRequest request = db.RentalRequests
                .Include(r => r.House.Category)
                .FirstOrDefault(r => r.RequestId == code);
            if (request == null || !PhoneHelper.AreEqual(request.CustomerPhone, phone))
            {
                return null;
            }
            return request;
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
