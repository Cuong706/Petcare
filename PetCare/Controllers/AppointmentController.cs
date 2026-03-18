// Controllers/AppointmentController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Models;

namespace PetCare.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================== INDEX ==================
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Quản lý lịch hẹn";
            var appointments = await _context.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        // ================== CREATE ==================
        public IActionResult Create()
        {
            ViewData["Title"] = "Đặt lịch hẹn mới";
            LoadViewBags();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            // Kiểm tra trùng lịch (cùng ngày, cùng giờ, cùng dịch vụ)
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    a.AppointmentDate.Date == appointment.AppointmentDate.Date &&
                    a.AppointmentDate.Hour == appointment.AppointmentDate.Hour &&
                    a.ServiceId == appointment.ServiceId &&
                    a.Status != "Cancelled");

            if (existingAppointment != null)
            {
                ModelState.AddModelError("", "Đã có lịch hẹn khác vào khung giờ này cho dịch vụ này!");
            }

            if (ModelState.IsValid)
            {
                appointment.CreatedAt = DateTime.Now;
                appointment.Status = "Pending";

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đặt lịch hẹn thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadViewBags(appointment.CustomerId, appointment.PetId, appointment.ServiceId);
            return View(appointment);
        }

        // ================== EDIT ==================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            ViewData["Title"] = "Chỉnh sửa lịch hẹn";
            LoadViewBags(appointment.CustomerId, appointment.PetId, appointment.ServiceId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.AppointmentId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật lịch hẹn thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.AppointmentId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadViewBags(appointment.CustomerId, appointment.PetId, appointment.ServiceId);
            return View(appointment);
        }

        // ================== DETAILS ==================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        // ================== DELETE ==================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa lịch hẹn thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ================== UPDATE STATUS ==================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            appointment.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Cập nhật trạng thái thành '{status}'!";
            return RedirectToAction(nameof(Index));
        }

        // ================== GET PETS BY CUSTOMER (AJAX) ==================
        [HttpGet]
        public async Task<IActionResult> GetPetsByCustomer(int customerId)
        {
            var pets = await _context.Pets
                .Where(p => p.OwnerId == customerId && p.IsActive)
                .Select(p => new { p.PetId, p.Name, p.Type, p.Breed })
                .ToListAsync();

            return Json(pets);
        }

        // ================== HELPERS ==================
        private void LoadViewBags(int? selectedCustomer = null, int? selectedPet = null, int? selectedService = null)
        {
            // Load Customers
            ViewBag.Customers = _context.Customers
                .Where(c => c.IsActive)
                .Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = $"{c.FullName} ({c.Phone})"
                }).ToList();

            // Load Pets (nếu có selectedCustomer thì chỉ load pet của khách đó)
            var petsQuery = _context.Pets.Where(p => p.IsActive).AsQueryable();
            if (selectedCustomer.HasValue)
            {
                petsQuery = petsQuery.Where(p => p.OwnerId == selectedCustomer.Value);
            }

            ViewBag.Pets = petsQuery
                .Select(p => new SelectListItem
                {
                    Value = p.PetId.ToString(),
                    Text = $"{p.Name} ({p.Type} - {p.Breed})"
                }).ToList();

            // Load Services
            ViewBag.Services = _context.Services
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Name} ({s.Price:N0}đ - {s.Duration} phút)"
                }).ToList();

            // Load Status List
            ViewBag.StatusList = new List<SelectListItem>
            {
                new SelectListItem { Value = "Pending", Text = "Chờ xác nhận" },
                new SelectListItem { Value = "Confirmed", Text = "Đã xác nhận" },
                new SelectListItem { Value = "Completed", Text = "Hoàn thành" },
                new SelectListItem { Value = "Cancelled", Text = "Đã hủy" }
            };
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.AppointmentId == id);
        }
    }
}