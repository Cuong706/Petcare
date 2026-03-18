using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Thêm
using PetCare.Data; // Thêm
using PetCare.Models;
using System.Linq;

namespace PetCare.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PetApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context; // Thay thế data giả

        public PetApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Xóa toàn bộ static List ở đây...

        // GET: api/PetApi
        [HttpGet]
        public async Task<IActionResult> GetPets()
        {
            var pets = await _context.Pets.ToListAsync();
            return Ok(pets);
        }

        // GET: api/PetApi/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPet(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Không tìm thấy thú cưng với ID {id}" });
            return Ok(pet);
        }

        // GET: api/PetApi/owner/{ownerId}
        [HttpGet("owner/{ownerId}")]
        public async Task<IActionResult> GetPetsByOwner(int ownerId)
        {
            var pets = await _context.Pets
                .Where(p => p.OwnerId == ownerId)
                .ToListAsync();

            if (!pets.Any())
                return NotFound(new { message = $"Không tìm thấy thú cưng của chủ sở hữu với ID {ownerId}" });

            return Ok(pets);
        }

        // GET: api/PetApi/types
        [HttpGet("types")]
        public async Task<IActionResult> GetPetTypes()
        {
            var types = await _context.Pets
                .Select(p => p.Type)
                .Distinct()
                .ToListAsync();
            return Ok(types);
        }

        // GET: api/PetApi/enums
        [HttpGet("enums")]
        public IActionResult GetEnums()
        {
            var result = new
            {
                PetTypes = Enums.PetTypes.GetAll(),
                PetGenders = Enums.PetGenders.GetAll(),
                HealthStatuses = Enums.HealthStatuses.GetAll()
            };
            return Ok(result);
        }

        // GET: api/PetApi/customers
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Customers.ToListAsync();
            return Ok(customers);
        }

        // POST: api/PetApi
        [HttpPost]
        public async Task<IActionResult> CreatePet([FromBody] Pet pet)
        {
            if (pet == null)
                return BadRequest(new { message = "Dữ liệu thú cưng không hợp lệ" });

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    message = "Dữ liệu không hợp lệ",
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            // Kiểm tra chủ sở hữu tồn tại trong DB
            if (!await _context.Customers.AnyAsync(c => c.CustomerId == pet.OwnerId))
            {
                return BadRequest(new { message = $"Không tìm thấy chủ sở hữu với ID {pet.OwnerId}" });
            }

            pet.RegistrationDate = DateTime.Now;
            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPet), new { id = pet.PetId }, new
            {
                message = "Thêm thú cưng thành công",
                pet
            });
        }

        // PUT: api/PetApi/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePet(int id, [FromBody] Pet pet)
        {
            if (pet == null || id != pet.PetId)
                return BadRequest(new { message = "ID không khớp hoặc dữ liệu không hợp lệ" });

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    message = "Dữ liệu không hợp lệ",
                    errors = ModelState.Values.SelectMany(v => v.Errors)
                });
            }

            var existingPet = await _context.Pets.FindAsync(id);
            if (existingPet == null)
                return NotFound(new { message = $"Không tìm thấy thú cưng với ID {id}" });

            // Kiểm tra chủ sở hữu
            if (!await _context.Customers.AnyAsync(c => c.CustomerId == pet.OwnerId))
            {
                return BadRequest(new { message = $"Không tìm thấy chủ sở hữu với ID {pet.OwnerId}" });
            }

            // Cập nhật
            existingPet.Name = pet.Name;
            existingPet.Type = pet.Type;
            existingPet.Breed = pet.Breed;
            existingPet.Age = pet.Age;
            existingPet.Gender = pet.Gender;
            existingPet.Weight = pet.Weight;
            existingPet.ImageUrl = pet.ImageUrl;
            existingPet.Description = pet.Description;
            existingPet.HealthStatus = pet.HealthStatus;
            existingPet.SpecialNotes = pet.SpecialNotes;
            existingPet.OwnerId = pet.OwnerId;
            existingPet.IsActive = pet.IsActive;
            existingPet.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Cập nhật thú cưng thành công",
                pet = existingPet
            });
        }

        // PATCH: api/PetApi/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdatePetStatus(int id, [FromBody] StatusUpdateRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Status))
                return BadRequest(new { message = "Trạng thái không hợp lệ" });

            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Không tìm thấy thú cưng với ID {id}" });

            pet.HealthStatus = request.Status;
            pet.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Cập nhật trạng thái sức khỏe thành công",
                pet
            });
        }

        // PATCH: api/PetApi/{id}/active
        [HttpPatch("{id}/active")]
        public async Task<IActionResult> TogglePetActive(int id, [FromBody] ActiveUpdateRequest request)
        {
            if (request == null)
                return BadRequest(new { message = "Dữ liệu không hợp lệ" });

            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Không tìm thấy thú cưng với ID {id}" });

            pet.IsActive = request.IsActive;
            pet.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = pet.IsActive ? "Đã kích hoạt thú cưng" : "Đã vô hiệu hóa thú cưng",
                pet
            });
        }

        // DELETE: api/PetApi/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePet(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Không tìm thấy thú cưng với ID {id}" });

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa thú cưng thành công",
                deletedId = id
            });
        }

        // GET: api/PetApi/search
        [HttpGet("search")]
        public async Task<IActionResult> SearchPets([FromQuery] string name, [FromQuery] string type, [FromQuery] string breed)
        {
            var query = _context.Pets.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(p => p.Name.Contains(name));

            if (!string.IsNullOrEmpty(type))
                query = query.Where(p => p.Type == type);

            if (!string.IsNullOrEmpty(breed))
                query = query.Where(p => p.Breed.Contains(breed));

            var results = await query.ToListAsync();

            if (!results.Any())
                return NotFound(new { message = "Không tìm thấy thú cưng nào phù hợp" });

            return Ok(results);
        }

        // GET: api/PetApi/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetPetStats()
        {
            var pets = await _context.Pets.ToListAsync();

            var stats = new
            {
                TotalPets = pets.Count,
                ActivePets = pets.Count(p => p.IsActive),
                ByType = pets.GroupBy(p => p.Type)
                             .Select(g => new { Type = g.Key, Count = g.Count() })
                             .ToList(),
                ByGender = pets.GroupBy(p => p.Gender)
                               .Select(g => new { Gender = g.Key, Count = g.Count() })
                               .ToList(),
                AverageAge = pets.Any() ? pets.Average(p => p.Age ?? 0) : 0,
                AverageWeight = pets.Any() ? pets.Average(p => p.Weight ?? 0) : 0,
                ByHealthStatus = pets.GroupBy(p => p.HealthStatus)
                                     .Select(g => new { HealthStatus = g.Key, Count = g.Count() })
                                     .ToList()
            };

            return Ok(stats);
        }
    }

    // Request models giữ nguyên
    public class StatusUpdateRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    public class ActiveUpdateRequest
    {
        public bool IsActive { get; set; }
    }
}