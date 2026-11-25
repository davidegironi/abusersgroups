#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif

namespace AB.UsersGroups.Model
{
    public class UsersExtraAttributesRepository : GenericDataRepository<ugp_usersextraattributes, ABUsersGroupsModel>
    {
        public UsersExtraAttributesRepository() : base() { }


        /// <summary>
        /// Check if UsersExtraAttributes can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_usersextraattributes[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_usersextraattributes item in items)
            {
                try
                {
                    if (item.usersextraattributes_key.Length < 1)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Key could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Key could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.usersextraattributes_key == item.usersextraattributes_key && r.users_id == item.users_id))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Key already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if UsersExtraAttributes can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_usersextraattributes[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_usersextraattributes item in items)
            {
                try
                {
                    if (item.usersextraattributes_key.Length < 1)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Key could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Key could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.usersextraattributes_id != item.usersextraattributes_id && r.usersextraattributes_key == item.usersextraattributes_key && r.users_id == item.users_id))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Key already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }

    }
}
