using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using e_ticaretApp.Models;

namespace e_ticaretApp.Data
{
    // IdentityDbContext kullanabilmek için yukarıdaki 'using' şarttır.
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity'nin kendi tablolarını (AspNetUsers vb.) oluşturması için bu satır İLK sırada olmalı.
            base.OnModelCreating(modelBuilder);

            // Seed Data: Uygulama ilk açıldığında gelecek veriler
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Mekanik Klavyeler" },
                new Category { Id = 2, Name = "Yazılımcı Mouse'ları" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Keychron" },
                new Brand { Id = 2, Name = "Logitech" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Keychron K2", Description = "RGB Mekanik", Price = 3200, Stock = 5, CategoryId = 1, BrandId = 1 },
                new Product { Id = 2, Name = "Logitech MX Master", Description = "Ergonomik", Price = 4500, Stock = 10, CategoryId = 2, BrandId = 2 }
            );
        }
    }
}