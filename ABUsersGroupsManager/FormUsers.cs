#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AB.UsersGroups.Manager.Objects.View;
using AB.Utils.UI.Helpers;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using System.IO;
using AB.UI.GHF;
using AB.Data.Model.Helpers;

namespace AB.UsersGroups.Manager
{
    public partial class FormUsers : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabExtraattributes = new TabElement();
        private TabElement tabElement_tabUsers2groups = new TabElement();

        private ABUsersGroupsModel usergroupsmodel = new ABUsersGroupsModel(true);

        public FormUsers()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        protected override void InitializeTabElements()
        {
            //set sort on View bindingSource
            vUsersBindingSource.Sort = "username";
            vUsersextraattributesBindingSource.Sort = "key";
            vUsers2groupsBindingSource.Sort = "groupname";

            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));

            //set Main BindingSource
            BindingSourceMain = vUsersBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //tabHome Element
            tabElement_tabHome.TabPageElement = tabPage_tabHome;
            tabElement_tabHome.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabHome_data,
                PanelActions = panel_tabHome_actions,
                PanelUpdates = panel_tabHome_updates,

                BindingSourceList = vUsersBindingSource,
                GetDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_usersBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabHome,
                AfterSaveAction = AfterSaveAction_tabHome,

                IsConcurrencyHelperEnabled = true,
                GetConcurrencyHelperRecord = GetConcurrencyHelperRecord_tabHome,
                
                IsConsistencyCheckOnSaveEnabled = true,
                GetEditValues = GetDataSourceEditValues_tabHome,
                AreEditValuesChanged = AreDataSourceEditValuesChanged_tabHome,
                EditValuesViewerParseFieldValuesFunc = null,
                EditValuesViewerParseFieldNameDict = null,
                
                AddButton = button_tabHome_new,
                UpdateButton = button_tabHome_edit,
                RemoveButton = button_tabHome_delete,
                SaveButton = button_tabHome_save,
                CancelButton = button_tabHome_cancel,

                Add = Add_tabHome,
                Update = Update_tabHome,
                Remove = Remove_tabHome
            };

            //tabExtraattributes
            tabElement_tabExtraattributes.TabPageElement = tabPage_tabExtraattributes;
            tabElement_tabExtraattributes.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabExtraattributes_list,

                PanelData = panel_tabExtraattributes_data,
                PanelActions = panel_tabExtraattributes_actions,
                PanelUpdates = panel_tabExtraattributes_updates,

                BindingSourceList = vUsersextraattributesBindingSource,
                GetDataSourceList = GetDataSourceList_tabExtraattributes,

                BindingSourceEdit = ugp_usersextraattributesBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabExtraattributes,
                AfterSaveAction = AfterSaveAction_tabExtraattributes,

                IsConcurrencyHelperEnabled = true,
                GetConcurrencyHelperRecord = GetConcurrencyHelperRecord_tabExtraattributes,

                IsConsistencyCheckOnSaveEnabled = true,
                GetEditValues = GetDataSourceEditValues_tabExtraattributes,
                AreEditValuesChanged = AreDataSourceEditValuesChanged_tabExtraattributes,
                EditValuesViewerParseFieldValuesFunc = null,
                EditValuesViewerParseFieldNameDict = null,

                AddButton = button_tabExtraattributes_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabExtraattributes_edit,
                RemoveButton = button_tabExtraattributes_delete,
                SaveButton = button_tabExtraattributes_save,
                CancelButton = button_tabExtraattributes_cancel,

                Add = Add_tabExtraattributes,
                Update = Update_tabExtraattributes,
                Remove = Remove_tabExtraattributes
            };

            //tabUsers2groups
            tabElement_tabUsers2groups.TabPageElement = tabPage_tabUsers2groups;
            tabElement_tabUsers2groups.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelData = null,
                PanelActions = panel_tabUsers2groups_actions,
                PanelUpdates = null,

                BindingSourceList = vUsers2groupsBindingSource,
                GetDataSourceList = GetDataSourceList_tabUsers2groups,

                BindingSourceEdit = ugp_users2groupsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabUsers2groups,
                AfterSaveAction = AfterSaveAction_tabUsers2groups,

                IsConcurrencyHelperEnabled = false,

                IsConsistencyCheckOnSaveEnabled = false,

                AddButton = button_tabUsers2groups_add,
                IsAddButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabUsers2groups_remove,

                Add = Add_tabUsers2groups,
                Remove = Remove_tabUsers2groups,
            };
            
            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabExtraattributes);
            TabElements.Add(tabElement_tabUsers2groups);
        }

        private void FormUsers_Load(object sender, EventArgs e)
        {
            ReloadComboboxes();

            ReloadView();
        }

        private object GetDataSource_main()
        {
            IEnumerable<VUsers> vUsers =
                usergroupsmodel.Users.List().Select(
                r => new VUsers
                {
                    users_id = r.users_id,
                    username = r.users_username,
                    displayname = r.users_displayname
                }).ToList();

            return ABDataTableUtils.ToDataTable<VUsers>(vUsers);
        }

        private void ReloadComboboxes()
        {
            //load groups combobox
            comboBox_tabUsers2groups_groups.Items.Clear();
            foreach (ugp_groups a in usergroupsmodel.Groups.List().OrderBy(q => q.groups_name))
            {
                comboBox_tabUsers2groups_groups.Items.Add(new ABComboBoxItem(a.groups_id.ToString(), a.groups_name + " (" + a.groups_id.ToString() + ")"));
            }
            comboBox_tabUsers2groups_groups.SelectedIndex = -1;
        }

        private void vUsersBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            comboBox_tabUsers2groups_groups.SelectedIndex = -1;
        }


        #region filters
        
        private void UnsetFilter()
        {
            IsBindingSourceLoading = true;
            textBox_filter_users_id.Text = "";
            textBox_filter_displayname.Text = "";
            IsBindingSourceLoading = false;
            SetFilter();
        }

        private void SetFilter()
        {
            try
            {
                string filter_s = string.Empty;
                if (textBox_filter_users_id.Text.CompareTo(string.Empty) != 0)
                {
                    try
                    {
                        int users_idf = Convert.ToInt32(textBox_filter_users_id.Text);
                        if (filter_s.CompareTo(string.Empty) != 0)
                            filter_s += " AND ";
                        filter_s +=
                                "users_id = " + users_idf;
                    }
                    catch { }
                }
                if (textBox_filter_displayname.Text.CompareTo(string.Empty) != 0)
                {
                    if (filter_s.CompareTo(string.Empty) != 0)
                        filter_s += " AND ";
                    filter_s +=
                            "displayname LIKE '%" + textBox_filter_displayname.Text + "%'";
                }
                vUsersBindingSource.Filter = filter_s;
            }
            catch { }
        }

        private void textBox_filter_users_id_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void textBox_filter_displayname_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        #endregion


        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, vUsersBindingSource, new string[] { "users_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item, vUsersBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, vUsersBindingSource, new string[] { "users_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item, values);
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_users, ABUsersGroupsModel>(usergroupsmodel.Users, item);
        }

        #endregion


        #region tabExtraattributes

        private object GetDataSourceList_tabExtraattributes()
        {
            object ret = null;

            int users_id = -1;
            if (vUsersBindingSource.Current != null)
            {
                users_id = (((DataRowView)vUsersBindingSource.Current).Row).Field<int>("users_id");
            }

            //load datasource
            IEnumerable<VUsersextraattributes> vUsersextraattributes =
                usergroupsmodel.UsersExtraAttributes.List(
                q => q.users_id == users_id).Select(
                r => new VUsersextraattributes
                {
                    usersextraattributes_id = r.usersextraattributes_id,
                    key = r.usersextraattributes_key,
                    value = r.usersextraattributes_value
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VUsersextraattributes>(vUsersextraattributes);

            return ret;
        }

        private object GetDataSourceEdit_tabExtraattributes()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, vUsersextraattributesBindingSource, new string[] { "usersextraattributes_id" });
        }

        private void AfterSaveAction_tabExtraattributes(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item, vUsersextraattributesBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabExtraattributes(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabExtraattributes()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, vUsersextraattributesBindingSource, new string[] { "usersextraattributes_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabExtraattributes(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item, values);
        }

        private void button_tabExtraattributes_new_Click(object sender, EventArgs e)
        {
            if (vUsersBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabExtraattributes))
                    return;

                if (AddClick(tabElement_tabExtraattributes))
                {
                    int users_id = (((DataRowView)vUsersBindingSource.Current).Row).Field<int>("users_id");
                    ((ugp_usersextraattributes)ugp_usersextraattributesBindingSource.Current).users_id = users_id;
                }
            }
        }

        private void Add_tabExtraattributes(object item)
        {
            ABUIGHFData.Add<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item);
        }

        private void Update_tabExtraattributes(object item)
        {
            ABUIGHFData.Update<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item);
        }

        private void Remove_tabExtraattributes(object item)
        {
            ABUIGHFData.Remove<ugp_usersextraattributes, ABUsersGroupsModel>(usergroupsmodel.UsersExtraAttributes, item);
        }

        #endregion
        

        #region tabUsers2groups

        private object GetDataSourceList_tabUsers2groups()
        {
            object ret = null;

            int users_id = -1;

            if (vUsersBindingSource.Current != null)
            {
                users_id = (((DataRowView)vUsersBindingSource.Current).Row).Field<int>("users_id");
            }

            //load datasource
            IEnumerable<VUsers2groups> vUsers2groups =
                usergroupsmodel.Users2Groups.List(
                q => q.users_id == users_id).Select(
                r => new VUsers2groups
                {
                    users_id = r.users_id,
                    groups_id = r.groups_id,
                    username = usergroupsmodel.Users.List(q => q.users_id == r.users_id).FirstOrDefault().users_username,
                    groupname = usergroupsmodel.Groups.List(q => q.groups_id == r.groups_id).FirstOrDefault().groups_name
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VUsers2groups>(vUsers2groups);

            return ret;
        }

        private object GetDataSourceEdit_tabUsers2groups()
        {
            object ret = ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, vUsers2groupsBindingSource, new string[] { "users_id", "groups_id" });
            if (ret != null)
                ABComboBoxItem.SelectItemById(comboBox_tabUsers2groups_groups, ((ugp_users2groups)ret).groups_id);
            return ret;
        }

        private void AfterSaveAction_tabUsers2groups(object item)
        {
            if (!ABUIGHFData.SetBindingSourcePosition<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item, vUsers2groupsBindingSource))
                BindingSourceList_CurrentChanged(null, null, tabElement_tabUsers2groups);
        }

        private void button_tabUsers2groups_add_Click(object sender, EventArgs e)
        {
            if (vUsersBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabUsers2groups))
                    return;

                AddClick(tabElement_tabUsers2groups);

                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).users_id = (((DataRowView)vUsersBindingSource.Current).Row).Field<int>("users_id");
                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).groups_id = Convert.ToInt32(((ABComboBoxItem)comboBox_tabUsers2groups_groups.SelectedItem).Id);
                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).users2groups_logusername = Program.uighfApplication.UserLogin.LogUsername;

                SaveClick(tabElement_tabUsers2groups);
                ReloadAfterSave(tabElement_tabUsers2groups, (ugp_users2groups)ugp_users2groupsBindingSource.Current);
            }
        }

        private void Add_tabUsers2groups(object item)
        {
            ABUIGHFData.Add<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item);
        }

        private void Remove_tabUsers2groups(object item)
        {
            ABUIGHFData.Remove<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item);
        }

        #endregion
    }
}
