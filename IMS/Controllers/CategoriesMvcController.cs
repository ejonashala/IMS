using IMS.Data;
using IMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.Controllers
{
    public class CategoriesMvcController : Controller
    {
        private readonly AppDbContext _db;

        public CategoriesMvcController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index(string search)
        {
            var categories = _db.Categories
                .Include(c => c.Products)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                categories = categories.Where(c =>
                    c.Name.Contains(search));
            }

            ViewBag.Search = search;

            return View(categories.ToList());
        }


        // CREATE GET
        public IActionResult Create()
        {
            return PartialView();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Category model)
        {
            if (!ModelState.IsValid)
                return PartialView(model);

            _db.Categories.Add(model);
            _db.SaveChanges();

            return Json(new { success = true });
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var category = _db.Categories.Find(id);
            if (category == null) return NotFound();

            return PartialView(category);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Category model)
        {
            if (!ModelState.IsValid)
                return PartialView(model);

            _db.Categories.Update(model);
            _db.SaveChanges();

            return Json(new { success = true });
        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            var category = _db.Categories.Find(id);
            if (category == null) return NotFound();

            return PartialView(category);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _db.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            //  MOS LEJO FSHIRJE NËSE KA PRODUKTE
            if (category.Products.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Kategoria ka produkte prandaj nuk mund të fshihet."
                });
            }

            _db.Categories.Remove(category);
            _db.SaveChanges();

            return Json(new { success = true });
        }
    }
}
