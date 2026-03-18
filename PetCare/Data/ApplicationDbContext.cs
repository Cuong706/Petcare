// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using PetCare.Models;

namespace PetCare.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; } // Giữ lại nếu cần
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data cho Customer
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    FullName = "Nguyễn Văn An",
                    Email = "an.nguyen@gmail.com",
                    Phone = "0911111111",
                    Address = "Hà Nội",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 1)
                },
                new Customer
                {
                    CustomerId = 2,
                    FullName = "Trần Thị Bình",
                    Email = "binh.tran@gmail.com",
                    Phone = "0922222222",
                    Address = "TP.HCM",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 1)
                },
                new Customer
                {
                    CustomerId = 3,
                    FullName = "Lê Văn Cường",
                    Email = "cuong.le@gmail.com",
                    Phone = "0933333333",
                    Address = "Đà Nẵng",
                    IsActive = true,
                    RegistrationDate = new DateTime(2024, 1, 1)
                }
            );

            // Seed data cho Service
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "Khám bệnh tổng quát",
                    Price = 150000,
                    Duration = 30,
                    Description = "Kiểm tra sức khỏe tổng quát cho thú cưng"
                },
                new Service
                {
                    Id = 2,
                    Name = "Tiêm phòng vắc-xin",
                    Price = 200000,
                    Duration = 15,
                    Description = "Tiêm các loại vắc-xin cần thiết"
                },
                new Service
                {
                    Id = 3,
                    Name = "Spa - Tắm gội",
                    Price = 100000,
                    Duration = 45,
                    Description = "Tắm, gội, sấy khô và cắt tỉa lông"
                },
                new Service
                {
                    Id = 4,
                    Name = "Cắt tỉa lông",
                    Price = 120000,
                    Duration = 60,
                    Description = "Cắt tỉa lông theo yêu cầu"
                }
            );

            // Cấu hình quan hệ
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany()
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany()
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}