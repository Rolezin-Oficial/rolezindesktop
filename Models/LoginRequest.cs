using System;
using System.Collections.Generic;
using System.Text;

namespace rolezindesktop.Models
{
    public class LoginRequest
    {
        public required string Email { get; set; }
        public required string Senha { get; set; }
    }
}
