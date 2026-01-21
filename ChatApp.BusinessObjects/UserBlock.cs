using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.BusinessObjects
{
    public class UserBlock : BaseEntity<int>
    {
        //[Key]
        //public int BlockId { get; set; }
        public int UserId { get; set; }
        public int BlockedUserId { get; set; }


        public User User { get; set; }

    }
}
