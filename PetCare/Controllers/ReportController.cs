using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Models.ViewModels;

namespace PetCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Report/Revenue
        public async Task<IActionResult> Revenue(int? year)
        {
            ViewData["Title"] = "Báo cáo doanh thu";

            // Mặc định lấy năm hiện tại
            int selectedYear = year ?? DateTime.Now.Year;
            ViewBag.SelectedYear = selectedYear;

            // Lấy danh sách năm có dữ liệu
            var availableYears = await _context.Appointments
                .Where(a => a.Status == "Completed")
                .Select(a => a.AppointmentDate.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            if (!availableYears.Contains(selectedYear))
            {
                availableYears.Add(selectedYear);
                availableYears = availableYears.OrderByDescending(y => y).ToList();
            }
            ViewBag.AvailableYears = availableYears;

            // Thống kê doanh thu theo tháng
            var monthlyRevenue = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed" && a.AppointmentDate.Year == selectedYear)
                .GroupBy(a => a.AppointmentDate.Month)
                .Select(g => new MonthlyRevenueViewModel
                {
                    Month = g.Key,
                    MonthName = GetMonthName(g.Key),
                    TotalRevenue = g.Sum(a => a.Service.Price),
                    TotalAppointments = g.Count()
                })
                .OrderBy(x => x.Month)
                .ToListAsync();

            // Điền đầy đủ 12 tháng
            var fullYearData = new List<MonthlyRevenueViewModel>();
            for (int i = 1; i <= 12; i++)
            {
                var monthData = monthlyRevenue.FirstOrDefault(m => m.Month == i);
                if (monthData == null)
                {
                    monthData = new MonthlyRevenueViewModel
                    {
                        Month = i,
                        MonthName = GetMonthName(i),
                        TotalRevenue = 0,
                        TotalAppointments = 0
                    };
                }
                fullYearData.Add(monthData);
            }

            // Tổng doanh thu năm
            ViewBag.TotalYearRevenue = fullYearData.Sum(m => m.TotalRevenue);
            ViewBag.TotalYearAppointments = fullYearData.Sum(m => m.TotalAppointments);

            // So sánh với năm trước
            var lastYear = selectedYear - 1;
            var lastYearRevenue = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed" && a.AppointmentDate.Year == lastYear)
                .SumAsync(a => a.Service.Price);

            ViewBag.LastYearRevenue = lastYearRevenue;
            ViewBag.RevenueGrowth = lastYearRevenue > 0
                ? ((ViewBag.TotalYearRevenue - lastYearRevenue) / lastYearRevenue * 100)
                : 0;

            return View(fullYearData);
        }

        // GET: /Report/PopularServices
        public async Task<IActionResult> PopularServices(DateTime? fromDate, DateTime? toDate)
        {
            ViewData["Title"] = "Thống kê dịch vụ phổ biến";

            // Mặc định lấy từ đầu năm đến hiện tại
            DateTime startDate = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            DateTime endDate = toDate ?? DateTime.Now;

            ViewBag.FromDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate.ToString("yyyy-MM-dd");

            // Thống kê dịch vụ phổ biến
            var popularServices = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed" &&
                            a.AppointmentDate >= startDate &&
                            a.AppointmentDate <= endDate)
                .GroupBy(a => new { a.ServiceId, a.Service.Name, a.Service.Price })
                .Select(g => new PopularServiceViewModel
                {
                    ServiceId = g.Key.ServiceId,
                    ServiceName = g.Key.Name,
                    Price = g.Key.Price,
                    TotalBookings = g.Count(),
                    TotalRevenue = g.Count() * g.Key.Price,
                    Percentage = 0 // Sẽ tính sau
                })
                .OrderByDescending(x => x.TotalBookings)
                .ToListAsync();

            // Tính phần trăm
            int totalBookings = popularServices.Sum(s => s.TotalBookings);
            foreach (var service in popularServices)
            {
                service.Percentage = totalBookings > 0
                    ? (double)service.TotalBookings / totalBookings * 100
                    : 0;
            }

            ViewBag.TotalBookings = totalBookings;
            ViewBag.TotalRevenue = popularServices.Sum(s => s.TotalRevenue);

            // Top 5 dịch vụ
            ViewBag.Top5Services = popularServices.Take(5).ToList();

            return View(popularServices);
        }

        // GET: /Report/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            ViewData["Title"] = "Tổng quan báo cáo";

            var currentYear = DateTime.Now.Year;
            var currentMonth = DateTime.Now.Month;
            var today = DateTime.Now.Date;

            // Thống kê tổng quan
            var totalRevenue = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed")
                .SumAsync(a => (decimal?)a.Service.Price) ?? 0;

            var monthlyRevenue = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed" &&
                            a.AppointmentDate.Year == currentYear &&
                            a.AppointmentDate.Month == currentMonth)
                .SumAsync(a => (decimal?)a.Service.Price) ?? 0;

            var todayAppointments = await _context.Appointments
                .CountAsync(a => a.AppointmentDate.Date == today);

            var totalCustomers = await _context.Customers.CountAsync();
            var totalPets = await _context.Pets.CountAsync();
            var totalServices = await _context.Services.CountAsync();

            // Dịch vụ phổ biến nhất tháng
            var topService = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Status == "Completed" &&
                            a.AppointmentDate.Year == currentYear &&
                            a.AppointmentDate.Month == currentMonth)
                .GroupBy(a => a.Service.Name)
                .Select(g => new { ServiceName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefaultAsync();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.TodayAppointments = todayAppointments;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.TotalPets = totalPets;
            ViewBag.TotalServices = totalServices;
            ViewBag.TopServiceName = topService?.ServiceName ?? "Chưa có";
            ViewBag.TopServiceCount = topService?.Count ?? 0;

            // Doanh thu 6 tháng gần nhất cho biểu đồ
            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .Select(d => new { Year = d.Year, Month = d.Month })
                .Reverse()
                .ToList();

            var revenueChartData = new List<ChartDataViewModel>();
            foreach (var item in last6Months)
            {
                var revenue = await _context.Appointments
                    .Include(a => a.Service)
                    .Where(a => a.Status == "Completed" &&
                                a.AppointmentDate.Year == item.Year &&
                                a.AppointmentDate.Month == item.Month)
                    .SumAsync(a => (decimal?)a.Service.Price) ?? 0;

                revenueChartData.Add(new ChartDataViewModel
                {
                    Label = $"{item.Month}/{item.Year}",
                    Value = revenue
                });
            }

            ViewBag.RevenueChartData = revenueChartData;

            return View();
        }

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Tháng 1",
                2 => "Tháng 2",
                3 => "Tháng 3",
                4 => "Tháng 4",
                5 => "Tháng 5",
                6 => "Tháng 6",
                7 => "Tháng 7",
                8 => "Tháng 8",
                9 => "Tháng 9",
                10 => "Tháng 10",
                11 => "Tháng 11",
                12 => "Tháng 12",
                _ => ""
            };
        }
    }
}