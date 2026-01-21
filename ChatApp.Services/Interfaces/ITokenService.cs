using ChatApp.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken(string ipAddress);
        Task<Tuple<string, RefreshToken>> RefreshTokens(string refreshToken, string ipAddress);
        Task RevokeRefreshToken(string refreshToken, string ipAddress, string reason = null);
    }
}
