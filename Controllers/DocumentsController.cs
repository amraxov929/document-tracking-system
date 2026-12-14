using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evrak_takip_proje.Data;
using Evrak_takip_proje.Models;

namespace Evrak_takip_proje.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

  
        public async Task<IActionResult> Index(string sortOrder, string searchString, string fileType)
        {
            // 1. ÖNCE GİRİŞ KONTROLÜ
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // 2. VIEW DATA (Filtrelerin ekranda kalması için)
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFileType"] = fileType;
            ViewData["TitleSortParm"] = sortOrder == "title" ? "title_desc" : "title";
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date" : "";

            // 3. TEMEL SORGUNUN OLUŞTURULMASI
            // Arşivde OLMAYAN (!IsArchived) VE Sadece BU KULLANICIYA AİT (UserId == userId) olanlar
            var documents = from d in _context.Documents
                            where !d.IsArchived && d.UserId == userId
                            select d;

            // 4. ARAMA FİLTRESİ
            if (!String.IsNullOrEmpty(searchString))
            {
                documents = documents.Where(s =>
                    (s.Title != null && s.Title.Contains(searchString)) ||
                    (s.Tags != null && s.Tags.Contains(searchString)));
            }

            // 5. DOSYA TÜRÜ FİLTRESİ
            if (!string.IsNullOrEmpty(fileType))
            {
                switch (fileType)
                {
                    case "image":
                        documents = documents.Where(d => d.FilePath.EndsWith(".jpg") || d.FilePath.EndsWith(".jpeg") || d.FilePath.EndsWith(".png") || d.FilePath.EndsWith(".gif"));
                        break;
                    case "pdf":
                        documents = documents.Where(d => d.FilePath.EndsWith(".pdf"));
                        break;
                    case "office":
                        documents = documents.Where(d => d.FilePath.EndsWith(".docx") || d.FilePath.EndsWith(".doc") ||
                                                         d.FilePath.EndsWith(".xlsx") || d.FilePath.EndsWith(".xls") ||
                                                         d.FilePath.EndsWith(".pptx"));
                        break;
                    case "other":
                        documents = documents.Where(d => !d.FilePath.EndsWith(".pdf") &&
                                                         !d.FilePath.EndsWith(".jpg") && !d.FilePath.EndsWith(".jpeg") && !d.FilePath.EndsWith(".png") &&
                                                         !d.FilePath.EndsWith(".docx") && !d.FilePath.EndsWith(".xlsx") && !d.FilePath.EndsWith(".pptx"));
                        break;
                }
            }

            // 6. SIRALAMA MANTIĞI
            switch (sortOrder)
            {
                case "title_desc": documents = documents.OrderByDescending(s => s.Title); break;
                case "title": documents = documents.OrderBy(s => s.Title); break;
                case "date": documents = documents.OrderBy(s => s.CreatedDate); break;
                default: documents = documents.OrderByDescending(s => s.CreatedDate); break;
            }

            return View(await documents.ToListAsync());
        }

        // GET: Documents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var document = await _context.Documents.FirstOrDefaultAsync(m => m.Id == id);
            if (document == null) return NotFound();
            return View(document);
        }

        // GET: Documents/Create
        public IActionResult Create()
        {
            // Giriş kontrolü (URL'den direkt girmesinler diye)
            if (HttpContext.Session.GetInt32("UserId") == null) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: Documents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Tags")] Document document, IFormFile file)
        {
            // --- GÜNCELLENEN KISIM: KULLANICI ID ATAMA ---
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Evrak sahibini belirliyoruz
            document.UserId = userId.Value;
            document.CreatedDate = DateTime.Now; // Tarihi de garantiye alalım
            // ---------------------------------------------

            if (file != null)
            {
                string webRootPath = _hostEnvironment.WebRootPath;
                if (string.IsNullOrEmpty(webRootPath))
                {
                    webRootPath = Path.Combine(_hostEnvironment.ContentRootPath, "wwwroot");
                }

                string uploadsFolder = Path.Combine(webRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileExtension = Path.GetExtension(file.FileName);
                string safeTitle = !string.IsNullOrEmpty(document.Title) ? document.Title : "Adsiz_Evrak";
                string cleanTitle = string.Join("_", safeTitle.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                string uniqueFileName = cleanTitle + fileExtension;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                document.FilePath = uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(document);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(document);
        }

        // GET: Documents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var document = await _context.Documents.FindAsync(id);
            if (document == null) return NotFound();
            return View(document);
        }

        // POST: Documents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,FilePath,Tags,CreatedDate,IsArchived,UserId")] Document document)
        {
            if (id != document.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(document);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentExists(document.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(document);
        }

        // GET: Documents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var document = await _context.Documents.FirstOrDefaultAsync(m => m.Id == id);
            if (document == null) return NotFound();
            return View(document);
        }

        // POST: Documents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document != null)
            {
                if (!string.IsNullOrEmpty(document.FilePath))
                {
                    string webRootPath = _hostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    string fileFullPath = Path.Combine(webRootPath, "uploads", document.FilePath);
                    if (System.IO.File.Exists(fileFullPath)) System.IO.File.Delete(fileFullPath);
                }
                _context.Documents.Remove(document);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

     
        public async Task<IActionResult> ArchiveIndex()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var archivedDocs = await _context.Documents
                                         .Where(d => d.IsArchived && d.UserId == userId) // Sadece kendisininkiler
                                         .OrderByDescending(d => d.CreatedDate)
                                         .ToListAsync();
            return View(archivedDocs);
        }

     
        public async Task<IActionResult> ToggleArchive(int? id)
        {
            if (id == null) return NotFound();

            var document = await _context.Documents.FindAsync(id);
            if (document == null) return NotFound();

            document.IsArchived = !document.IsArchived;

            await _context.SaveChangesAsync();

            if (document.IsArchived)
                return RedirectToAction(nameof(Index));
            else
                return RedirectToAction(nameof(ArchiveIndex));
        }

        private bool DocumentExists(int id)
        {
            return _context.Documents.Any(e => e.Id == id);
        }
    }
}