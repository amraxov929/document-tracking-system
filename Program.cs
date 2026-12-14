using Evrak_takip_proje.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. ADIM: Veritabanı Bağlantısını Ekliyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- YENİ EKLENEN: Session Servisini Açıyoruz ---
builder.Services.AddSession();
// -----------------------------------------------

// 2. ADIM: MVC Servislerini Ekliyoruz
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. ADIM: Hata Yönetimi ve Güvenlik Ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- YENİ EKLENEN: Session Middleware'ini Aktif Ediyoruz ---
// DİKKAT: Bu satır UseAuthorization'dan ÖNCE olmak zorunda!
app.UseSession();
// --------------------------------------------------------

app.UseAuthorization();

// 4. ADIM: Rota Tanımlaması (Açılışta Login Sayfasına Gider)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();