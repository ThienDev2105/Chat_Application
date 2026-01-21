using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.DTOs.UserDTOs.Auth
{
    public class RefreshRequestModel
    {
        public string? Token { get; set; }
    }
    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
