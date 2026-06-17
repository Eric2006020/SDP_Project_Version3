using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDP_V3.Models.Entities
{
    public class Product
    {
        public int ProductID { get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }

        // True if the user can request tailor-made changes
        public bool IsCustomizable { get; set; }
        public int StockQuantity { get; set; }
    }
}
