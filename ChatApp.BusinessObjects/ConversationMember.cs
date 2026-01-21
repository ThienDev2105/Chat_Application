using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class ConversationMember
    {
        [Key]
        public int MemberId { get; set; }
        public int ConversationId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        public DateTime LeftAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        public User user { get; set; }
        public Conversation conversation { get; set; }
    }
}
