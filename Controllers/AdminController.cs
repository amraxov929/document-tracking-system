using Evrak_takip_proje.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Evrak_takip_proje.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Admin paneline giren kişinin gerçekten Admin olup olmadığını kontrol edelim
            // (Basit güvenlik önlemi: Session'da rolü admin mi?)
            if (HttpContext.Session.GetString("Rol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            // İstatistikleri hesaplayıp sayfaya gönderelim
            ViewBag.ToplamEvrak = _context.Documents.Count();
            ViewBag.ToplamKullanici = _context.Users.Count();

            // Veritabanındaki son 5 kullanıcıyı listelemek için alalım
            var sonKullanicilar = _context.Users.OrderByDescending(u => u.Id).Take(5).ToList();

            return View(sonKullanicilar);
        }

        // --- KULLANICI SİLME İŞLEMİ ---
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                // Önce kullanıcının evraklarını bulup silelim (Yoksa hata verir)
                var userDocs = _context.Documents.Where(d => d.UserId == id).ToList();
                _context.Documents.RemoveRange(userDocs);

                // Sonra kullanıcının kendisini silelim
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // --- TÜM EVRAKLARI GÖRME SAYFASI ---
        public IActionResult TumEvraklar()
        {
            // Admin değilse giremesin
            if (HttpContext.Session.GetString("Rol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            // Bütün evrakları, sahiplerinin isimleriyle birlikte getir
            var tumEvraklar = _context.Documents.Include(d => d.User).ToList();
            return View(tumEvraklar);
        }
    }
}