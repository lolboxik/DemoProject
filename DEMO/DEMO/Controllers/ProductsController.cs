using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjBookStore.Models;

namespace ProjBookStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search, string? discountFilter, string? sort)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Гость";
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Гость";
            ViewBag.UserRole = role;

            var query = _db.Products.AsQueryable();

            if (role == "Менеджер" || role == "Администратор")
            {
                if (!string.IsNullOrEmpty(search))
                {
                    var s = search.ToLower();
                    query = query.Where(p =>
                        p.Name.ToLower().Contains(s) ||
                        (p.Description != null && p.Description.ToLower().Contains(s)) ||
                        p.Article.ToLower().Contains(s) ||
                        p.Manufacturer.ToLower().Contains(s) ||
                        p.Supplier.ToLower().Contains(s) ||
                        p.Category.ToLower().Contains(s));
                }

                if (!string.IsNullOrEmpty(discountFilter) && discountFilter != "all")
                {
                    if (discountFilter == "0-12")
                        query = query.Where(p => p.Discount >= 0 && p.Discount < 13);
                    else if (discountFilter == "13-16")
                        query = query.Where(p => p.Discount >= 13 && p.Discount < 17);
                    else if (discountFilter == "17+")
                        query = query.Where(p => p.Discount >= 17);
                }

                if (sort == "price_asc")
                    query = query.OrderBy(p => p.Price);
                else if (sort == "price_desc")
                    query = query.OrderByDescending(p => p.Price);
                else if (sort == "qty_asc")
                    query = query.OrderBy(p => p.QuantityInStock);
                else if (sort == "qty_desc")
                    query = query.OrderByDescending(p => p.QuantityInStock);
            }

            ViewBag.Search = search;
            ViewBag.DiscountFilter = discountFilter;
            ViewBag.Sort = sort;

            return View(await query.ToListAsync());
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            FillViewBag();
            return View("Edit", new Product());
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            FillViewBag();
            return View(product);
        }

        // POST: Products/Save
        [HttpPost]
        public async Task<IActionResult> Save(int Id, string Article, string Name, string Unit,
            decimal Price, string Supplier, string Manufacturer, string Category,
            int Discount, int QuantityInStock, string? Description, string? Photo,
            IFormFile? imageFile)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            if (Price < 0 || QuantityInStock < 0 || Discount < 0 || Discount > 100)
            {
                TempData["Error"] = "Проверьте значения: цена >= 0, количество >= 0, скидка 0-100.";
                return RedirectToAction("Index");
            }

            // Обработка изображения
            string? photoName = Photo;
            if (imageFile != null && imageFile.Length > 0)
            {
                // Удалить старое фото
                if (Id > 0 && !string.IsNullOrEmpty(Photo) && Photo != "picture.png")
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "images", Photo);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                photoName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "images", photoName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);
            }

            if (Id == 0)
            {
                // Добавление
                var product = new Product
                {
                    Article = Article ?? "",
                    Name = Name ?? "",
                    Unit = Unit ?? "шт.",
                    Price = Price,
                    Supplier = Supplier ?? "",
                    Manufacturer = Manufacturer ?? "",
                    Category = Category ?? "",
                    Discount = Discount,
                    QuantityInStock = QuantityInStock,
                    Description = Description,
                    Photo = photoName
                };
                _db.Products.Add(product);
            }
            else
            {
                // Редактирование
                var existing = await _db.Products.FindAsync(Id);
                if (existing == null) return NotFound();

                existing.Article = Article ?? "";
                existing.Name = Name ?? "";
                existing.Unit = Unit ?? "шт.";
                existing.Price = Price;
                existing.Supplier = Supplier ?? "";
                existing.Manufacturer = Manufacturer ?? "";
                existing.Category = Category ?? "";
                existing.Discount = Discount;
                existing.QuantityInStock = QuantityInStock;
                existing.Description = Description;
                if (imageFile != null && imageFile.Length > 0)
                    existing.Photo = photoName;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = Id == 0 ? "Товар добавлен." : "Товар обновлён.";
            return RedirectToAction("Index");
        }

        // POST: Products/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Нельзя удалить товар из заказа
            var inOrder = await _db.Orders.AnyAsync(o =>
                o.ArticleOrder != null && o.ArticleOrder.Contains(product.Article));

            if (inOrder)
            {
                TempData["Error"] = "Невозможно удалить товар — он присутствует в заказе.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrEmpty(product.Photo) && product.Photo != "picture.png")
            {
                var path = Path.Combine(_env.WebRootPath, "images", product.Photo);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Товар удалён.";
            return RedirectToAction("Index");
        }

        private void FillViewBag()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.Categories = _db.Products.Select(p => p.Category).Distinct().ToList();
            ViewBag.Suppliers = _db.Products.Select(p => p.Supplier).Distinct().ToList();
        }
    }
}
