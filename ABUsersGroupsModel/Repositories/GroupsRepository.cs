#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AB.Data.Model;
using AB.UsersGroups.Model.Entity;

namespace AB.UsersGroups.Model
{
    public class GroupsRepository : GenericDataRepository<ugp_groups, ABUsersGroupsModel>
    {
        public GroupsRepository() : base() { }


        /// <summary>
        /// Remove Groups and the his Groups2Groups associations
        /// </summary>
        /// <param name="items"></param>
        public override void Remove(params ugp_groups[] items)
        {
            foreach (ugp_groups item in items)
            {
                BaseModel.Groups2Groups.Remove(BaseModel.Groups2Groups.List(r => r.groups_id == item.groups_id).ToArray());
                BaseModel.Groups2Groups.Remove(BaseModel.Groups2Groups.List(r => r.groups_id_members == item.groups_id).ToArray());
            }

            base.Remove(items);
        }


        /// <summary>
        /// Check if Groups can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_groups[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_groups item in items)
            {
                try
                {
                    if (!Regex.Match(item.groups_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.groups_name.Length < 1 || item.groups_name.Length > 128)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Group name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (List(r => r.groups_name == item.groups_name).Count() > 0)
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
        /// Check if Groups can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_groups[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_groups item in items)
            {
                try
                {
                    if (!Regex.Match(item.groups_name, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.groups_name.Length < 1 || item.groups_name.Length > 128)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group name may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Group name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (List(r => r.groups_id != item.groups_id && r.groups_name == item.groups_name).Count() > 0)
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
        /// Check if Groups can be removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params ugp_groups[] items)
        {
            errors = new string[] { };

            //do not check foreings
            bool ret = base.CanRemove(false, excludedForeingKeys, ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_groups item in items)
            {
                if (BaseModel.Users2Groups.List(r => r.groups_id == item.groups_id).Count() > 0)
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Groups has Users dependencies." }).ToArray();
                }

                if (!ret)
                    break;
            }

            return ret;
        }
        
    }
}
