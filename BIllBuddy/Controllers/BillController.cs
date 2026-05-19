using Microsoft.AspNetCore.Mvc;
using BillBuddy.BLL.Interfaces;
using BillBuddy.Common.DTOs.BillDTOs;
using BillBuddy.Filters;
namespace BillBuddy.Controllers
{
    [CustomAuthorize]
    public class BillController : Controller
    {
        private readonly IBillService billService;

        public BillController(IBillService billService)
        {
            this.billService = billService;
        }

        [HttpGet]
        public IActionResult Index(string? category, string? status, DateOnly? fromDate, DateOnly? toDate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var bills = billService.FilterBills(userId.Value, category, status, fromDate, toDate);

            ViewBag.Category = category;
            ViewBag.Status = status;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(bills);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var bill = new BillCreateDTO
            {
                DueDate = DateOnly.FromDateTime(DateTime.Today)
            };

            return View(bill);
        }

        [HttpPost]
        public IActionResult Create(BillCreateDTO bill)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(bill);
            }

            billService.AddBill(bill, userId.Value);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var bill = billService.GetBillById(id, userId.Value);

            if (bill == null)
            {
                return RedirectToAction("Index");
            }

            return View(bill);
        }

        [HttpPost]
        public IActionResult Edit(BillUpdateDTO bill)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(bill);
            }

            billService.UpdateBill(bill, userId.Value);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            billService.DeleteBill(id, userId.Value);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarkAsPaid(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            billService.MarkAsPaid(id, userId.Value);

            return RedirectToAction("Index");
        }
    }
}