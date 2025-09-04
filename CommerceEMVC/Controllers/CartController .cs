using Microsoft.AspNetCore.Mvc;
using CommerceEMVC.Data;
using CommerceEMVC.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace CommerceEMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = User.Identity.Name ?? "Guest";
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            var cartItem = new CartItemDB
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity,
                UserId = userId,
                CreatedAt = DateTime.Now,
                Status = "Pending"
            };

            _context.CartItemsDB.Add(cartItem);

            // Notification for admin
            _context.Notifications.Add(new Notification
            {
                Title = "New Order Added",
                Message = $"User {userId} added {quantity} x {product.Name}",
                CreatedAt = DateTime.Now,
                IsRead = false
            });

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Cart");
        }


        public IActionResult Index()
        {
            var userId = User.Identity.Name ?? "Guest";
            var cartItems = _context.CartItemsDB
                .Where(c => c.UserId == userId && c.Status == "Pending")
                .ToList();

            return View(cartItems); // ✅ الآن الـ View يجب أن يكون @model IEnumerable<CartItemDB>
        }

        public IActionResult Checkout()
        {
            var userId = User.Identity.Name ?? "Guest";
            var cartItems = _context.CartItemsDB
                .Where(c => c.UserId == userId && c.Status == "Pending")
                .ToList();

            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(string Email)
        {
            var userId = User.Identity.Name ?? "Guest";
            var cartItems = _context.CartItemsDB
                .Where(c => c.UserId == userId && c.Status == "Pending")
                .ToList();

            foreach (var item in cartItems)
            {
                item.Status = "Ordered";
                item.CreatedAt = DateTime.Now;

                _context.Notifications.Add(new Notification
                {
                    Title = "New Order",
                    Message = $"User {userId} ordered {item.Quantity} x {item.ProductName}",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("OrderConfirmation");
        }

        public IActionResult OrderConfirmation()
        {
            return View();
        }
    }
}
