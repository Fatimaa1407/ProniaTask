using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaTask.Areas.Admin.ViewModels.Category;
using ProniaTask.DAL;
using ProniaTask.Models;

namespace ProniaTask.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _db;
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _db.Categories
                .Include(c => c.Products)
                .ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _db.Products.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM categoryVM)
        {
            if (!ModelState.IsValid)
            {
                return View(categoryVM);
            }
            ViewBag.Products = await _db.Products.ToListAsync();

            Category category = new Category()
            {
                Name = categoryVM.Name,
            };

            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            Category category = await _db.Categories.FindAsync(id);
            UpdateCategoryVM categoryVM = new UpdateCategoryVM()
            {
                Id = category.Id,
                Name = category.Name,
            };
            return View(categoryVM);
        }

        [HttpPost]

        public async Task<IActionResult> Update(UpdateCategoryVM categoryVM)
        {
            if (!ModelState.IsValid) return View();
            ViewBag.Products = await _db.Products.ToListAsync();
            Category oldcategory = await _db.Categories.FindAsync(categoryVM.Id);
            oldcategory.Name = categoryVM.Name;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            Category category = await _db.Categories.FindAsync(id);
            category.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Restore(int id)
        {
            Category category = await _db.Categories.FindAsync(id);
            category.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}

