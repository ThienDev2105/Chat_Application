using AutoMapper;
using ChatApp.BusinessObjects;
using ChatApp.Repositories;
using ChatApp.Services.DTOs.UserDTOs.Auth;
using ChatApp.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Services
{
    public class AuthService(IBaseRepository<User>  _userRepo, IConfiguration _configuration, IMapper _mapper, IUnitOfWork _uow) : IAuthService
    {
        public async Task<UserDTO> GetLogin(LoginRequestDTO request)
        {
            try
            {
                var info = await _userRepo.GetByInformationAsync(e => e.Email.Equals(request.Email)  && e.PasswordHash.Equals(request.Password));
                var dataResponse = _mapper.Map<UserDTO>(info);
                return dataResponse ?? throw new Exception("Không tìm thấy người dùng"); 
            }
            catch (Exception ex) { return null; }
        }
        public async Task<(bool Result, UserDTO? response, string Message)> Register(RegisterRequest request)
        {
            var existingUser = await _userRepo.GetByInformationAsync(u => u.Email == request.Email);

            if (existingUser != null)
            {
                return (false, null, "User already exists"); 
            }

            var data = _mapper.Map<User>(request);

            var result = await _userRepo.AddAsync(data);
            await _uow.SaveChangesAsync();
            var dataResponse = _mapper.Map<UserDTO>(result);
            return (true, dataResponse, "Registration successful");
        }
    }
}
