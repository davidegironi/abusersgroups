#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System.Linq;
using System.Text.RegularExpressions;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif

namespace AB.UsersGroups.Model
{
    public class UsersRepository : GenericDataRepository<ugp_users, ABUsersGroupsModel>
    {
        public UsersRepository() : base() { }


        /// <summary>
        /// Check if Users can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_users[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_users item in items)
            {
                try
                {
                    if (!Regex.Match(item.users_username, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.users_username.Length < 1 || item.users_username.Length > 64)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Username may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 64 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Username could not be empty." }).ToArray();
                }

                try
                {
                    if (item.users_displayname.Length < 1 || item.users_displayname.Length > 256)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Display Name could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Display Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.users_username == item.users_username))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "User already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if Users can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_users[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_users item in items)
            {
                try
                {
                    if (!Regex.Match(item.users_username, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.users_username.Length < 1 || item.users_username.Length > 64)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Username may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 64 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Username could not be empty." }).ToArray();
                }

                try
                {
                    if (item.users_displayname.Length < 1 || item.users_displayname.Length > 256)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Display Name could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Display Name could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.users_id != item.users_id && r.users_username == item.users_username))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "User already inserted." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }

        /// <summary>
        /// Check if Users can be removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params ugp_users[] items)
        {
            errors = new string[] { };

            bool ret = base.CanRemove(checkForeingKeys, excludedForeingKeys, ref errors, items);
            if (!ret)
                return ret;

            return ret;
        }

    }
}
