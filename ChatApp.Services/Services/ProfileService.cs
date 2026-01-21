using AutoMapper;
using ChatApp.BusinessObjects;
using ChatApp.Repositories;
using ChatApp.Services.DTOs.UserDTOs.Auth;
using ChatApp.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Services
{
    public class ProfileService(IBaseRepository<User> _userRepo, IUnitOfWork _uow, IMapper _mapper) : IProfileService
    {
        public async Task<(bool Result, string Message)> DeleteUser(int userId)
        {
            var user =  await _userRepo.GetByIdAsync(userId);
            if (user == null)
            {
                return (false, "User not found");
            }
            await _userRepo.DeleteAsync(userId);

            await _uow.SaveChangesAsync();

            return (true, "Delete successfully!" );
        }

        public async Task<IEnumerable<UserSumary>> GetAllUser()
        {
            var users = await _userRepo.GetAllIncludeAsync();
            if (!users.Any())
            {
                throw new Exception("No users found");
            }
            var userSumary = _mapper.Map<IEnumerable<UserSumary>>(users);
            return userSumary;
        }


        public async Task<UserProfile> GetDetailInfo(int userId)
        {
            var user =  await _userRepo.GetByInformationAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            var userProfile = _mapper.Map<UserProfile>(user);
            return userProfile;
        }

        public async Task<UserProfile> UpdateInfo(UserProfile dto)
        {
            var ExistingUser = await _userRepo.GetByIdAsync(dto.UserId);
            if (ExistingUser == null)
            {
                throw new Exception("User not found");
            }
            _mapper.Map(dto, ExistingUser);
            await _userRepo.UpdateAsync(ExistingUser);
            await _uow.SaveChangesAsync();
            var result = _mapper.Map<UserProfile>(ExistingUser);
            return result;
        }
    }
}
