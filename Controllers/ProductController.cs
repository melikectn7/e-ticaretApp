using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using e_ticaretApp.Data;
using Microsoft.AspNetCore.Authorization;

namespace e_ticaretApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // Ürünleri Listeleme (Read)
        public IActionResult Index()
        {
            
            // .Include kullanarak ilişkili tabloları da sorguya dahil ediyoruz
            var urunler = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToList();

            return View(urunler);
        }
        // GET: Product/Create
        [Authorize]
        public IActionResult Create()
        {
            // Formdaki açılır listeler (Dropdown) için kategori ve markaları veritabanından çekip dinamik listeler oluşturuyoruz
            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name");
            ViewBag.BrandId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name");

            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Create(e_ticaretApp.Models.Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Eğer formda bir hata varsa listelerin boş kalıp çökmemesi için tekrar dolduruyoruz
            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewBag.BrandId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Brands, "Id", "Name", product.BrandId);

            return View(product);
        }
    }
}