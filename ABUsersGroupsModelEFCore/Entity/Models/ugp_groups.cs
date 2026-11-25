using System;
using System.Collections.Generic;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Models
{
    public partial class ugp_groups
    {
        public ugp_groups()
        {
            ugp_groups2groupsgroups = new HashSet<ugp_groups2groups>();
            ugp_groups2groupsgroups_id_membersNavigation = new HashSet<ugp_groups2groups>();
            ugp_users2groups = new HashSet<ugp_users2groups>();
        }

        public int groups_id { get; set; }
        public string groups_name { get; set; }

        public virtual ICollection<ugp_groups2groups> ugp_groups2groupsgroups { get; set; }
        public virtual ICollection<ugp_groups2groups> ugp_groups2groupsgroups_id_membersNavigation { get; set; }
        public virtual ICollection<ugp_users2groups> ugp_users2groups { get; set; }
    }
}
