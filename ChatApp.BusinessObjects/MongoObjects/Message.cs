using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects.MongoObjects
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }
        public int ConversationId { get; set; }
        public DateTime SendAt { get; set; } = DateTime.Now;
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string Content { get; set; }
        public string imageUrl { get; set; } = string.Empty;
        public string documentUrl { get; set; } = string.Empty;

        public Conversation conversation { get; set; }
    }
}
