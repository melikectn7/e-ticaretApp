using System.ComponentModel.DataAnnotations;

namespace e_ticaretApp.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Marka Adı")]
        public string Name { get; set; }

        // Navigation Property: Bir markanın birden fazla ürünü olabilir.
        public List<Product>? Products { get; set; }
    }
}