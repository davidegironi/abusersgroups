using NUnit.Framework;
using System;
using System.Threading;

namespace AB.UsersGroups.Model.Test
{
    [TestFixture]
    public partial class ABUsersGroupsModelTest
    {
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABUsersGroupsModelTest()
        {
            usersgroupsmodel = new ABUsersGroupsModel(false);
        }

        private string GetRandomString(int length)
        {
            Thread.Sleep(1);
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }
    }
}
