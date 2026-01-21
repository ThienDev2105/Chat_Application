using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class User : BaseEntity<int>
    {
        //[Key]
        //public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string AvatarUrl { get; set; }
        public string Status { get; set; } // e.g., Online, Offline, Busy
        public int Role { get; set; } // e.g., User, Admin

        public enum UserRole
        {
            User = 1,
            Admin = 2
        }
        public ICollection<ConversationMember> ConversationMembers { get; set; }
        public ICollection<UserBlock> BlockedUsers { get; set; }
        //public ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}
