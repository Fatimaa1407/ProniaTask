using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaTask.DAL;
using ProniaTask.Models;

namespace ProniaTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            Product product = await _db.Products
                .Include(p => p.Categories)
                .Include(p => p.Reviews)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);
            return View(product);
        }
    }
}
    