using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCare.Models
{
    public class Service
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên dịch vụ là bắt buộc")]
        [Display(Name = "Tên dịch vụ")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Giá là bắt buộc")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Price { get; set; }

        [Display(Name = "Thời gian (phút)")]
        public int Duration { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }
    }
}