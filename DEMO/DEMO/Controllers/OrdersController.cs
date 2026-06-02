using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjBookStore.Models;

namespace ProjBookStore.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Гость";
            if (role != "Менеджер" && role != "Администратор")
                return RedirectToAction("Index", "Products");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = role;

            var orders = await _db.Orders
                .Include(o => o.PickupPoint)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.Statuses = new List<string> { "Новый", "Завершен" };
            ViewBag.PickupPoints = await _db.PickupPoints.ToListAsync();
            return View("Edit", new Order());
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.Statuses = new List<string> { "Новый", "Завершен" };
            ViewBag.PickupPoints = await _db.PickupPoints.ToListAsync();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Save(int Id, string? ArticleOrder, DateTime? OrderDate,
            DateTime? DeliveryDate, int? PickupPointId, string? ClientFullName,
            int? ReceiveCode, string? Status)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            if (Id == 0)
            {
                var order = new Order
                {
                    ArticleOrder = ArticleOrder,
                    OrderDate = OrderDate,
                    DeliveryDate = DeliveryDate,
                    PickupPointId = PickupPointId,
                    ClientFullName = ClientFullName,
                    ReceiveCode = ReceiveCode,
                    Status = Status
                };
                _db.Orders.Add(order);
            }
            else
            {
                var existing = await _db.Orders.FindAsync(Id);
                if (existing == null) return NotFound();

                existing.ArticleOrder = ArticleOrder;
                existing.OrderDate = OrderDate;
                existing.DeliveryDate = DeliveryDate;
                existing.PickupPointId = PickupPointId;
                existing.ClientFullName = ClientFullName;
                existing.ReceiveCode = ReceiveCode;
                existing.Status = Status;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = Id == 0 ? "Заказ добавлен." : "Заказ обновлён.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Администратор")
                return RedirectToAction("Index");

            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ удалён.";
            return RedirectToAction("Index");
        }
    }
}
