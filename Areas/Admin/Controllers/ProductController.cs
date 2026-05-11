using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaTask.Areas.Admin.ViewModels.Product;
using ProniaTask.DAL;
using ProniaTask.Models;
using ProniaTask.Utilities;
using ProniaTask.Utilities.Image;

namespace ProniaTask.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _db;

        public ProductController(IWebHostEnvironment env, AppDbContext db)
        {
            _env = env;
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products
                .Include(p => p.Tags)
                .Include(p => p.Categories)
                .Include(p => p.Reviews)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateProductVM productVM)
        {

            if (!ModelState.IsValid) return View();
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();
            Product product = new Product()
            {
                Name = productVM.Name,
                Description = productVM.Description,
                Price = productVM.Price,
                SKU = productVM.SKU,
            
            };

            if (productVM.CategoryIds is not null)
            {
                product.Categories = await _db.Categories.Where(c => productVM.CategoryIds.Contains(c.Id)).ToListAsync();
            }

            if (productVM.TagIds is not null)
            {
                product.Tags = await _db.Tags.Where(t => productVM.TagIds.Contains(t.Id)).ToListAsync();

            }
            if (productVM.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View(productVM);
            }
            if (!product.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(productVM);

            }
            product.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

           
        }

        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();

            Product product = await _db.Products
             .Include(p => p.Categories)
             .Include(p => p.Tags)
             .FirstOrDefaultAsync(p => p.Id == id);

            UpdateProductVM productVM = new UpdateProductVM()
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategoryIds = product.Categories.Select(c => c.Id).ToList(),
                TagIds = product.Tags.Select(t => t.Id).ToList()
            };

            return View(productVM);

        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM productVM)
        {
            if (!ModelState.IsValid) return View();
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();

            Product oldProduct = await _db.Products
             .Include(p => p.Categories)
             .Include(p => p.Tags)
             .FirstOrDefaultAsync(p => p.Id == productVM.Id);

            oldProduct.Name = productVM.Name;
            oldProduct.Description = productVM.Description;
            oldProduct.Price = productVM.Price;


            oldProduct.Categories.Clear();
            if (productVM.CategoryIds is not null)
            {
                oldProduct.Categories = await _db.Categories.Where(c => productVM.CategoryIds.Contains(c.Id)).ToListAsync();
            }

            oldProduct.Tags.Clear();
            if (productVM.TagIds is not null)
            {
                oldProduct.Tags = await _db.Tags.Where(t => productVM.TagIds.Contains(t.Id)).ToListAsync();
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Restore(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
    }
