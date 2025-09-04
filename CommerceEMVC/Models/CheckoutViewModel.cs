using System.Collections.Generic;

namespace CommerceEMVC.Models
{
    public class CheckoutViewModel
    {
        public List<CartItemDB> CartItems { get; set; } = new List<CartItemDB>();
        public decimal Total => CartItems.Sum(c => c.Price * c.Quantity);
    }
}
