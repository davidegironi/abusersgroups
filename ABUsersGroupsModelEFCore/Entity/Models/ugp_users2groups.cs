using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Models
{
    public partial class ugp_users2groups
    {
        public int users_id { get; set; }
        public int groups_id { get; set; }
        public string users2groups_logusername { get; set; }

        public virtual ugp_groups groups { get; set; }
        public virtual ugp_users users { get; set; }
    }
}
