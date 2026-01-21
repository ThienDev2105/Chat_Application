using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.DTOs.UserDTOs.Auth
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty; 
        public string Password { get; set; } = string.Empty;
    }
}
