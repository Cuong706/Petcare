// Models/ViewModels/ReportViewModels.cs
using System.ComponentModel.DataAnnotations;

namespace PetCare.Models.ViewModels
{
    // ViewModel cho báo cáo doanh thu theo tháng
    public class MonthlyRevenueViewModel
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;

        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal TotalRevenue { get; set; }

        public int TotalAppointments { get; set; }

        // Tính trung bình doanh thu mỗi lịch hẹn
        public decimal AverageRevenuePerAppointment =>
            TotalAppointments > 0 ? TotalRevenue / TotalAppointments : 0;
    }

    // ViewModel cho dịch vụ phổ biến
    public class PopularServiceViewModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;

        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        public int TotalBookings { get; set; }

        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal TotalRevenue { get; set; }

        public double Percentage { get; set; }

        // Rank trong danh sách
        public int Rank { get; set; }
    }

    // ViewModel cho dữ liệu biểu đồ
    public class ChartDataViewModel
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    // ViewModel cho tổng quan dashboard
    public class DashboardStatsViewModel
    {
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalPets { get; set; }
        public int TotalServices { get; set; }
        public decimal RevenueGrowth { get; set; }
    }
}