#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Linq;
using System.Collections.Generic;
using AB.Data.Model;
using AB.UsersGroups.Model.Entity;

namespace AB.UsersGroups.Model
{
    public class Users2GroupsRepository : GenericDataRepository<ugp_users2groups, ABUsersGroupsModel>
    {
        public Users2GroupsRepository() : base() { }


        /// <summary>
        /// Check if User2Groups can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_users2groups[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_users2groups item in items)
            {

                if (ret)
                {
                    if (List(r => r.groups_id == item.groups_id && r.users_id == item.users_id).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Update for Users2Groups is disabled
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_users2groups[] items)
        {
            return false;
        }
    }
}
