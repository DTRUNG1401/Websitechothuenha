using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using RentHouseMVC.Helpers;
using RentHouseMVC.Models;
using RentHouseMVC.Models.ViewModels;

namespace RentHouseMVC.Areas.Admin.Controllers
{
    public class RentalRequestController : AdminBaseController
    {
        private const int PageSize = 10;

        // GET: /Admin/RentalRequest?status=Chờ duyệt&keyword=...&page=1
        // Danh sách yêu cầu, lọc theo trạng thái và tìm theo tên / số điện thoại / email / mã yêu cầu
        public ActionResult Index(string status, string keyword, int page = 1)
        {
            IQueryable<RentalRequest> filtered = FilterByKeyword(db.RentalRequests.Include(r => r.House), keyword);

            // Số lượng trên các tab trạng thái tính theo từ khóa đang tìm
            var counts = filtered
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            status = ValidStatusOrNull(status);
            IQueryable<RentalRequest> requests = FilterByStatus(filtered, status);

            var model = new AdminRequestListViewModel
            {
                Status = status,
                Keyword = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(),
                Requests = new PagedList<RentalRequest>(
                    requests.OrderByDescending(r => r.CreatedDate).ThenByDescending(r => r.RequestId), page, PageSize),
                TotalCount = counts.Sum(c => c.Count),
                StatusCounts = counts.ToDictionary(c => c.Status, c => c.Count)
            };
            return View(model);
        }

        // GET: /Admin/RentalRequest/Export?status=...&keyword=... - Xuất danh sách đang lọc ra file Excel (.xlsx)
        public ActionResult Export(string status, string keyword)
        {
            status = ValidStatusOrNull(status);
            var requests = FilterByStatus(FilterByKeyword(db.RentalRequests.Include(r => r.House), keyword), status)
                .OrderByDescending(r => r.CreatedDate)
                .ThenByDescending(r => r.RequestId)
                .ToList();

            var headers = new[] { "Mã", "Khách hàng", "Số điện thoại", "Email", "Mã nhà", "Nhà", "Quận/Huyện",
                "Giờ hẹn xem", "Lời nhắn", "Trạng thái", "Ngày gửi" };
            var widths = new double[] { 8, 24, 15, 28, 8, 48, 14, 18, 40, 12, 18 };
            var rows = requests.Select(r => new object[]
            {
                r.RequestId,
                r.CustomerName,
                r.CustomerPhone,
                r.CustomerEmail,
                r.HouseId,
                r.House.Title,
                r.House.District,
                DisplayHelper.FormatDateTime(r.ViewingDate),
                r.Note,
                r.Status,
                DisplayHelper.FormatDateTime(r.CreatedDate)
            });

            byte[] file = ExcelExporter.Build("Yêu cầu thuê", headers, widths, rows);
            string fileName = "yeu-cau-thue-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".xlsx";
            return File(file, ExcelExporter.ContentType, fileName);
        }

        // GET: /Admin/RentalRequest/Details/5
        public ActionResult Details(int id)
        {
            RentalRequest request = db.RentalRequests
                .Include(r => r.House.Category)
                .FirstOrDefault(r => r.RequestId == id);
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }

        // POST: /Admin/RentalRequest/Approve/5 - Duyệt yêu cầu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Approve(int id, string returnUrl)
        {
            return ChangeStatus(id, RequestStatus.Approved, returnUrl);
        }

        // POST: /Admin/RentalRequest/Cancel/5 - Hủy yêu cầu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id, string returnUrl)
        {
            return ChangeStatus(id, RequestStatus.Cancelled, returnUrl);
        }

        // POST: /Admin/RentalRequest/Delete/5 - Xóa yêu cầu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, string returnUrl)
        {
            RentalRequest request = db.RentalRequests.Find(id);
            if (request == null)
            {
                return HttpNotFound();
            }

            db.RentalRequests.Remove(request);
            db.SaveChanges();
            SetSuccess("Đã xóa yêu cầu #" + id + " của khách hàng " + request.CustomerName + ".");

            // Sau khi xóa không quay lại trang chi tiết của chính yêu cầu đó
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("/Details/"))
            {
                returnUrl = null;
            }
            return RedirectToLocal(returnUrl, "Index");
        }

        private static string ValidStatusOrNull(string status)
        {
            return !string.IsNullOrEmpty(status) && RequestStatus.All.Contains(status) ? status : null;
        }

        private static IQueryable<RentalRequest> FilterByStatus(IQueryable<RentalRequest> requests, string status)
        {
            return status == null ? requests : requests.Where(r => r.Status == status);
        }

        // Tìm theo tên, email, số điện thoại (bỏ qua khoảng trắng / dấu chấm) hoặc mã yêu cầu (VD: "13" hoặc "#13")
        private static IQueryable<RentalRequest> FilterByKeyword(IQueryable<RentalRequest> requests, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return requests;
            }

            string kw = keyword.Trim();
            string digits = new string(kw.Where(char.IsDigit).ToArray());
            bool byPhone = digits.Length >= 3;
            int requestId;
            bool byId = int.TryParse(kw.TrimStart('#'), out requestId);

            return requests.Where(r => r.CustomerName.Contains(kw)
                                    || (r.CustomerEmail != null && r.CustomerEmail.Contains(kw))
                                    || (byPhone && r.CustomerPhone.Contains(digits))
                                    || (byId && r.RequestId == requestId));
        }

        private ActionResult ChangeStatus(int id, string newStatus, string returnUrl)
        {
            RentalRequest request = db.RentalRequests.Find(id);
            if (request == null)
            {
                return HttpNotFound();
            }

            if (request.Status == newStatus)
            {
                SetError("Yêu cầu #" + id + " đã ở trạng thái \"" + newStatus + "\".");
            }
            else
            {
                request.Status = newStatus;
                db.SaveChanges();
                SetSuccess("Yêu cầu #" + id + " của " + request.CustomerName + " đã chuyển sang \"" + newStatus + "\".");
            }
            return RedirectToLocal(returnUrl, "Index");
        }
    }
}
