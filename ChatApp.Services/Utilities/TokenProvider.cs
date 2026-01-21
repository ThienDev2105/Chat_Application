using ChatApp.Services.DTOs.UserDTOs.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Utilities
{
    public class TokenProvider(IConfiguration configuration)
    {
        public string GenerateToken(UserInfo info, string audience, string issuer)
        {
            string secretKey = configuration["JwtSettings:SecretKey"];//?? throw new Exception("Unfound Secret key");
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new Exception("Unfound Secret key");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new System.Security.Claims.ClaimsIdentity(
                [
                    new System.Security.Claims.Claim(ClaimTypes.Role, info.Role.ToString()),
                    new System.Security.Claims.Claim(ClaimTypes.Email, info.Email),
                    new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, info.UserId.ToString())
                ]),
                Expires = DateTime.UtcNow.AddHours(24), // Token valid for 1 day
                SigningCredentials = credentials,
                Issuer = issuer,
                Audience = audience
            };

            var handler = new JsonWebTokenHandler();

            string token = handler.CreateToken(tokenDescriptor);
            return token;
        }
    }
}
