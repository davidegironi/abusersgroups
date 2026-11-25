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
        public void Groups2Groups_CanAdd1()
        {
            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);
            int groups_id = groups.groups_id;

            string groups_name2 = GetRandomString(8);
            ugp_groups groups2 = new ugp_groups();
            groups2.groups_name = groups_name2;
            usersgroupsmodel.Groups.Add(groups2);
            int groups_id2 = groups2.groups_id;

            ugp_groups2groups groups2groups = new ugp_groups2groups();
            groups2groups.groups_id = groups_id;
            groups2groups.groups_id_members = groups_id2;

            Assert.That(usersgroupsmodel.Groups2Groups.CanAdd(groups2groups), Is.EqualTo(true));

            usersgroupsmodel.Groups2Groups.Add(groups2groups);

            Assert.That(usersgroupsmodel.Groups2Groups.CanAdd(groups2groups), Is.EqualTo(false));

            usersgroupsmodel.Groups2Groups.Remove(usersgroupsmodel.Groups2Groups.FirstOrDefault(r => r.groups_id == groups_id && r.groups_id_members == groups_id2));

            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups.groups_id));
            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups2.groups_id));
        }

        [Test]
        public void Groups2Groups_CanAdd2()
        {
            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);
            int groups_id = groups.groups_id;

            string groups_name2 = GetRandomString(8);
            ugp_groups groups2 = new ugp_groups();
            groups2.groups_name = groups_name2;
            usersgroupsmodel.Groups.Add(groups2);
            int groups_id2 = groups2.groups_id;

            string groups_name3 = GetRandomString(8);
            ugp_groups groups3 = new ugp_groups();
            groups3.groups_name = groups_name3;
            usersgroupsmodel.Groups.Add(groups3);
            int groups_id3 = groups3.groups_id;

            ugp_groups2groups groups2groups = new ugp_groups2groups();
            groups2groups.groups_id = groups_id;
            groups2groups.groups_id_members = groups_id2;

            Assert.That(usersgroupsmodel.Groups2Groups.CanAdd(groups2groups), Is.EqualTo(true));
            usersgroupsmodel.Groups2Groups.Add(groups2groups);

            ugp_groups2groups groups2groups2 = new ugp_groups2groups();
            groups2groups2.groups_id = groups_id2;
            groups2groups2.groups_id_members = groups_id3;

            Assert.That(usersgroupsmodel.Groups2Groups.CanAdd(groups2groups2), Is.EqualTo(true));
            usersgroupsmodel.Groups2Groups.Add(groups2groups2);

            //check for cycle
            ugp_groups2groups groups2groups3 = new ugp_groups2groups();
            groups2groups3.groups_id = groups_id3;
            groups2groups3.groups_id_members = groups_id2;

            Assert.That(usersgroupsmodel.Groups2Groups.CanAdd(groups2groups3), Is.EqualTo(false));

            usersgroupsmodel.Groups2Groups.Remove(usersgroupsmodel.Groups2Groups.FirstOrDefault(r => r.groups_id == groups_id && r.groups_id_members == groups_id2));
            usersgroupsmodel.Groups2Groups.Remove(usersgroupsmodel.Groups2Groups.FirstOrDefault(r => r.groups_id == groups_id2 && r.groups_id_members == groups_id3));

            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups.groups_id));
            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups2.groups_id));
            usersgroupsmodel.Groups.Remove(usersgroupsmodel.Groups.Find(groups3.groups_id));
        }

        [Test]
        public void Groups2Groups_CanUpdate1()
        {
            string groups_name = GetRandomString(8);
            ugp_groups groups = new ugp_groups();
            groups.groups_name = groups_name;
            usersgroupsmodel.Groups.Add(groups);
            int groups_id = groups.groups_id;

            string groups_name2 = GetRandomString(8);
            ugp_groups groups2 = new ugp_groups();
            groups2.groups_name = groups_name2;
            usersgroupsmodel.Groups.Add(groups2);
            int groups_id2 = groups2.groups_id;

            ugp_groups2groups groups2groups = new ugp_groups2groups();
            groups2groups.groups_id = groups_id;
            groups2groups.groups_id_members = groups_id2;

            usersgroupsmodel.Groups2Groups.Add(groups2groups);

            Assert.That(usersgroupsmodel.Groups2Groups.CanUpdate(groups2groups), Is.EqualTo(false));

            usersgroupsmodel.Groups2Groups.Remove(groups2groups);

            usersgroupsmodel.Groups.Remove(groups);
            usersgroupsmodel.Groups.Remove(groups2);
        }

    }
}
