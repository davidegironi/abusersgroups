using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Models
{
    public partial class ugp_usersextraattributes
    {
        public int usersextraattributes_id { get; set; }
        public int users_id { get; set; }
        public string usersextraattributes_key { get; set; }
        public string usersextraattributes_value { get; set; }

        public virtual ugp_users users { get; set; }
    }
}
