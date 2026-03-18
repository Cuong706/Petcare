using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCare.Models
{
    public class Employee
    {
        [Key]  // Chỉ cần một trong hai: Hoặc Id, hoặc EmployeeId
        [Display(Name = "Mã nhân viên")]
        public int Id { get; set; }  // Giữ lại Id, xóa EmployeeId

        [Required(ErrorMessage = "Tên nhân viên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        [Display(Name = "Tên nhân viên")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Phòng ban")]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;  // Giữ một property Department duy nhất

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chức vụ là bắt buộc")]
        [Display(Name = "Chức vụ")]
        [StringLength(50)]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Ngày bắt đầu làm việc")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Display(Name = "Mức lương")]
        [Range(0, double.MaxValue, ErrorMessage = "Mức lương phải lớn hơn 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }

        [Display(Name = "Địa chỉ")]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Giới tính")]
        [StringLength(20)]
        public string Gender { get; set; } = "Không xác định";

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        public DateTime? UpdatedAt { get; set; }
    }
}