using Microsoft.AspNetCore.Mvc;
using CampusLostFound.Data;
using CampusLostFound.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusLostFound.Controllers
{
    public class PortalController : Controller
    {
        private readonly AppDbContext _db;
        public PortalController(AppDbContext db) => _db = db;

        // View Items
        public IActionResult Items(string type, string search)
        {
            var itemsQuery = _db.Items.Where(i => i.Type == type);
            
            if (!string.IsNullOrEmpty(search))
            {
                itemsQuery = itemsQuery.Where(i => i.Name.Contains(search) || i.Location.Contains(search));
                ViewBag.Search = search;
            }

            var items = itemsQuery.ToList();
            ViewBag.Type = type;
            return View(items);
        }

        // Report Item
        public IActionResult Create(string type)
        {
            if (HttpContext.Session.GetInt32("UserId") == null) return RedirectToAction("Login", "Account");
            ViewBag.Type = type;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Item item)
        {
            item.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            _db.Items.Add(item);
            _db.SaveChanges();
            TempData["Msg"] = "Item reported successfully!";
            return RedirectToAction("Items", new { type = item.Type });
        }

        // Claims
        public IActionResult Claim(int itemId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null) return RedirectToAction("Login", "Account");
            var item = _db.Items.Find(itemId);
            return View(item);
        }

        [HttpPost]
        public IActionResult SubmitClaim(int itemId, string proof)
        {
            var claim = new Claim
            {
                ItemId = itemId,
                UserId = HttpContext.Session.GetInt32("UserId") ?? 0,
                Proof = proof
            };
            _db.Claims.Add(claim);
            _db.SaveChanges();
            TempData["Msg"] = "Claim submitted!";
            return RedirectToAction("Items", new { type = "Found" });
        }

        // Admin Dashboard
        public IActionResult Admin()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");
            var claims = _db.Claims.Include(c => c.Item).Include(c => c.User).ToList();
            return View(claims);
        }

        [HttpPost]
        public IActionResult ApproveClaim(int claimId)
        {
            var claim = _db.Claims.Include(c => c.Item).FirstOrDefault(c => c.Id == claimId);
            if (claim != null)
            {
                claim.Status = "Approved";
                claim.Item.Status = "Resolved";
                _db.SaveChanges();
            }
            return RedirectToAction("Admin");
        }
    }
}
