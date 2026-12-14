using Evrak_takip_proje.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Evrak_takip_proje.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Veritabanındaki "Documents" tablosu
        public DbSet<Document> Documents { get; set; }

        // --- YENİ EKLENEN: Kullanıcılar Tablosu ---
        // Bu satır sayesinde veritabanında "Users" tablosu oluşacak
        public DbSet<User> Users { get; set; }
    }
}