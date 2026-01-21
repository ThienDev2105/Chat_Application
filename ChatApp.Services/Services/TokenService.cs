using ChatApp.BusinessObjects;
using ChatApp.Repositories;
using ChatApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Services
{
    public class TokenService(IBaseRepository<User> _userRepo,
        IBaseRepository<RefreshToken> _tokenRepo,
        IConfiguration _configuration,
        IUnitOfWork _uow) : ITokenService
    {
        public string GenerateAccessToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]!);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                //new Claim(ClaimTypes.Role, user.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["AccessTokenExpirationMinutes"]!)),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public RefreshToken GenerateRefreshToken(string ipAddress)
        {
            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                Expires = DateTime.UtcNow.AddDays(double.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"]!)),
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
            return refreshToken;
        }

        public async Task<Tuple<string, RefreshToken>> RefreshTokens(string refreshTokenString, string ipAddress)
        {
            var refreshToken = await _tokenRepo.GetByInformationAsync(rt => rt.Token == refreshTokenString, q => q.Include(rt => rt.User));//_context.RefreshTokens
                //.Include(rt => rt.User)
                //.SingleOrDefaultAsync(rt => rt.Token == refreshTokenString);

            // 1. Kiểm tra Refresh Token có tồn tại không
            if (refreshToken == null)
            {
                throw new ApplicationException("Invalid refresh token.");
            }

            // 2. Kiểm tra Refresh Token đã bị thu hồi hoặc hết hạn chưa
            if (refreshToken.IsRevoked)
            {
                // Nếu token bị thu hồi nhưng có token thay thế, đó là dấu hiệu của tấn công replay
                // Nên thu hồi cả chuỗi token từ kẻ tấn công để đảm bảo an toàn
                if (!string.IsNullOrEmpty(refreshToken.ReplacedByToken))
                {
                    await RevokeDescendantRefreshTokens(refreshToken, ipAddress, $"Attempted replay attack for revoked token: {refreshToken.Token}");
                }
                throw new ApplicationException("Refresh token is revoked.");
            }

            if (refreshToken.IsExpired)
            {
                throw new ApplicationException("Refresh token is expired.");
            }

            // 3. Tạo Access Token mới
            var newAccessToken = GenerateAccessToken(refreshToken.User);

            // 4. Tạo Refresh Token mới (Rotating Refresh Token)
            var newRefreshToken = GenerateRefreshToken(ipAddress);

            // 5. Thu hồi Refresh Token cũ và liên kết nó với Refresh Token mới
            refreshToken.Revoked = DateTime.UtcNow;
            refreshToken.RevokedByIp = ipAddress;
            refreshToken.ReplacedByToken = newRefreshToken.Token;

            // 6. Lưu Refresh Token mới vào DB và cập nhật Refresh Token cũ
           // refreshToken.User.RefreshTokens.Add(newRefreshToken); // Gán RT mới cho user
            //_context.RefreshTokens.Update(refreshToken);
            await _tokenRepo.UpdateAsync(refreshToken);
            
            await _uow.SaveChangesAsync();

            return new Tuple<string, RefreshToken>(newAccessToken, newRefreshToken);
        }

        public async Task RevokeRefreshToken(string refreshTokenString, string ipAddress, string? reason = null)
        {
            var refreshToken = await _tokenRepo.GetByInformationAsync(rt => rt.Token == refreshTokenString);//_context.RefreshTokens.SingleOrDefaultAsync(rt => rt.Token == refreshTokenString);

            if (refreshToken == null) throw new ApplicationException("Invalid refresh token.");

            if (refreshToken.IsRevoked) return; // Đã bị thu hồi rồi

            refreshToken.Revoked = DateTime.UtcNow;
            refreshToken.RevokedByIp = ipAddress;
            refreshToken.ReasonRevoked = reason;

            //_context.RefreshTokens.Update(refreshToken);
            await _tokenRepo.UpdateAsync(refreshToken);
            await _uow.SaveChangesAsync();
        }

        // Helper private method for replay attack detection
        private async Task RevokeDescendantRefreshTokens(RefreshToken refreshToken, string ipAddress, string reason)
        {
            // recursively revoke all descendant tokens in the lineage
            if (!string.IsNullOrEmpty(refreshToken.ReplacedByToken))
            {
                var childToken = await _tokenRepo.GetByInformationAsync(x => x.Token == refreshToken.ReplacedByToken);//_context.RefreshTokens.SingleOrDefaultAsync(x => x.Token == refreshToken.ReplacedByToken);
                if (childToken != null)
                {
                    childToken.Revoked = DateTime.UtcNow;
                    childToken.RevokedByIp = ipAddress;
                    childToken.ReasonRevoked = reason;
                    //_context.RefreshTokens.Update(childToken);
                    await _tokenRepo.UpdateAsync(childToken);
                    await _uow.SaveChangesAsync(); // Lưu ngay lập tức
                    await RevokeDescendantRefreshTokens(childToken, ipAddress, reason);
                }
            }
        }
    }
}
