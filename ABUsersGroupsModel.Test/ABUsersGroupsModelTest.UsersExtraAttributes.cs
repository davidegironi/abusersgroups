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
            Assert.That(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes), Is.EqualTo(false));

            usersextraattributes.users_id = users_id;
            usersextraattributes.usersextraattributes_key = key;
            usersextraattributes.usersextraattributes_value = value;

            Assert.That(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes), Is.EqualTo(true));

            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes);

            Assert.That(usersgroupsmodel.UsersExtraAttributes.CanAdd(usersextraattributes), Is.EqualTo(false));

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

            Assert.That(usersgroupsmodel.UsersExtraAttributes.CanUpdate(usersextraattributes2), Is.EqualTo(false));

            usersgroupsmodel.UsersExtraAttributes.Remove(usersgroupsmodel.UsersExtraAttributes.Find(usersextraattributes.usersextraattributes_id));
            usersgroupsmodel.UsersExtraAttributes.Remove(usersgroupsmodel.UsersExtraAttributes.FirstOrDefault(r => r.usersextraattributes_key == key2));

            usersgroupsmodel.Users.Remove(usersgroupsmodel.Users.Find(users.users_id));
        }

    }
}
