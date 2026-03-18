using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// ✅ SỬA: Thêm ViewLocationFormats để tìm View trong Views/Admin/
builder.Services.AddControllersWithViews()
    .AddRazorOptions(options =>
    {
        // Thêm đường dẫn tìm View cho Admin (ưu tiên cao nhất)
        options.ViewLocationFormats.Insert(0, "/Views/Admin/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(1, "/Views/Admin/Shared/{0}.cshtml");

        // Giữ lại các đường dẫn mặc định
        options.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
    });

// Thêm DbContext với SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 1. Đăng ký Controller cho API
builder.Services.AddControllers();

// 2. Đăng ký Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ SỬA: Dùng CookieAuthenticationDefaults.AuthenticationScheme thay vì "MyCookie"
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "PetCare.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

// Thêm Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Tạo scope để sử dụng DI
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Tự động migrate database
        context.Database.Migrate();

        // Kiểm tra xem đã có admin chưa
        var adminExists = context.Users.Any(u => u.UserName == "admin");

        if (!adminExists)
        {
            var hasher = new PasswordHasher<User>();

            var adminUser = new User
            {
                UserName = "admin",
                Role = "Admin"
            };

            adminUser.PasswordHash = hasher.HashPassword(adminUser, "admin123");

            context.Users.Add(adminUser);
            context.SaveChanges();

            Console.WriteLine("Đã tạo tài khoản admin mẫu: admin / admin123");
        }
        else
        {
            Console.WriteLine("Tài khoản admin đã tồn tại");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Lỗi khi khởi tạo database: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ✅ Đảm bảo thứ tự đúng: Authentication → Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();