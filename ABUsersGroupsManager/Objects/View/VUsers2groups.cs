#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AB.UsersGroups.Manager.Objects.View
{
    class VUsers2groups
    {
        public int users_id { get; set; }
        public int groups_id { get; set; }

        public string groupname { get; set; }
        public string username { get; set; }
    }
}
