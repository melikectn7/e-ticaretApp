using Microsoft.AspNetCore.Mvc;
using e_ticaretApp.Data;
using e_ticaretApp.Models;

namespace e_ticaretApp.Controllers
{
    // Controller sınıfından miras alarak bunun bir denetleyici olduğunu belirtiyoruz
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor (Yapıcı Metot): Veritabanı bağlantımızı içeri alıyoruz
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            var liste = _context.Categories.ToList();
            return View(liste);
        }
        // 1. DÜZENLEME (EDIT) - GET: Formu doldurmak için veriyi getirir
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // 2. DÜZENLEME (EDIT) - POST: Formdan gelen yeni veriyi kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(category);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // 3. SİLME (DELETE) - GET: Silinecek veriyi bulur ve onay sayfasına gönderir
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            return View(category);
        }

        // 4. SİLME (DELETE) - POST: Onay geldikten sonra veriyi tamamen siler
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}