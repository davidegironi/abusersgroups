#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Collections.Generic;
using System.Linq;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif

namespace AB.UsersGroups.Model
{
    public class Groups2GroupsRepository : GenericDataRepository<ugp_groups2groups, ABUsersGroupsModel>
    {
        public Groups2GroupsRepository() : base() { }

        /// <summary>
        /// Check if Groups2Groups can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_groups2groups[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_groups2groups item in items)
            {

                if (ret)
                {
                    if (item.groups_id == item.groups_id_members)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group can not be self member." }).ToArray();
                    }
                }

                if (ret)
                {
                    if (Any(r => r.groups_id == item.groups_id && r.groups_id_members == item.groups_id_members))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group already inserted." }).ToArray();
                    }
                }

                if (ret)
                {
                    List<int> _groups_idL = new List<int>();
                    if (CheckCircularGroups2Groups(ref _groups_idL, item.groups_id, item.groups_id_members))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Group recursion denied." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Update for Groups2Groups is disabled
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_groups2groups[] items)
        {
            return false;
        }


        /// <summary>
        /// Check circular references
        /// </summary>
        /// <param name="_groups_idL"></param>
        /// <param name="_groups_id"></param>
        /// <param name="_groups_id_members"></param>
        /// <returns></returns>
        private bool CheckCircularGroups2Groups(ref List<int> _groups_idL, int _groups_id, int _groups_id_members)
        {
            foreach (ugp_groups2groups groups2groups in List(r => r.groups_id_members == _groups_id))
            {
                if (!_groups_idL.Contains(groups2groups.groups_id))
                    _groups_idL.Add(groups2groups.groups_id);
                //check if is recursive calling
                if (_groups_idL.Contains(_groups_id_members))
                    return true;
                //check parent groups
                if (CheckCircularGroups2Groups(ref _groups_idL, groups2groups.groups_id, _groups_id_members))
                    return true;
            }
            return false;
        }

    }
}
