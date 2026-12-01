using System;
using System.Linq;
using System.Web.Mvc;
using RentHouseMVC.Helpers;
using RentHouseMVC.Models;
using RentHouseMVC.Models.ViewModels;

namespace RentHouseMVC.Areas.Admin.Controllers
{
    public class AccountController : AdminBaseController
    {
        // Khóa đăng nhập tạm thời: sai 5 lần trong 15 phút thì khóa 5 phút (theo tên đăng nhập + IP)
        private const int MaxFailedLogins = 5;
        private static readonly TimeSpan LoginWindow = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan LoginLockDuration = TimeSpan.FromMinutes(5);

        // GET: /Admin/Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (Session[SessionKeys.AdminId] != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Admin/Account/Login
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string username = model.Username.Trim();
            string limitKey = AttemptLimiter.KeyFor(Request, "admin-login", username);
            TimeSpan retryAfter;
            if (AttemptLimiter.IsLocked(limitKey, out retryAfter))
            {
                ModelState.AddModelError(string.Empty, "Bạn đã nhập sai quá " + MaxFailedLogins
                    + " lần. Vui lòng thử lại sau " + AttemptLimiter.FormatWait(retryAfter) + ".");
                return View(model);
            }

            // Truy vấn qua EF (tham số hóa), so sánh mật khẩu dạng SHA256
            Account account = db.Accounts.FirstOrDefault(a => a.Username == username);
            if (account == null || !PasswordHelper.Verify(model.Password, account.Password))
            {
                bool locked = AttemptLimiter.Register(limitKey, MaxFailedLogins, LoginWindow, LoginLockDuration);
                ModelState.AddModelError(string.Empty, locked
                    ? "Bạn đã nhập sai " + MaxFailedLogins + " lần. Đăng nhập bị khóa " + AttemptLimiter.FormatWait(LoginLockDuration) + "."
                    : "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            AttemptLimiter.Reset(limitKey);

            Session[SessionKeys.AdminId] = account.AccountId;
            Session[SessionKeys.AdminUsername] = account.Username;
            Session[SessionKeys.AdminFullName] = account.FullName;

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Dashboard");
        }

        // POST: /Admin/Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        // GET: /Admin/Account/ChangePassword
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        // POST: /Admin/Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int accountId = (int)Session[SessionKeys.AdminId];
            Account account = db.Accounts.Find(accountId);
            if (account == null)
            {
                Session.Clear();
                return RedirectToAction("Login");
            }

            if (!PasswordHelper.Verify(model.OldPassword, account.Password))
            {
                ModelState.AddModelError("OldPassword", "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            if (model.NewPassword == model.OldPassword)
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu mới phải khác mật khẩu hiện tại.");
                return View(model);
            }

            account.Password = PasswordHelper.HashSHA256(model.NewPassword);
            db.SaveChanges();

            SetSuccess("Đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.");
            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Admin/Account - Danh sách tài khoản quản trị
        public ActionResult Index()
        {
            ViewBag.CurrentAccountId = Session[SessionKeys.AdminId];
            return View(db.Accounts.OrderBy(a => a.AccountId).ToList());
        }

        // GET: /Admin/Account/Create - Thêm tài khoản quản trị
        public ActionResult Create()
        {
            return View(new AccountCreateViewModel());
        }

        // POST: /Admin/Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AccountCreateViewModel model)
        {
            string username = (model.Username ?? string.Empty).Trim();
            if (username.Length > 0 && db.Accounts.Any(a => a.Username == username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var account = new Account
            {
                Username = username,
                FullName = model.FullName.Trim(),
                Password = PasswordHelper.HashSHA256(model.Password)
            };
            db.Accounts.Add(account);
            db.SaveChanges();

            SetSuccess("Đã thêm tài khoản \"" + account.Username + "\".");
            return RedirectToAction("Index");
        }

        // POST: /Admin/Account/Delete/5 - Xóa tài khoản quản trị (không xóa được tài khoản đang đăng nhập)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            Account account = db.Accounts.Find(id);
            if (account == null)
            {
                return HttpNotFound();
            }

            int currentId = (int)Session[SessionKeys.AdminId];
            if (account.AccountId == currentId)
            {
                SetError("Không thể xóa tài khoản bạn đang đăng nhập.");
                return RedirectToAction("Index");
            }
            if (db.Accounts.Count() <= 1)
            {
                SetError("Phải còn ít nhất một tài khoản quản trị.");
                return RedirectToAction("Index");
            }

            db.Accounts.Remove(account);
            db.SaveChanges();
            SetSuccess("Đã xóa tài khoản \"" + account.Username + "\".");
            return RedirectToAction("Index");
        }
    }
}
