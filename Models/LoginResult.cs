using System;
using System.Collections.Generic;
using System.Text;

namespace POS_Cafe.Models
{
    public class LoginResult
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
