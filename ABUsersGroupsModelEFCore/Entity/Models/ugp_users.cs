using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Models
{
    public partial class ugp_users
    {
        public ugp_users()
        {
            ugp_users2groups = new HashSet<ugp_users2groups>();
            ugp_usersextraattributes = new HashSet<ugp_usersextraattributes>();
        }

        public int users_id { get; set; }
        public string users_username { get; set; }
        public string users_displayname { get; set; }

        public virtual ICollection<ugp_users2groups> ugp_users2groups { get; set; }
        public virtual ICollection<ugp_usersextraattributes> ugp_usersextraattributes { get; set; }
    }
}
