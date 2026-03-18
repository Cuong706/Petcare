using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Models;
using System.Security.Claims;

namespace PetCare.Controllers
{
    [Authorize(Roles = "User", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================== DASHBOARD ==================
        public async Task<IActionResult> Dashboard()
        {
            ViewData["Title"] = "Bảng điều khiển";
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Profile", "Client");

            var pets = await _context.Pets
                .Where(p => p.OwnerId == customer.CustomerId)
                .ToListAsync();

            var appointments = await _context.Appointments
                .Where(a => a.CustomerId == customer.CustomerId)
                .Include(a => a.Service)
                .Include(a => a.Pet)
                .OrderByDescending(a => a.AppointmentDate)
                .Take(5)
                .ToListAsync();

            ViewBag.Pets = pets;
            ViewBag.Appointments = appointments;
            ViewBag.UpcomingCount = await _context.Appointments
                .Where(a => a.CustomerId == customer.CustomerId && 
                           a.AppointmentDate > DateTime.Now && 
                           a.Status != "Cancelled")
                .CountAsync();

            return View(customer);
        }

        // ================== PROFILE ==================
        public async Task<IActionResult> Profile()
        {
            ViewData["Title"] = "Hồ sơ cá nhân";
            var customer = await GetCurrentCustomerAsync();

            // Debug: Nếu chưa có customer record, redirect đến tạo profile
            if (customer == null)
            {
                // User đã đăng nhập nhưng chưa có thông tin Customer
                // Redirect đến EditProfile để tạo mới, hoặc tự động tạo
                return RedirectToAction(nameof(EditProfile));
            }

            return View(customer);
        }

        // ================== EDIT PROFILE ==================
        public async Task<IActionResult> EditProfile()
        {
            ViewData["Title"] = "Chỉnh sửa hồ sơ";
            var customer = await GetCurrentCustomerAsync();

            // Nếu chưa có customer, tạo mới từ User info
            if (customer == null)
            {
                var userName = User.Identity?.Name;
                if (string.IsNullOrEmpty(userName))
                    return RedirectToAction("Login", "Account");

                // Tạo Customer mới từ User
                customer = new Customer
                {
                    Email = userName,
                    FullName = userName.Split('@')[0], // Tạm thời lấy phần trước @
                    RegistrationDate = DateTime.Now,
                    IsActive = true
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                Console.WriteLine($"[DEBUG] Created new customer for {userName}");
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(int id, Customer customer)
        {
            var currentCustomer = await GetCurrentCustomerAsync();
            if (currentCustomer == null || currentCustomer.CustomerId != id) return Unauthorized();

            if (ModelState.IsValid)
            {
                try
                {
                    // Giữ lại các thông tin không thay đổi
                    var existingCustomer = await _context.Customers.FindAsync(id);
                    if (existingCustomer == null) return NotFound();

                    existingCustomer.FullName = customer.FullName;
                    existingCustomer.Phone = customer.Phone;
                    existingCustomer.Address = customer.Address;
                    existingCustomer.DateOfBirth = customer.DateOfBirth;
                    existingCustomer.Gender = customer.Gender;
                    existingCustomer.IdentityNumber = customer.IdentityNumber;
                    existingCustomer.Notes = customer.Notes;

                    _context.Update(existingCustomer);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                    return RedirectToAction(nameof(Profile));
                }
                catch (DbUpdateConcurrencyException)
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật!";
                    return View(customer);
                }
            }
            return View(customer);
        }

        // ================== PETS ==================
        public async Task<IActionResult> MyPets()
        {
            ViewData["Title"] = "Thú cưng của tôi";
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction(nameof(Profile));

            var pets = await _context.Pets
                .Where(p => p.OwnerId == customer.CustomerId)
                .ToListAsync();

            return View(pets);
        }

        // ================== ADD PET ==================
        public IActionResult AddPet()
        {
            ViewData["Title"] = "Thêm thú cưng mới";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPet(Pet pet)
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return Unauthorized();

            if (ModelState.IsValid)
            {
                pet.OwnerId = customer.CustomerId;
                pet.ImageUrl = pet.ImageUrl ?? "/images/pets/default-pet.jpg";

                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm thú cưng thành công!";
                return RedirectToAction(nameof(MyPets));
            }
            return View(pet);
        }

        // ================== EDIT PET ==================
        public async Task<IActionResult> EditPet(int? id)
        {
            if (id == null) return NotFound();

            var customer = await GetCurrentCustomerAsync();
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null || pet.OwnerId != customer?.CustomerId) return Unauthorized();

            ViewData["Title"] = "Chỉnh sửa thú cưng";
            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPet(int id, Pet pet)
        {
            var customer = await GetCurrentCustomerAsync();
            var existingPet = await _context.Pets.FindAsync(id);

            if (existingPet == null || existingPet.OwnerId != customer?.CustomerId) return Unauthorized();

            if (ModelState.IsValid)
            {
                try
                {
                    existingPet.Name = pet.Name;
                    existingPet.Type = pet.Type;
                    existingPet.Breed = pet.Breed;
                    existingPet.Age = pet.Age;
                    existingPet.Gender = pet.Gender;
                    existingPet.Weight = pet.Weight;
                    if (!string.IsNullOrEmpty(pet.ImageUrl))
                        existingPet.ImageUrl = pet.ImageUrl;

                    _context.Update(existingPet);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thú cưng thành công!";
                    return RedirectToAction(nameof(MyPets));
                }
                catch (DbUpdateConcurrencyException)
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật!";
                    return View(pet);
                }
            }
            return View(pet);
        }

        // ================== DELETE PET ==================
        public async Task<IActionResult> DeletePet(int? id)
        {
            if (id == null) return NotFound();

            var customer = await GetCurrentCustomerAsync();
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null || pet.OwnerId != customer?.CustomerId) return Unauthorized();

            ViewData["Title"] = "Xóa thú cưng";
            return View(pet);
        }

        [HttpPost, ActionName("DeletePet")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePetConfirmed(int id)
        {
            var customer = await GetCurrentCustomerAsync();
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null || pet.OwnerId != customer?.CustomerId) return Unauthorized();

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa thú cưng thành công!";
            return RedirectToAction(nameof(MyPets));
        }

        // ================== APPOINTMENTS ==================
        public async Task<IActionResult> MyAppointments()
        {
            ViewData["Title"] = "Lịch hẹn của tôi";
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction(nameof(Profile));

            var appointments = await _context.Appointments
                .Where(a => a.CustomerId == customer.CustomerId)
                .Include(a => a.Service)
                .Include(a => a.Pet)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        // ================== BOOK APPOINTMENT ==================
        public async Task<IActionResult> BookAppointment()
        {
            ViewData["Title"] = "Đặt lịch hẹn";
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return Unauthorized();

            var pets = await _context.Pets
                .Where(p => p.OwnerId == customer.CustomerId)
                .ToListAsync();

            var services = await _context.Services.ToListAsync();

            ViewBag.Pets = new SelectList(pets, "PetId", "Name");
            ViewBag.Services = new SelectList(services, "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(Appointment appointment)
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return Unauthorized();

            // Kiểm tra thú cưng có thuộc về khách hàng không
            var pet = await _context.Pets.FindAsync(appointment.PetId);
            if (pet == null || pet.OwnerId != customer.CustomerId) return Unauthorized();

            // Kiểm tra dịch vụ có tồn tại không
            var service = await _context.Services.FindAsync(appointment.ServiceId);
            if (service == null) return NotFound();

            if (ModelState.IsValid)
            {
                appointment.CustomerId = customer.CustomerId;
                appointment.Status = "Pending";
                appointment.CreatedAt = DateTime.Now;

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đặt lịch hẹn thành công! Vui lòng chờ xác nhận từ quản lý viên.";
                return RedirectToAction(nameof(MyAppointments));
            }

            var pets = await _context.Pets
                .Where(p => p.OwnerId == customer.CustomerId)
                .ToListAsync();
            var services = await _context.Services.ToListAsync();

            ViewBag.Pets = new SelectList(pets, "PetId", "Name", appointment.PetId);
            ViewBag.Services = new SelectList(services, "Id", "Name", appointment.ServiceId);

            return View(appointment);
        }

        // ================== APPOINTMENT DETAILS ==================
        public async Task<IActionResult> AppointmentDetails(int? id)
        {
            if (id == null) return NotFound();

            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return Unauthorized();

            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.AppointmentId == id && a.CustomerId == customer.CustomerId);

            if (appointment == null) return NotFound();

            ViewData["Title"] = "Chi tiết lịch hẹn";
            return View(appointment);
        }

        // ================== CANCEL APPOINTMENT ==================
        [HttpPost]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var customer = await GetCurrentCustomerAsync();
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null || appointment.CustomerId != customer?.CustomerId) return Unauthorized();

            if (appointment.Status == "Completed" || appointment.Status == "Cancelled")
            {
                TempData["ErrorMessage"] = "Không thể hủy lịch hẹn này!";
                return RedirectToAction(nameof(MyAppointments));
            }

            appointment.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hủy lịch hẹn thành công!";
            return RedirectToAction(nameof(MyAppointments));
        }

        // ================== HELPER METHODS ==================
        private async Task<Customer?> GetCurrentCustomerAsync()
        {
            // Lấy username từ Identity
            var userName = User.Identity?.Name;

            Console.WriteLine($"[DEBUG] Current User.Identity.Name: {userName}");
            Console.WriteLine($"[DEBUG] IsAuthenticated: {User.Identity?.IsAuthenticated}");

            if (string.IsNullOrEmpty(userName))
            {
                Console.WriteLine("[DEBUG] userName is null or empty!");
                return null;
            }

            // Tìm customer theo Email (vì UserName trong Identity = Email khi login)
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == userName || c.FullName == userName);

            Console.WriteLine($"[DEBUG] Found customer: {customer?.FullName ?? "NULL"}");

            return customer;
        }
    }
}
