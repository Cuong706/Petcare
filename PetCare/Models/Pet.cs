// Models/Pet.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCare.Models
{
    public class Pet
    {
        [Key]
        [Display(Name = "Mã thú cưng")]
        public int PetId { get; set; }
        public virtual Customer? Owner { get; set; }

        [Required(ErrorMessage = "Mã chủ sở hữu là bắt buộc")]
        [Display(Name = "Mã chủ sở hữu")]
        [ForeignKey("Owner")]
        public int OwnerId { get; set; }

        [Required(ErrorMessage = "Tên thú cưng là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        [Display(Name = "Tên thú cưng")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Loại thú cưng là bắt buộc")]
        [Display(Name = "Loại")]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;

        [Display(Name = "Giống")]
        [StringLength(100)]
        public string Breed { get; set; } = string.Empty;

        [Display(Name = "Tuổi")]
        [Range(0, 100, ErrorMessage = "Tuổi phải từ 0 đến 100")]
        public int? Age { get; set; }

        [Display(Name = "Giới tính")]
        [StringLength(10)]
        public string Gender { get; set; } = "Chưa xác định";

        [Display(Name = "Cân nặng (kg)")]
        [Range(0.1, 200, ErrorMessage = "Cân nặng phải từ 0.1 đến 200 kg")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Weight { get; set; }

        [Display(Name = "Hình ảnh")]
        [StringLength(500)]
        public string ImageUrl { get; set; } = "/images/pets/default-pet.jpg";

        [Display(Name = "Mô tả")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Tình trạng sức khỏe")]
        [StringLength(200)]
        public string HealthStatus { get; set; } = "Tốt";

        [Display(Name = "Ngày đăng ký")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        public DateTime? UpdatedDate { get; set; }

        [Display(Name = "Ghi chú đặc biệt")]
        [StringLength(500)]
        public string SpecialNotes { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; } = true;

        // Navigation property
    }
}