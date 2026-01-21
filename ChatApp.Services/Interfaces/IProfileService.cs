using ChatApp.Services.DTOs.UserDTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.Interfaces
{
    public interface IProfileService
    {
        //admin
        public Task<IEnumerable<UserSumary>> GetAllUser();
        public Task<(bool Result, string Message)> DeleteUser(int userId);
        //common
        public Task<UserProfile> GetDetailInfo(int userId);
        public Task<UserProfile> UpdateInfo(UserProfile dto);
        
    }
}
