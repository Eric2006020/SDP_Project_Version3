using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDP_V3.Models.Entities
{
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // For tailor-made requests
        public string CustomizationDetails { get; set; }

        // E.g., AE0000231 (Assigned during production step 1)
        public string SerialNumber { get; set; }

        // 0: Not Started, 1: Tapping, 2: Cutting... 8: Drying
        public int CurrentProductionStep { get; set; }
    }
}
