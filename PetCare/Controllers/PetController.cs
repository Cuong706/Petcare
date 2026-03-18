using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore; // Thêm
using PetCare.Data; // Thêm
using PetCare.Models;
using System;
using System.Linq;

namespace PetCare.Controllers
{
    [Authorize]
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context; // Thay thế data giả

        public PetController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Xóa hoàn toàn phần này:
        // private static List<Pet> _pets = new List<Pet> { ... };
        // private static List<Customer> _customers = new List<...>();

        // ================== HÀM LOAD DROPDOWN ==================
        private void LoadCreateEditViewBags()
        {
            ViewBag.PetTypes = Enums.PetTypes.GetAll()
                .Select(x => new SelectListItem { Value = x, Text = x })
                .ToList();

            ViewBag.PetGenders = Enums.PetGenders.GetAll()
                .Select(x => new SelectListItem { Value = x, Text = x })
                .ToList();

            ViewBag.HealthStatuses = Enums.HealthStatuses.GetAll()
                .Select(x => new SelectListItem { Value = x, Text = x })
                .ToList();

            // Lấy customers từ database
            ViewBag.Customers = _context.Customers
                .Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = $"{c.FullName} ({c.Phone})"
                }).ToList();
        }

        // ================== INDEX ==================
        public async Task<IActionResult> Index() // Thêm async
        {
            ViewData["Title"] = "Quản lý thú cưng";
            var pets = await _context.Pets
                .Include(p => p.Owner) // Include navigation property
                .ToListAsync();
            return View(pets);
        }

        // ================== CREATE ==================
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "Thêm thú cưng mới";
            LoadCreateEditViewBags();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet) // Thêm async
        {
            if (ModelState.IsValid)
            {
                pet.RegistrationDate = DateTime.Now;
                _context.Pets.Add(pet);
                await _context.SaveChangesAsync(); // Lưu vào SQL

                TempData["SuccessMessage"] = "Thêm thú cưng thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadCreateEditViewBags();
            ViewData["Title"] = "Thêm thú cưng mới";
            return View(pet);
        }

        // ================== EDIT ==================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null) return NotFound();

            ViewData["Title"] = "Chỉnh sửa thú cưng";
            LoadCreateEditViewBags();
            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pet pet)
        {
            if (id != pet.PetId) return NotFound();

            if (ModelState.IsValid)
            {
                pet.UpdatedDate = DateTime.Now;
                _context.Pets.Update(pet);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadCreateEditViewBags();
            return View(pet);
        }

        // ================== DETAILS (Thêm mới) ==================
        public async Task<IActionResult> Details(int id)
        {
            var pet = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.PetId == id);

            if (pet == null) return NotFound();
            return View(pet);
        }

        // ================== DELETE (Thêm mới) ==================
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null) return NotFound();
            return View(pet);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa thú cưng thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}