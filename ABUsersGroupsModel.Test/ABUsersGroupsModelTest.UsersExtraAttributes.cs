using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using AB.UsersGroups.Model.Entity;

namespace AB.UsersGroups.Model.Test
{
    [TestFixture]
    public partial class ABUsersGroupsModelTest
    {

        [Test]
        public void UsersExtraAttributes_CanAdd1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);
            int users_id = users.users_id;

            string key = GetRandomString(8);
            string value = GetRandomString(8);

            ugp_usersextraattributes usersextraattributes = new ugp_usersextraattributes();
            Assert.IsFalse(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes));

            usersextraattributes.users_id = users_id;
            usersextraattributes.usersextraattributes_key = key;
            usersextraattributes.usersextraattributes_value = value;

            Assert.IsTrue(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes));

            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes);

            Assert.IsFalse(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes));

            usersgroupsmodel.UsersExtraAttributes.Remove(usersextraattributes);

            usersgroupsmodel.Users.Remove(users);
        }

        [Test]
        public void UsersExtraAttributes_CanUpdate1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);
            int users_id = users.users_id;

            string key = GetRandomString(8);
            string value = GetRandomString(8);

            ugp_usersextraattributes usersextraattributes = new ugp_usersextraattributes();
            usersextraattributes.users_id = users_id;
            usersextraattributes.usersextraattributes_key = key;
            usersextraattributes.usersextraattributes_value = value;

            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes);

            string key2 = GetRandomString(8);
            string value2 = GetRandomString(8);

            ugp_usersextraattributes usersextraattributes2 = new ugp_usersextraattributes();
            usersextraattributes2.users_id = users_id;
            usersextraattributes2.usersextraattributes_key = key2;
            usersextraattributes2.usersextraattributes_value = value2;

            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes2);

            usersextraattributes2.usersextraattributes_key = key;

            Assert.IsFalse(usersgroupsmodel.UsersExtraAttributes.CanUpdate(usersextraattributes2));

            usersextraattributes2 = usersgroupsmodel.UsersExtraAttributes.List(r => r.usersextraattributes_key == key2).FirstOrDefault();

            usersgroupsmodel.UsersExtraAttributes.Remove(usersextraattributes);
            usersgroupsmodel.UsersExtraAttributes.Remove(usersextraattributes2);

            usersgroupsmodel.Users.Remove(users);
        }
        
    }
}
