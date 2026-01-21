using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.DTOs.UserDTOs.Auth
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        public string Username { get; set; } = $"User_{Guid.NewGuid():N}".Substring(0,11);
        public string AvatarUrl { get; set; } = string.Empty;
    }
}
