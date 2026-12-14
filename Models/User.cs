using System.ComponentModel.DataAnnotations;

namespace Evrak_takip_proje.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Lütfen isminizi giriniz.")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Lütfen soyisminizi giriniz.")]
        public string Soyad { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Parola boş bırakılamaz.")]
        [MinLength(5, ErrorMessage = "Parola en az 5 karakter olmalıdır!")]
        public string Sifre { get; set; }
    }
}