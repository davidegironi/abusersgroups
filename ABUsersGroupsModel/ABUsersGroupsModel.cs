#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using AB.Data.Model;
using AB.UsersGroups.Model.Entity;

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
            Type contextType = typeof(usersgroupsEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
