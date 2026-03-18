using System.ComponentModel.DataAnnotations;

namespace PetCare.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Khởi tạo mặc định
        public string Role { get; set; } = string.Empty;
    }
}