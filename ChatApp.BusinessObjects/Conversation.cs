using ChatApp.BusinessObjects.MongoObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class Conversation : BaseEntity<int>
    {
        //[Key]
        //public int ConversationId { get; set; }
        public string ConversationName { get; set; }
        public ConversationType Type { get; set; }

        public enum ConversationType
        {
            Private = 1,
            Group = 2
        }
        public ICollection<ConversationMember> ConversationMembers { get; set; }
        public ICollection<GroupActivityLog> GroupActivityLogs { get; set; }
        public ICollection<Message> Messages { get; set; }
    }
}
