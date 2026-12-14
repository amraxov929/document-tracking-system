using System.ComponentModel.DataAnnotations;

namespace Evrak_takip_proje.Models
{
    public class Document
    {
        public int Id { get; set; }


        public int UserId { get; set; }

        public User? User { get; set; }

        [Display(Name = "Arşivlendi mi?")]
        public bool IsArchived { get; set; } = false; // Varsayılan: Hayır 

        [Display(Name = "Evrak Başlığı")]
        [Required(ErrorMessage = "Lütfen evrak başlığını giriniz!")] // ZORUNLU 
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; } // boş olabilir

        [Display(Name = "Dosya Yolu")]
        public string? FilePath { get; set; }

        [Display(Name = "Etiketler")]
        [Required(ErrorMessage = "Lütfen en az bir etiket giriniz!")] // ZORUNLU 
        public string Tags { get; set; }

        [Display(Name = "Yüklenme Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}