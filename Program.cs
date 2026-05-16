using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using e_ticaretApp.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. IDENTITY SERVÝS AYARI (Hatayý çözecek olan kritik kýsým)
// Bu satýr, sisteme varsayýlan giriþ/çýkýþ þemalarýný ve çerez ayarlarýný otomatik enjekte eder.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Giriþ yapýlmadýðýnda sistemin nereye yönlendireceðini çerezlere fýsýldýyoruz
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Giriþ sayfasý adresimiz
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ... app.UseHttpsRedirection() falan olan alt kýsým aynen kalýyor
// Sadece þu sýralamanýn doðru olduðundan emin ol:
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // Bu mutlaka UseAuthorization'dan ÜSTTE olmalý!
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();