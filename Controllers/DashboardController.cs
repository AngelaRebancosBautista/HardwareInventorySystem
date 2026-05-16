using HardwareInventorySystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HardwareInventorySystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProducts = _context.Products.Count();
            ViewBag.LowStock = _context.Products.Count(p => p.Quantity < 10);
            ViewBag.TotalSuppliers = _context.Suppliers.Count();
            ViewBag.TotalSales = 25340;

            return View();
        }
    }
}