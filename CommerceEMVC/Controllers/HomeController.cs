using CommerceEMVC.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class HomeController : BaseController
{
    public HomeController(ApplicationDbContext context) : base(context) { }

    public IActionResult Index()
    {
        LoadCommonData(); // CartCount + Notifications
        var products = _context.Products.ToList();
        return View(products);
    }
}