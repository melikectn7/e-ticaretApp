using System.ComponentModel.DataAnnotations;

namespace e_ticaretApp.Models
{
    public class Category
    {
        [Key]                     // Veritabanı Yapılandırması
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı alanı boş bırakılamaz.")]    // Hata Mesajı Fırlatma
        [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; }

        // İlişki Tanımı
        public List<Product>? Products { get; set; }
    }
}