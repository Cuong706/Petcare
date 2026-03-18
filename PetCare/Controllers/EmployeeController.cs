using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Models;

namespace PetCare.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // DANH SÁCH NHÂN VIÊN
        // ===============================
        public IActionResult Index()
        {
            ViewData["Title"] = "Quản lý nhân viên";
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // ===============================
        // CHI TIẾT NHÂN VIÊN
        // ===============================
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // ===============================
        // TẠO NHÂN VIÊN (GET)
        // ===============================
        public IActionResult Create()
        {
            ViewBag.Positions = GetPositionList();
            return View();
        }

        // ===============================
        // TẠO NHÂN VIÊN (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.CreatedAt = DateTime.Now;

                _context.Employees.Add(employee);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Thêm nhân viên thành công!";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var e in errors)
                {
                    Console.WriteLine(e.ErrorMessage);
                }
            }

            ViewBag.Positions = GetPositionList();
            return View(employee);
        }

        // ===============================
        // SỬA NHÂN VIÊN (GET)
        // ===============================
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound();

            ViewBag.Positions = GetPositionList();
            return View(employee);
        }

        // ===============================
        // SỬA NHÂN VIÊN (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Employee employee)
        {
            if (id != employee.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(employee);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Cập nhật nhân viên thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Positions = GetPositionList();
            return View(employee);
        }

        // ===============================
        // XÓA NHÂN VIÊN (GET)
        // ===============================
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // ===============================
        // XÓA NHÂN VIÊN (POST)
        // ===============================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }

            TempData["SuccessMessage"] = "Xóa nhân viên thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ===============================
        // DANH SÁCH CHỨC VỤ
        // ===============================
        private SelectList GetPositionList()
        {
            var positions = new[]
            {
                "Bác sĩ thú y",
                "Kỹ thuật viên",
                "Nhân viên spa",
                "Nhân viên chăm sóc",
                "Nhân viên lễ tân",
                "Quản lý"
            };

            return new SelectList(positions);
        }
    }
}