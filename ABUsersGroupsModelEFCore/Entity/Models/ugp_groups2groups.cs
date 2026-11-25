using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Models
{
    public partial class ugp_groups2groups
    {
        public int groups_id { get; set; }
        public int groups_id_members { get; set; }
        public string groups2groups_logusername { get; set; }

        public virtual ugp_groups groups { get; set; }
        public virtual ugp_groups groups_id_membersNavigation { get; set; }
    }
}
