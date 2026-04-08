using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020651.BusinessLayers;
using SV22T1020651.Models.Common;
using SV22T1020651.Models.HR;

namespace SV22T1020651.Admin.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private const int PAGE_SIZE = 5;
        private const string EMPLOYEE_SEARCH = "EmployeeSearchInput";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(EMPLOYEE_SEARCH);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await HRDataService.ListEmployeesAsync(input);
            ApplicationContext.SetSessionData(EMPLOYEE_SEARCH, input);
            return View("Search",result);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee()
            {
                EmployeeID = 0,
                IsWorking = true
            };
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Employee data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật thông tin nhân viên";

                if (string.IsNullOrWhiteSpace(data.FullName))
                    ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập họ tên nhân viên");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email nhân viên");
                else if (!await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID))
                    ModelState.AddModelError(nameof(data.Email), "Email đã được sử dụng bởi nhân viên khác");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (uploadPhoto != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var filePath = Path.Combine(ApplicationContext.WWWRootPath, "images/employees", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                if (string.IsNullOrEmpty(data.Address)) data.Address = "";
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";

                if (data.EmployeeID == 0)
                {
                    await HRDataService.AddEmployeeAsync(data);
                }
                else
                {
                    await HRDataService.UpdateEmployeeAsync(data);
                }
                return RedirectToAction("Index");
            }
            catch //(Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Hệ thống đang bận hoặc dữ liệu không hợp lệ. Vui lòng kiểm tra dữ liệu hoặc thử lại sau");
                return View("Edit", data);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Save(Employee data)
        {
            if (string.IsNullOrWhiteSpace(data.FullName))
                ModelState.AddModelError(nameof(data.FullName), "Tên không được để trống");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung" : "Cập nhật";
                return View("Edit", data);
            }

            if (data.EmployeeID == 0)
                await HRDataService.AddEmployeeAsync(data);
            else
                await HRDataService.UpdateEmployeeAsync(data);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị xóa khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(int id = 0)
        {
            if (id == 0) return RedirectToAction("Index");

            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.CanDelete = true;
            }
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> CanDelete(int id)
        {
            await HRDataService.DeleteEmployeeAsync(id);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> ChangePassword(int id)
        {
            var emp = await HRDataService.GetEmployeeAsync(id);
            if (emp == null) return RedirectToAction("Index");

            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(int id, string newPassword, string confirmPassword)
        {
            var emp = await HRDataService.GetEmployeeAsync(id);
            if (emp == null) return RedirectToAction("Index");

            if (string.IsNullOrEmpty(newPassword))
                ModelState.AddModelError("", "Nhập mật khẩu");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("", "Không khớp");

            if (!ModelState.IsValid)
                return View(emp);

            await HRDataService.ChangePasswordAsync(id, newPassword);
            ViewBag.SuccessMessage = "Đổi mật khẩu nhân viên thành công.";
            return View(emp);
        }

        public async Task<IActionResult> ChangeRole(int id)
        {
            var emp = await HRDataService.GetEmployeeAsync(id);
            if (emp == null) return RedirectToAction("Index");

            ViewBag.Roles = new List<string> { "Admin", "Manager", "Staff" };
            ViewBag.CurrentRoles = (emp.RoleNames ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);

            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, List<string> roles)
        {
            string roleNames = roles != null ? string.Join(",", roles) : "";
            await HRDataService.ChangeRolesAsync(id, roleNames);
            return RedirectToAction("Index");
        }
    }
}
