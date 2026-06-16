using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.EntityFrameworkCore;
using Project.Data;

namespace Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            /* ─────────────── 1. Add services ─────────────── */
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<Project.Services.IEmailService, Project.Services.EmailService>();
            builder.Services.AddRazorPages(options =>
            {
                // Re-enable admin authorization  
                options.Conventions.AuthorizeFolder("/Admin/index", "");
            });

            // Configure form options for better compatibility
            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = long.MaxValue;
                options.MultipartHeadersLengthLimit = int.MaxValue;
            });

            // Configure request size limits
            builder.Services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = 100 * 1024 * 1024; // 100MB
            });

            // Configure Kestrel limits
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 100 * 1024 * 1024; // 100MB
            });

            // ➜ Session Configuration
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // ➜ Entity Framework – SQL Server
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            /* ─────────────── 2. Cookie Authentication ─────── */
            const string AUTH_SCHEME = "CookieAuth";   // đặt tên tường minh

            builder.Services.AddAuthentication(AUTH_SCHEME)
                .AddCookie(AUTH_SCHEME, options =>
                {
                    // Trang bắt buộc đăng nhập
                    options.LoginPath = "/Account/Login";
                    // Trang khi bị từ chối truy cập (nếu dùng Role / Policy)
                    options.AccessDeniedPath = "/Account/Login";
                    // Cookie mặc định sống 30 ngày (tuỳ chỉnh)
                    options.ExpireTimeSpan = TimeSpan.FromDays(30);
                    options.SlidingExpiration = true;
                });

            // Thêm authorization policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("admin"));
            });

            /* ─────────────── 3. Build app ─────────────── */
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // ➜ Session Middleware
            app.UseSession();

            app.UseRouting();

            /*  💡  Quan trọng: phải nằm đúng thứ tự
                UseAuthentication  →  UseAuthorization              */
            app.UseAuthentication();
            app.UseAuthorization();

            /* ─────────────── 4. Map route ─────────────── */
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=TrangHome}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}
