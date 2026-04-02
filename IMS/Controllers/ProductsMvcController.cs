using IMS.Data;
using IMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IMS.Controllers
{
    public class ProductsMvcController : Controller
    {
        private readonly AppDbContext _db;

        public ProductsMvcController(AppDbContext db)
        {
            _db = db;
        }

        // HELPER – Categories SelectList
        private List<SelectListItem> GetCategoriesSelectList()
        {
            return _db.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }

        // LIST
        public async Task<IActionResult> Index(string search)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.Category!.Name.Contains(search)
                );
            }

            var products = await query.ToListAsync();
            ViewBag.Search = search;

            return View(products);
        }


        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Categories = GetCategoriesSelectList();
            return PartialView();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model, IFormFile ImageFile)

        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("ImageFile");


            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetCategoriesSelectList();
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(ImageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("", "Lejohen vetëm imazhe (jpg, png, webp).");
                    ViewBag.Categories = GetCategoriesSelectList();
                    return View(model);
                }


                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads"
                );

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + ext;
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                model.ImageUrl = "/uploads/" + fileName;
            }

            _db.Products.Add(model);
            await _db.SaveChangesAsync();

            return Json(new { success = true });

        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = GetCategoriesSelectList();
            return PartialView("Edit", product);
            //    return View(product);
        }




        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Product model, IFormFile ImageFile, bool RemoveImage)
        {
            ModelState.Remove("ImageFile");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("Category");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetCategoriesSelectList();
                return View(model);
            }

            var product = _db.Products.Find(model.Id);
            if (product == null)
                return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;
            product.Stock = model.Stock;
            product.CategoryId = model.CategoryId;
            product.Description = model.Description;

            // Heqja e fotos
            if (RemoveImage)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var fullPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        product.ImageUrl.TrimStart('/')
                    );

                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                product.ImageUrl = null;
            }

            // Foto e re
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(ImageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("", "Lejohen vetëm imazhe (jpg, png, webp).");
                    ViewBag.Categories = GetCategoriesSelectList();
                    return View(model);
                }

                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid() + ext;
                var path = Path.Combine(uploads, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                ImageFile.CopyTo(stream);

                product.ImageUrl = "/uploads/" + fileName;
            }

            _db.Entry(product).State = EntityState.Modified;
            _db.SaveChanges();

           // return RedirectToAction(nameof(Index));

            return Json(new { success = true });
        }


        // DELETE GET (CONFIRM)
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return PartialView(product);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }

            return Json(new { success = true });
        }
    }
}
