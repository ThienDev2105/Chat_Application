using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Services.DTOs.UserDTOs.Auth
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string AvatarUrl { get; set; }
        public string Status { get; set; } // e.g., Online, Offline, Busy
        public int Role { get; set; }
    }
    public class UserInfo
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public int Role { get; set; }
    }
    public class UserProfile
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string AvatarUrl { get; set; }
    }
    public class UserSumary
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string AvatarUrl { get; set; }
        public string Status { get; set; }
    }
}
