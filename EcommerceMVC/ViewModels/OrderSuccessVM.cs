using System;
using System.Collections.Generic;

namespace EcommerceMVC.ViewModels
{
    public class OrderSuccessVM
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string PaymentMethod { get; set; } = "COD";
        public string ShippingMethod { get; set; } = "Grab";
        public double Subtotal { get; set; }
        public double ShippingFee { get; set; }
        public double Total { get; set; }
        public List<CartItem> Items { get; set; } = new();
    }
}
