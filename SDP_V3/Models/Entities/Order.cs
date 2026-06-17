using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDP_V3.Models.Entities
{
    public class Order
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; }
        public int UserID { get; set; }

        // Pricing
        public decimal Subtotal { get; set; }
        public decimal B2BDiscount { get; set; }
        public decimal TotalAmount { get; set; }

        // Tracking: Pending, In Production, Dispatched, Delivered
        public string OrderStatus { get; set; }

        // Logistics
        public string DeliveryMethod { get; set; }
        public DateTime? DeliveryDate { get; set; } // Nullable because it might not be scheduled yet
        public string ShippingAddress { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
