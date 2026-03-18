// Models/Appointment.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCare.Models
{
    public class Appointment
    {
        [Key]
        [Display(Name = "Mã lịch hẹn")]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn khách hàng")]
        [Display(Name = "Mã khách hàng")]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thú cưng")]
        [Display(Name = "Mã thú cưng")]
        [ForeignKey("Pet")]
        public int PetId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn dịch vụ")]
        [Display(Name = "Mã dịch vụ")]
        [ForeignKey("Service")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày giờ")]
        [Display(Name = "Ngày giờ lịch hẹn")]
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; } = DateTime.Now;

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Customer? Customer { get; set; }
        public virtual Pet? Pet { get; set; }
        public virtual Service? Service { get; set; }
    }
}