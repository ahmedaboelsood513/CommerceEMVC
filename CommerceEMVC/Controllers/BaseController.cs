using CommerceEMVC.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class BaseController : Controller
{
    protected readonly ApplicationDbContext _context;

    public BaseController(ApplicationDbContext context)
    {
        _context = context;
    }

    protected void LoadCommonData()
    {
        if (User.Identity.IsAuthenticated)
        {
            var userId = User.Identity.Name ?? "Guest";

            // عدد عناصر السلة
            ViewBag.CartCount = _context.CartItemsDB
                .Where(c => c.UserId == userId && c.Status == "Pending")
                .Count();

            // الإشعارات للأدمين فقط
            if (User.IsInRole("Admin"))
            {
                var notifications = _context.Notifications
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(5)
                    .ToList();

                ViewBag.Notifications = notifications;
                ViewBag.NotificationsCount = notifications.Count;
            }
        }
    }
}
