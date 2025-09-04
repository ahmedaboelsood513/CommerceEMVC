using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommerceEMVC.Data;
using CommerceEMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore; // PDF

[Authorize(Roles = "Admin")]
public class AdminController : BaseController
{
    public AdminController(ApplicationDbContext context) : base(context) { }

    public IActionResult Dashboard()
    {
        LoadCommonData(); // مهم جداً لتحميل CartCount + Notifications

        var viewModel = new AdminDashboardViewModel
        {
            TotalProducts = _context.Products.Count(),
            TotalOrders = _context.CartItemsDB.Count(),
            TotalRevenue = _context.CartItemsDB.Sum(c => c.Price * c.Quantity),
            RecentProducts = _context.Products.OrderByDescending(p => p.Id).Take(5).ToList(),
            RecentCartItems = _context.CartItemsDB.OrderByDescending(c => c.Id).Take(5).ToList(),
            Notifications = _context.Notifications.OrderByDescending(n => n.Id).Take(5).ToList()
        };

        return View(viewModel);
    }

    public IActionResult DownloadDashboardPdf()
    {
        LoadCommonData();

        var model = new AdminDashboardViewModel
        {
            TotalProducts = _context.Products.Count(),
            TotalOrders = _context.CartItemsDB.Count(),
            TotalRevenue = _context.CartItemsDB.Sum(c => c.Price * c.Quantity),
            RecentProducts = _context.Products.OrderByDescending(p => p.Id).Take(5).ToList(),
            RecentCartItems = _context.CartItemsDB.OrderByDescending(c => c.Id).Take(5).ToList()
        };

        return new ViewAsPdf("Dashboard", model)
        {
            FileName = "AdminDashboard.pdf",
            PageSize = Rotativa.AspNetCore.Options.Size.A4,
            PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape
        };
    }

    public IActionResult Index()
    {
        LoadCommonData();
        var products = _context.Products.ToList();
        return View(products);
    }

    // صفحة Create
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (ModelState.IsValid)
        {
            if (product.ImageFile != null && product.ImageFile.Length > 0)
            {
                var fileName = Path.GetFileName(product.ImageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                product.Image = fileName; // نخزن اسم الملف
            }

            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // صفحة Edit
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model, IFormFile imageFile)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;
            product.Description = model.Description;

            // لو المستخدم رفع صورة جديدة
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.Image = fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // صفحة Delete
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        // حذف الصورة من wwwroot/images لو موجودة
        if (!string.IsNullOrEmpty(product.Image))
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", product.Image);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
