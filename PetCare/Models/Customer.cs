// Models/Customer.cs - Cập nhật thêm
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PetCare.Models
{
    public class Customer
    {
        [Key]
        [Display(Name = "Mã khách hàng")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Giới tính")]
        [StringLength(20)]
        public string Gender { get; set; } = "Không xác định";

        [Display(Name = "CMND/CCCD")]
        [StringLength(20)]
        public string IdentityNumber { get; set; } = string.Empty;

        [Display(Name = "Ngày đăng ký")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();

        // Thêm navigation property cho Appointments
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}