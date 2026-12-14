using Evrak_takip_proje.Data; 
using Evrak_takip_proje.Models;
using Microsoft.AspNetCore.Mvc;

namespace Evrak_takip_proje.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Veritabanı bağlantısını al
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // (Admin + User + ID Takibi) 
        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre)
        {
            // Eğer giren kişi "admin" ve "admin123" yazdıysa direkt Yönetim Paneline alıyoruz
            if (kullaniciAdi == "admin" && sifre == "admin123")
            {
                // Admin ise Session'a özel bilgiler yazıyoruz
                HttpContext.Session.SetString("AdSoyad", "Sistem Yöneticisi");
                HttpContext.Session.SetString("Rol", "Admin"); // ROLÜNÜ Admin YAPTIK

                // Admin Paneline Fırlat
                return RedirectToAction("Index", "Admin");
            }

            //  EĞER ADMİN DEĞİLSE VERİTABANINA BAK 
            var user = _context.Users.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi && u.Sifre == sifre);

            if (user != null)
            {
                // Normal kullanıcı bilgilerini Session'a al
                HttpContext.Session.SetString("AdSoyad", user.Ad + " " + user.Soyad);
                HttpContext.Session.SetString("Rol", "User"); // ROLÜNÜ User YAPTIK

 
                // Kullanıcının ID'sini de hafızaya atıyoruz.
                // Böylece "Sadece kendi evrağını gör" filtresini yapabileceğiz.
                HttpContext.Session.SetInt32("UserId", user.Id);
         
                // Normal Evrak Listesine Gönder
                return RedirectToAction("Index", "Documents");
            }

            // 3. İKİSİ DE DEĞİLSE HATA VER
            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            // Kurallara uyuldu mu? (Boşluklar, min 5 karakter vs.)
            if (ModelState.IsValid)
            {
                // Veritabanına Ekle
                _context.Users.Add(model);
                _context.SaveChanges();

                // Başarılı olursa Giriş sayfasına yolla
                return RedirectToAction("Login");
            }

            // Hata varsa sayfayı tekrar göster (Hata mesajlarıyla birlikte)
            return View(model);
        }

       
        public IActionResult Logout()
        {
            // Hafızayı temizle 
            HttpContext.Session.Clear();

            // Giriş sayfasına geri gönder
            return RedirectToAction("Login");
        }
    }
}