using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CommerceEMVC.Models;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Product = CommerceEMVC.Models.Product;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // هنا نضيف DbSet للمنتجات
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    // 👈 أضف هذا السطر
    public DbSet<CartItemDB> CartItemsDB { get; set; }
    public DbSet<Notification> Notifications { get; set; }


}
