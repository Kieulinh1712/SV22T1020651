using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Partner;
using SV22T1020651.Shop.AppCodes;
using SV22T1020651.Shop.Models.Account;
using SV22T1020651.Shop.Services;
using System.Security.Claims;

namespace SV22T1020651.Shop.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login(string returnUrl = "")
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Product");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var customer = await CustomerAccountService.AuthenticateAsync(model.Email, model.Password);
            if (customer == null)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            await SignInAsync(customer, model.RememberMe);

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Product");
        }

        public async Task<IActionResult> Register()
        {
            ViewBag.Provinces = await CustomerOrderService.GetProvinceOptionsAsync();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            ViewBag.Provinces = await CustomerOrderService.GetProvinceOptionsAsync();
            if (!ModelState.IsValid)
                return View(model);

            var result = await CustomerAccountService.RegisterAsync(model);
            if (!result.Success || result.Customer == null)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Tài khoản của bạn đã được tạo thành công. Vui lòng đăng nhập để tiếp tục.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var model = await CustomerAccountService.GetProfileAsync(User.GetCustomerId());
            if (model == null)
                return RedirectToAction(nameof(Login));

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            model.CustomerID = User.GetCustomerId();
            if (!ModelState.IsValid)
                return View(model);

            var result = await CustomerAccountService.UpdateProfileAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return View(model);
            }

            var customer = await PartnerDataService.GetCustomerAsync(model.CustomerID);
            if (customer != null)
                await SignInAsync(customer, true);

            TempData["SuccessMessage"] = "Thông tin cá nhân đã được cập nhật.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await CustomerAccountService.ChangePasswordAsync(User.GetCustomerId(), model.CurrentPassword, model.NewPassword);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Mật khẩu đã được thay đổi.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        private async Task SignInAsync(Customer customer, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, customer.CustomerID.ToString()),
                new(ClaimTypes.Name, customer.CustomerName),
                new(ClaimTypes.Email, customer.Email),
                new(ClaimTypes.Role, "Customer")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = isPersistent });
        }
    }
}
