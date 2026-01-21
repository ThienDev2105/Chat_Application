using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.DTOs.UserDTOs.Auth
{
    public class LoginResponseModel
    {
        public string? Email { get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
        public string? RefreshToken { get; set; }

    }

    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty; 
        public string RefreshToken { get; set; } = string.Empty;
    }
    public class IdentityResponse 
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int Role { get; set; }
        public UserDTO? User { get; set; }
    }
}
