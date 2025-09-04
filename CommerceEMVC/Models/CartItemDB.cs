using System;

namespace CommerceEMVC.Models
{
    public class CartItemDB
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string UserId { get; set; } // لو عايز تربط بالمستخدم

        // 👈 التاريخ اللي اتضاف فيه المنتج للسلة
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";

    }
}
