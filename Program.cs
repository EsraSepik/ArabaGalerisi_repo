using ArabaGalerisi.Data;
using ArabaGalerisi.Repositories; // <-- Bu namespace ekli mi?
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Veritabanı Tanıtımı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Repository Tanıtımı (SENDE EKSİK OLAN KISIM BURASI OLABİLİR)
// Bu satır sisteme diyor ki: "Biri senden IArabaRepository isterse, ona ArabaRepository ver."
builder.Services.AddScoped<IArabaRepository, ArabaRepository>();

var app = builder.Build(); // <--- KODLAR BU SATIRDAN ÖNCE OLMALI!

// ... Buradan sonrası standart ...
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
/*Sisteme şunu dememiz lazım: "Controller senden 
IArabaRepository isterse, ona ArabaRepository sınıfını ver.
Yani burda Dependency Injection yapmış oluyoruz"
*/