using System;
using System.Collections.Generic;

namespace CommerceEMVC.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Confirmed

        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
