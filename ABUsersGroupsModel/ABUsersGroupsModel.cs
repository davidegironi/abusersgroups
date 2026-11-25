#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Context;
#endif

namespace AB.UsersGroups.Model
{
    public class ABUsersGroupsModel : GenericDataModel
    {
        // Repositories
        public UsersRepository Users { get; private set; }
        public GroupsRepository Groups { get; private set; }
        public UsersExtraAttributesRepository UsersExtraAttributes { get; private set; }
        public Users2GroupsRepository Users2Groups { get; private set; }
        public Groups2GroupsRepository Groups2Groups { get; private set; }

        /// <summary>
        /// Initialize UsersGroups Model
        /// </summary>
        public ABUsersGroupsModel(bool loadExtCalls)
        {
            Type contextType = typeof(usersgroupsContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
