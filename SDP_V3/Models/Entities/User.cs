using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDP_V3.Models.Entities
{
    public class User
    {
        public int UserID { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        // Roles: "Normal Customer", "B2B Member", "CS Staff", "Production", etc.
        public string Role { get; set; }

        // B2B Specific Fields
        public string CompanyName { get; set; }
        public bool IsB2BApproved { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
