using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDP_V3.Models.Entities
{
    public class SupportTicket
    {
        public int TicketID { get; set; }
        public int UserID { get; set; }

        // Nullable, in case they are asking a general question not tied to a specific order
        public int? RelatedOrderID { get; set; }

        public string Subject { get; set; }
        public string MessageBody { get; set; }

        // Status: "Open", "Staff Replied", "Closed"
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
