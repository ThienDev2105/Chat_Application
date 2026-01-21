using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class GroupActivityLog : BaseEntity<int>
    {
        //[Key]
        //public int ActivityId { get; set; }
        public int GroupId { get; set; }
        public int UserId { get; set; }
        public ActivityType Action { get; set; }
        public enum ActivityType
        {
            Joined = 1,
            Left = 2,
            Kicked = 3,
            Renamed = 4
        }


        public User user { get; set; }
        public Conversation conversation { get; set; }
    }
}
