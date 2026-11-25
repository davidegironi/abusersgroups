#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif
using NUnit.Framework;

namespace AB.UsersGroups.Model.Test
{
    [TestFixture]
    public partial class ABUsersGroupsModelTest
    {

        [Test]
        public void Groups_CanAdd1()
        {
            string groups_name = GetRandomString(8);

            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;

            Assert.That(usersgroupsmodel.Groups.CanAdd(groups), Is.EqualTo(true));
        }

        [Test]
        public void Groups_CanAdd2()
        {
            ugp_groups groups = new ugp_groups();
            Assert.That(usersgroupsmodel.Groups.CanAdd(groups), Is.EqualTo(false));
        }

        [Test]
        public void Groups_CanAdd3()
        {
            ugp_groups groups = new ugp_groups();
            groups.groups_name = "test<";
            Assert.That(usersgroupsmodel.Groups.CanAdd(groups), Is.EqualTo(false));
        }

        [Test]
        public void Groups_CanAdd4()
        {
            string groups_name = GetRandomString(8);

            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);

            Assert.That(usersgroupsmodel.Groups.CanAdd(groups), Is.EqualTo(false));

            usersgroupsmodel.Groups.Remove(groups);
        }

        [Test]
        public void Groups_CanUpdate1()
        {
            string groups_name = GetRandomString(8);

            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);

            string groups_name2 = GetRandomString(8);

            ugp_groups groups2 = new ugp_groups();
            groups2.groups_name = groups_name2;

            usersgroupsmodel.Groups.Add(groups2);

            groups2.groups_name = groups_name;
            Assert.That(usersgroupsmodel.Groups.CanUpdate(groups2), Is.EqualTo(false));

            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups.groups_id));
            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups2.groups_id));
        }

        [Test]
        public void Groups_CanRemove1()
        {
            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);


            string groups_name2 = GetRandomString(8);
            ugp_groups groups2 = new ugp_groups();
            groups2.groups_name = groups_name2;
            usersgroupsmodel.Groups.Add(groups2);

            string users_username = GetRandomString(8);
            string users_displayname = GetRandomString(8);
            ugp_users users = new ugp_users();
            users.users_username = users_username;
            users.users_displayname = users_displayname;
            usersgroupsmodel.Users.Add(users);

            ugp_users2groups users2groups = new ugp_users2groups();
            users2groups.users_id = users.users_id;
            users2groups.groups_id = groups.groups_id;
            users2groups.users2groups_logusername = "test";
            usersgroupsmodel.Users2Groups.Add(users2groups);

            ugp_groups2groups groups2groups = new ugp_groups2groups();
            groups2groups.groups_id = groups.groups_id;
            groups2groups.groups_id_members = groups2.groups_id;

            Assert.That(usersgroupsmodel.Groups.CanRemove(groups), Is.EqualTo(false));

            usersgroupsmodel.Users2Groups.Remove(users2groups);

            Assert.That(usersgroupsmodel.Groups.CanRemove(groups), Is.EqualTo(true));

            usersgroupsmodel.Users.Remove(usersgroupsmodel.Users.Find(users.users_id));

            Assert.DoesNotThrow(() => usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups.groups_id)));
            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups2.groups_id));
        }

    }
}
