using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Services;
using QuestPDF.Infrastructure;

// Configure QuestPDF License (Community - Free for open source projects)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add HttpClient for Gemini API
builder.Services.AddHttpClient();
builder.Services.AddScoped<IGeminiService>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();
    var configuration = sp.GetRequiredService<IConfiguration>();
    var logger = sp.GetRequiredService<ILogger<GeminiService>>();
    return new GeminiService(configuration, httpClient, logger);
});

// Add Chatbot Context Service
builder.Services.AddScoped<IChatbotContextService, ChatbotContextService>();

// Add session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    if (builder.Environment.IsDevelopment())
    {
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    }
    else
    {
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed roles and payment methods
using (var scope = app.Services.CreateScope())
{
    try
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var roles = new[] { "Bệnh Nhân", "Bác Sĩ", "Nhân Viên Y Tế", "Quản Trị Viên" };

        foreach (var role in roles)
        {
            if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
            {
                roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
            }
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi seed roles. Kiểm tra kết nối SQL Server.");
        // Không throw để app vẫn có thể chạy, nhưng sẽ log lỗi
    }

    // Seed payment methods
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Kiểm tra và thêm MoMo - sử dụng AsNoTracking để tránh tracking conflict
    // Không bao giờ set MaPTTT thủ công, luôn để database tự tăng (IDENTITY)
    var existingMoMo = dbContext.PhuongThucThanhToans
        .AsNoTracking()
        .FirstOrDefault(p => p.TenPTTT == "MoMo");
    
    if (existingMoMo == null)
    {
        dbContext.PhuongThucThanhToans.Add(new PhuongThucThanhToan
        {
            TenPTTT = "MoMo",
            CODDescription = null
        });
    }

    // Kiểm tra và thêm COD - sử dụng AsNoTracking
    var existingCOD = dbContext.PhuongThucThanhToans
        .AsNoTracking()
        .FirstOrDefault(p => p.TenPTTT == "COD");
    
    if (existingCOD == null)
    {
        dbContext.PhuongThucThanhToans.Add(new PhuongThucThanhToan
        {
            TenPTTT = "COD",
            CODDescription = "Thanh toán khi nhận dịch vụ tại bệnh viện"
        });
    }

    // Kiểm tra và thêm trạng thái thanh toán - sử dụng AsNoTracking
    var existingDaThanhToan = dbContext.TrangThaiTTs
        .AsNoTracking()
        .FirstOrDefault(t => t.TenTrangThaiTT == "Đã thanh toán");
    
    if (existingDaThanhToan == null)
    {
        dbContext.TrangThaiTTs.Add(new TrangThaiTT
        {
            TenTrangThaiTT = "Đã thanh toán"
        });
    }

    var existingChoThanhToan = dbContext.TrangThaiTTs
        .AsNoTracking()
        .FirstOrDefault(t => t.TenTrangThaiTT == "Chờ thanh toán");
    
    if (existingChoThanhToan == null)
    {
        dbContext.TrangThaiTTs.Add(new TrangThaiTT
        {
            TenTrangThaiTT = "Chờ thanh toán"
        });
    }

    var existingDaHuy = dbContext.TrangThaiTTs
        .AsNoTracking()
        .FirstOrDefault(t => t.TenTrangThaiTT == "Đã hủy");
    
    if (existingDaHuy == null)
    {
        dbContext.TrangThaiTTs.Add(new TrangThaiTT
        {
            TenTrangThaiTT = "Đã hủy"
        });
    }

    dbContext.SaveChanges();
}

app.Run();
