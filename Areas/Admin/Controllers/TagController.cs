using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaTask.Areas.Admin.ViewModels.Tag;
using ProniaTask.DAL;
using ProniaTask.Models;

namespace ProniaTask.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagController : Controller
    {
        private readonly AppDbContext _db;
        public TagController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Tag> tags = await _db.Tags
                .Include(t => t.Products)
                .ToListAsync();
            return View(tags);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _db.Products.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTagVM tagVM)
        {
            if (!ModelState.IsValid)
            {
                return View(tagVM);
            }
            ViewBag.Products = await _db.Products.ToListAsync();

            Tag tag = new Tag()
            {
                Name = tagVM.Name,
            };

            await _db.Tags.AddAsync(tag);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
    Tag tag = await _db.Tags.FindAsync(id);
            UpdateTagVM tagVM = new UpdateTagVM()
            {
                Id = tag.Id,
                Name = tag.Name,
            };
            return View(tagVM);
        }

        [HttpPost]

        public async Task<IActionResult> Update(UpdateTagVM tagVM)
        {
            if (!ModelState.IsValid) return View();
            ViewBag.Products = await _db.Products.ToListAsync();
            Tag oldTag = await _db.Tags.FindAsync(tagVM.Id);
            oldTag.Name = tagVM.Name;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
           Tag tag = await _db.Tags.FindAsync(id);
            tag.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Restore(int id)
        {
            Tag tag = await _db.Tags.FindAsync(id);
            tag.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
