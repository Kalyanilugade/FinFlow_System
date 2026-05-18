using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinFlow.Application.DTOs.Auth
{
    public class RegisterDto
    {
        public required string Name { get; set; }= string.Empty;   
        public required string Email { get; set; } = string.Empty;

        public required string Password { get; set; } = string.Empty;
    }
}
