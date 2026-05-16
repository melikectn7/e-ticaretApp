using System.ComponentModel.DataAnnotations;

namespace e_ticaretApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
     
        [StringLength(100)]
        public string Name { get; set; }

        
        [Required(ErrorMessage = "Fiyat bilgisi girilmelidir.")]
       
        public decimal Price { get; set; }  // e - ticaret oldugu için decimal kullandım

        public int Stock { get; set; }

        // --- İLİŞKİLER ---

        // 1. Kategori İlişkisi
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; } // Foreign Key
        public Category? Category { get; set; } // Navigation Property, veritabanındaki tablolar arasındaki bağlantı yoludur.

        // 2. Marka İlişkisi
        [Display(Name = "Marka")]
        public int BrandId { get; set; } // Foreign Key
        public Brand? Brand { get; set; } // Navigation Property
    }
}