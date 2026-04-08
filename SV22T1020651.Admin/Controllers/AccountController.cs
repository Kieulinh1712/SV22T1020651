using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;

namespace SV22T1020651.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến tài khoản
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Title = "Thay đổi mật khẩu";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            ViewBag.Title = "Thay đổi mật khẩu";

            if (string.IsNullOrWhiteSpace(oldPassword))
                ModelState.AddModelError("Error", "Vui lòng nhập mật khẩu cũ");
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("Error", "Vui lòng nhập mật khẩu mới");
            if (newPassword != confirmPassword)
                ModelState.AddModelError("Error", "Mật khẩu xác nhận không khớp");

            var currentUser = User.GetUserData();
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.UserName))
                ModelState.AddModelError("Error", "Không xác định được tài khoản đăng nhập");

            if (!ModelState.IsValid)
                return View();

            string oldPasswordHash = CryptHelper.HashMD5(oldPassword);
            string newPasswordHash = CryptHelper.HashMD5(newPassword);

            var account = await SecurityDataService.AuthenticateEmployeeAsync(currentUser!.UserName!, oldPasswordHash);
            if (account == null)
            {
                ModelState.AddModelError("Error", "Mật khẩu cũ không đúng");
                return View();
            }

            bool success = await SecurityDataService.ChangeEmployeePasswordAsync(currentUser.UserName!, newPasswordHash);
            if (!success)
            {
                ModelState.AddModelError("Error", "Không thể đổi mật khẩu lúc này");
                return View();
            }

            ViewBag.SuccessMessage = "Đổi mật khẩu thành công";
            return View();
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Đăng nhập
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.UserName = username;

            if (string.IsNullOrWhiteSpace(username))
                ModelState.AddModelError("username", "Vui lòng nhập email");

            if (string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError("password", "Vui lòng nhập mật khẩu");

            if (!ModelState.IsValid)
                return View();

            bool accountExists = await SecurityDataService.EmployeeExistsAsync(username);
            if (!accountExists)
            {
                ModelState.AddModelError("username", "Email không đúng");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);
            var userAccount = await SecurityDataService.AuthenticateEmployeeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("password", "Mật khẩu không đúng");
                return View();
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList()
            };

            var principal = userData.CreatePrincipal();

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction("Index", "Home");
        }
    }
}
