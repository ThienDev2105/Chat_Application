using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class RefreshToken 
    {

        [Key]
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expires { get; set; }
        public DateTime Created { get; set; }
        public string CreatedByIp { get; set; } = string.Empty;
        public DateTime? Revoked { get; set; }
        public string? RevokedByIp { get; set; }
        public string? ReplacedByToken { get; set; }
        public string? ReasonRevoked { get; set; }

        public bool IsExpired => DateTime.UtcNow >= Expires;
        public bool IsRevoked => Revoked != null;
        public bool IsActive => !IsRevoked && !IsExpired;

        [JsonIgnore]
        public User User { get; set; } = null!;
        public int UserId { get; set; }

        //public Guid Id { get; set; }
        //public string Token { get; set; }
        //public int UserId { get; set; }
        //public DateTime Expiry { get; set; }
        //public DateTime Created { get; set; }

        //public DateTime? Revoked { get; set; }

        //public bool IsExpired => DateTime.UtcNow >= Expires;
        //public bool IsActive => Revoked == null && !IsExpired;
        //public User User { get; set; }
    }
}
