// Models/ViewModels/PetCreateViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace PetCare.Models.ViewModels
{
    public class PetCreateViewModel
    {
        [Required(ErrorMessage = "Tên thú cưng là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        [Display(Name = "Tên thú cưng")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Loại thú cưng là bắt buộc")]
        [Display(Name = "Loại")]
        public string Type { get; set; } = string.Empty;

        [Display(Name = "Giống")]
        [StringLength(100)]
        public string Breed { get; set; } = string.Empty;

        [Display(Name = "Tuổi")]
        [Range(0, 100, ErrorMessage = "Tuổi phải từ 0 đến 100")]
        public int? Age { get; set; }

        [Display(Name = "Giới tính")]
        public string Gender { get; set; } = "Chưa xác định";

        [Display(Name = "Cân nặng (kg)")]
        [Range(0.1, 200, ErrorMessage = "Cân nặng phải từ 0.1 đến 200 kg")]
        public decimal? Weight { get; set; }

        [Display(Name = "Hình ảnh")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Mô tả")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Tình trạng sức khỏe")]
        [StringLength(200)]
        public string HealthStatus { get; set; } = "Tốt";

        [Display(Name = "Ghi chú đặc biệt")]
        [StringLength(500)]
        public string SpecialNotes { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn chủ sở hữu")]
        [Display(Name = "Chủ sở hữu")]
        public int OwnerId { get; set; }
    }
}