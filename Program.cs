using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure timezone to Phnom Penh (SE Asia Standard Time / UTC+7)
// Note: Cambodia uses Asia/Bangkok timezone (UTC+7, no DST)
TimeZoneInfo phnomPenhTimeZone;
try
{
    // Try IANA timezone ID (for Linux/Mac)
    phnomPenhTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok"); // Same timezone as Phnom Penh
}
catch (TimeZoneNotFoundException)
{
    // Fallback to Windows timezone ID
    phnomPenhTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
}

// Log timezone configuration
Console.WriteLine($"Application timezone configured: {phnomPenhTimeZone.DisplayName}");
Console.WriteLine($"Current Phnom Penh time: {TimeZoneHelper.GetPhnomPenhTime():yyyy-MM-dd HH:mm:ss}");

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Cookie.Name = "SIS.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
