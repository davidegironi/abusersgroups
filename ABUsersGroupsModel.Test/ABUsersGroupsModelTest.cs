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
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABUsersGroupsModelTest()
        {
            usersgroupsmodel = new ABUsersGroupsModel(false);
        }
        
        private string GetRandomString(int length)
        {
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
