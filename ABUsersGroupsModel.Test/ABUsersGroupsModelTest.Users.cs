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
        public void Users_CanAdd1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;

            Assert.IsTrue(usersgroupsmodel.Users.CanAdd(users));
        }

        [Test]
        public void Users_CanAdd2()
        {
            ugp_users users = new ugp_users();
            Assert.IsFalse(usersgroupsmodel.Users.CanAdd(users));
        }

        [Test]
        public void Users_CanAdd3()
        {
            //invalid username
            ugp_users users = new ugp_users();
            users.users_username = "test<";
            users.users_displayname = "test";
            Assert.IsFalse(usersgroupsmodel.Users.CanAdd(users));
        }

        [Test]
        public void Users_CanAdd4()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);

            Assert.IsFalse(usersgroupsmodel.Users.CanAdd(users));

            usersgroupsmodel.Users.Remove(users);
        }

        [Test]
        public void Users_CanUpdate1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            
            usersgroupsmodel.Users.Add(users);

            string users_username2 = GetRandomString(8);
            string users_displayname2 = GetRandomString(8);

            ugp_users users2 = new ugp_users();
            users2.users_username = users_username2;
            users2.users_displayname = users_displayname2;

            usersgroupsmodel.Users.Add(users2);

            users2.users_username = users_username;
            Assert.IsFalse(usersgroupsmodel.Users.CanUpdate(users2));
            users2 = usersgroupsmodel.Users.List(r => r.users_username == users_username2).FirstOrDefault();

            usersgroupsmodel.Users.Remove(users);
            usersgroupsmodel.Users.Remove(users2);
        }
        
        [Test]
        public void Users_CanRemove1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);

            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;

            usersgroupsmodel.Users.Add(users);

            Assert.IsTrue(usersgroupsmodel.Users.CanRemove(users));

            string key = GetRandomString(8);
            string value = GetRandomString(8);

            ugp_usersextraattributes usersextraattributes = new ugp_usersextraattributes();
            usersextraattributes.users_id = users.users_id;
            usersextraattributes.usersextraattributes_key = key;
            usersextraattributes.usersextraattributes_value = value;
            
            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes);

            Assert.IsFalse(usersgroupsmodel.Users.CanRemove(users));

            usersgroupsmodel.UsersExtraAttributes.Remove(usersextraattributes);

            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);

            ugp_users2groups users2groups = new ugp_users2groups();
            users2groups.users_id = users.users_id;
            users2groups.groups_id = groups.groups_id;

            usersgroupsmodel.Users2Groups.Add(users2groups);

            Assert.IsFalse(usersgroupsmodel.Users.CanRemove(users));

            usersgroupsmodel.Users2Groups.Remove(users2groups);

            usersgroupsmodel.Users.Remove(users);
        }
        
    }
}
