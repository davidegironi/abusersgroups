using NUnit.Framework;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif

namespace AB.UsersGroups.Model.Test
{
    [TestFixture]
    public partial class ABUsersGroupsModelTest
    {

        [Test]
        public void Users2Groups_CanAdd1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);
            int users_id = users.users_id;

            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);
            int groups_id = groups.groups_id;

            ugp_users2groups users2groups = new ugp_users2groups();
            users2groups.users_id = users_id;
            users2groups.groups_id = groups_id;

            Assert.That(usersgroupsmodel.Users2Groups.CanAdd(users2groups), Is.EqualTo(true));

            usersgroupsmodel.Users2Groups.Add(users2groups);

            Assert.That(usersgroupsmodel.Users2Groups.CanAdd(users2groups), Is.EqualTo(false));

            usersgroupsmodel.Users2Groups.Remove(users2groups);

            usersgroupsmodel.Users.Remove(users);
            usersgroupsmodel.Groups.Remove(groups);
        }

        [Test]
        public void Users2Groups_CanUpdate1()
        {
            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);
            int users_id = users.users_id;

            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);
            int groups_id = groups.groups_id;

            ugp_users2groups users2groups = new ugp_users2groups();
            users2groups.users_id = users_id;
            users2groups.groups_id = groups_id;

            usersgroupsmodel.Users2Groups.Add(users2groups);

            Assert.That(usersgroupsmodel.Users2Groups.CanUpdate(users2groups), Is.EqualTo(false));

            usersgroupsmodel.Users2Groups.Remove(users2groups);

            usersgroupsmodel.Users.Remove(users);
            usersgroupsmodel.Groups.Remove(groups);
        }

    }
}
