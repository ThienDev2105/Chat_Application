using ChatApp.Services.DTOs.UserDTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<UserDTO> GetLogin(LoginRequestDTO request);
        public Task<(bool Result, UserDTO? response, string Message)> Register(RegisterRequest request);
    }
}
