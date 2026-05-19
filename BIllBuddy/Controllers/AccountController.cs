using BillBuddy.BLL.Interfaces;
using BillBuddy.Common.DTOs.UserDTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillBuddy.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AccountController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var result = _authService.Register(dto);

            if (!result)
            {
                ViewBag.Error = "Email already exists.";
                return View(dto);
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = _authService.Login(dto);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View(dto);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role);

            return RedirectToAction("Index", "Bill");
        }
        [HttpPost]
        public IActionResult DeleteAccount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var result = _userService.DeleteOwnAccount(userId.Value);

            HttpContext.Session.Clear();

            if (result)
            {
                TempData["Success"] = "Your account has been deleted successfully.";
                return RedirectToAction("Register");
            }

            TempData["Error"] = "Account could not be deleted.";
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            return View(new ChangePasswordDTO());
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordDTO dto)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            if (dto.NewPassword != dto.ConfirmPassword)
            {
                ViewBag.Error = "New password and confirm password do not match.";
                return View(dto);
            }

            var result = _authService.ChangePassword(userId.Value, dto);

            if (!result)
            {
                ViewBag.Error = "Old password is incorrect.";
                return View(dto);
            }

            TempData["Success"] = "Password changed successfully. Please login again.";

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}