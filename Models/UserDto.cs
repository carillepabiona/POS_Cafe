using System;
using System.Collections.Generic;
using System.Text;

namespace POS_Cafe.Models
{
    public class UserDto
    {
        public Guid UserId { get; set; }

        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";

        public Guid RoleId { get; set; }      // ADD THIS

        public string Role { get; set; } = "";

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
