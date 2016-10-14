#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model.Helpers;
using AB.UI.GHF;
using AB.UsersGroups.Manager.Objects.View;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using AB.Utils.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Zuby.ADGV;

namespace AB.UsersGroups.Manager
{
    public partial class FormGroups : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabGroups2groups = new TabElement();
        private TabElement tabElement_tabUsers2groups = new TabElement();
        private TabElement tabElement_tabGroups2groups2 = new TabElement();

        private ABUsersGroupsModel usergroupsmodel = new ABUsersGroupsModel(true);

        public FormGroups()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        protected override void InitializeTabElements()
        {
            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(AdvancedDataGridView));

            //set Main BindingSource
            BindingSourceMain = vGroupsBindingSource;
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

                ParentBindingSourceList = vGroupsBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_groupsBindingSource,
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

            //tabGroups2groups
            tabElement_tabGroups2groups.TabPageElement = tabPage_tabGroups2groups;
            tabElement_tabGroups2groups.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelData = null,
                PanelActions = panel_tabGroups2groups_actions,
                PanelUpdates = null,

                BindingSourceList = vGroups2groupsBindingSource,
                GetDataSourceList = GetDataSourceList_tabGroups2groups,

                BindingSourceEdit = ugp_groups2groupsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabGroups2groups,
                AfterSaveAction = AfterSaveAction_tabGroups2groups,

                IsConcurrencyHelperEnabled = false,

                IsConsistencyCheckOnSaveEnabled = false,

                AddButton = button_tabGroups2groups_add,
                IsAddButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabGroups2groups_remove,

                Add = Add_tabGroups2groups,
                Remove = Remove_tabGroups2groups,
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

            //tabGroups2groups2
            tabElement_tabGroups2groups2.TabPageElement = tabPage_tabGroups2groups2;
            tabElement_tabGroups2groups2.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelData = null,
                PanelActions = null,
                PanelUpdates = null,

                BindingSourceList = vGroups2groups2BindingSource,
                GetDataSourceList = GetDataSourceList_tabGroups2groups2,

                IsConcurrencyHelperEnabled = false,

                BindingSourceEdit = ugp_users2groupsBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabUsers2groups,
            };

            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabGroups2groups);
            TabElements.Add(tabElement_tabUsers2groups);
            TabElements.Add(tabElement_tabGroups2groups2);
        }

        private void FormGroups_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            IsBindingSourceLoading = false;

            ReloadComboboxes();

            ReloadView();
        }

        private object GetDataSource_main()
        {
            //set sub sort
            IsBindingSourceLoading = true;
            advancedDataGridView_tabGroups2groups_main.CleanFilterAndSort();
            advancedDataGridView_tabGroups2groups_main.SortASC(advancedDataGridView_tabGroups2groups_main.Columns[1]);
            advancedDataGridView_tabUsers2groups_main.CleanFilterAndSort();
            advancedDataGridView_tabUsers2groups_main.SortASC(advancedDataGridView_tabUsers2groups_main.Columns[1]);
            advancedDataGridView_tabGroups2groups2_main.CleanFilterAndSort();
            advancedDataGridView_tabGroups2groups2_main.SortASC(advancedDataGridView_tabGroups2groups2_main.Columns[1]);
            IsBindingSourceLoading = false;

            IEnumerable<VGroups> vGroups =
                usergroupsmodel.Groups.List().Select(
                r => new VGroups
                {
                    groups_id = r.groups_id,
                    name = r.groups_name,
                }).ToList();

            return ABDataTableUtils.ToDataTable<VGroups>(vGroups);
        }

        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vGroupsBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vGroupsBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void ReloadComboboxes()
        {
            //load groups combobox
            comboBox_tabUsers2groups_groupsmove.DataSource = usergroupsmodel.Groups.List().Select(r => new { name = r.groups_name + " (" + r.groups_id.ToString() + ")", r.groups_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabUsers2groups_groupsmove.DisplayMember = "name";
            comboBox_tabUsers2groups_groupsmove.ValueMember = "groups_id";
            comboBox_tabUsers2groups_groupsmove.SelectedIndex = -1;

            comboBox_tabGroups2groups_groups.DataSource = usergroupsmodel.Groups.List().Select(r => new { name = r.groups_name + " (" + r.groups_id.ToString() + ")", r.groups_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabGroups2groups_groups.DisplayMember = "name";
            comboBox_tabGroups2groups_groups.ValueMember = "groups_id";
            comboBox_tabGroups2groups_groups.SelectedIndex = -1;

            //load users combobox
            comboBox_tabUsers2groups_users.DataSource = usergroupsmodel.Users.List().Select(r => new { name = r.users_username + " (" + r.users_id.ToString() + ")", r.users_id }).OrderBy(r => r.name).ToArray();
            comboBox_tabUsers2groups_users.DisplayMember = "name";
            comboBox_tabUsers2groups_users.ValueMember = "users_id";
            comboBox_tabUsers2groups_users.SelectedIndex = -1;
        }

        private void button_filters_reload_Click(object sender, EventArgs e)
        {
            ReloadView();
        }

        private void vGroupsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (IsBindingSourceLoading)
                return;

            comboBox_tabUsers2groups_groupsmove.SelectedIndex = -1;
            comboBox_tabGroups2groups_groups.SelectedIndex = -1;
            comboBox_tabUsers2groups_users.SelectedIndex = -1;
        }

        private void UnsetFilter()
        {
            IsBindingSourceLoading = true;
            textBox_filter_name.Text = "";
            IsBindingSourceLoading = false;
            SetFilter();
        }

        private void SetFilter()
        {
            try
            {
                string filter_s = string.Empty;
                if (textBox_filter_name.Text.CompareTo(string.Empty) != 0)
                {
                    if (filter_s.CompareTo(string.Empty) != 0)
                        filter_s += " AND ";
                    filter_s +=
                            "name LIKE '%" + textBox_filter_name.Text + "%'";
                }
                vGroupsBindingSource.Filter = filter_s;
            }
            catch { }
        }

        private void textBox_filter_name_TextChanged(object sender, EventArgs e)
        {
            SetFilter();
        }


        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, vGroupsBindingSource, new string[] { "groups_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item, vGroupsBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, vGroupsBindingSource, new string[] { "groups_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item, values);
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item);

            ReloadComboboxes();
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item);

            ReloadComboboxes();
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_groups, ABUsersGroupsModel>(usergroupsmodel.Groups, item);

            ReloadComboboxes();
        }

        #endregion


        #region tabGroups2groups

        private void advancedDataGridView_tabGroups2groups_main_FilterStringChanged(object sender, EventArgs e)
        {
            vGroups2groupsBindingSource.Filter = advancedDataGridView_tabGroups2groups_main.FilterString;
        }

        private void advancedDataGridView_tabGroups2groups_main_SortStringChanged(object sender, EventArgs e)
        {
            vGroups2groupsBindingSource.Sort = advancedDataGridView_tabGroups2groups_main.SortString;
        }

        private object GetDataSourceList_tabGroups2groups()
        {
            object ret = null;

            int groups_id = -1;

            if (vGroupsBindingSource.Current != null)
            {
                groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
            }

            //load datasource
            IEnumerable<VGroups2groups> vGroups2groups =
                usergroupsmodel.Groups2Groups.List(
                q => q.groups_id == groups_id).Select(
                r => new VGroups2groups
                {
                    groups_id = r.groups_id,
                    groups_id_members = r.groups_id_members,
                    groupname = usergroupsmodel.Groups.FirstOrDefault(q => q.groups_id == r.groups_id_members).groups_name
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VGroups2groups>(vGroups2groups);

            return ret;
        }

        private object GetDataSourceEdit_tabGroups2groups()
        {
            object ret = ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_groups2groups, ABUsersGroupsModel>(usergroupsmodel.Groups2Groups, vGroups2groupsBindingSource, new string[] { "groups_id", "groups_id_members" });
            if (ret != null)
                comboBox_tabGroups2groups_groups.SelectedValue = ((ugp_groups2groups)ret).groups_id_members;
            return ret;
        }

        private void AfterSaveAction_tabGroups2groups(object item)
        {
            if (!ABUIGHFData.SetBindingSourcePosition<ugp_groups2groups, ABUsersGroupsModel>(usergroupsmodel.Groups2Groups, item, vGroups2groupsBindingSource))
                BindingSourceList_CurrentChanged(null, null, tabElement_tabGroups2groups);
        }

        private void button_tabGroups2groups_add_Click(object sender, EventArgs e)
        {
            if (vGroupsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabGroups2groups))
                    return;

                AddClick(tabElement_tabGroups2groups);

                ((ugp_groups2groups)ugp_groups2groupsBindingSource.Current).groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
                ((ugp_groups2groups)ugp_groups2groupsBindingSource.Current).groups_id_members = Convert.ToInt32(comboBox_tabGroups2groups_groups.SelectedValue);
                ((ugp_groups2groups)ugp_groups2groupsBindingSource.Current).groups2groups_logusername = Program.uighfApplication.UserLogin.LogUsername;

                SaveClick(tabElement_tabGroups2groups);
                ReloadAfterSave(tabElement_tabGroups2groups, (ugp_groups2groups)ugp_groups2groupsBindingSource.Current);
            }
        }

        private void Add_tabGroups2groups(object item)
        {
            ABUIGHFData.Add<ugp_groups2groups, ABUsersGroupsModel>(usergroupsmodel.Groups2Groups, item);
        }

        private void Remove_tabGroups2groups(object item)
        {
            ABUIGHFData.Remove<ugp_groups2groups, ABUsersGroupsModel>(usergroupsmodel.Groups2Groups, item);
        }

        private void comboBox_tabUsers2groups_groupsmove_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBoxHelper.AutoCompleteOnKeyPress((ComboBox)sender, e);
        }

        #endregion


        #region tabUsers2groups

        private void advancedDataGridView_tabUsers2groups_main_FilterStringChanged(object sender, EventArgs e)
        {
            vUsers2groupsBindingSource.Filter = advancedDataGridView_tabUsers2groups_main.FilterString;
        }

        private void advancedDataGridView_tabUsers2groups_main_SortStringChanged(object sender, EventArgs e)
        {
            vUsers2groupsBindingSource.Sort = advancedDataGridView_tabUsers2groups_main.SortString;
        }

        private object GetDataSourceList_tabUsers2groups()
        {
            object ret = null;

            int groups_id = -1;

            if (vGroupsBindingSource.Current != null)
            {
                groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
            }

            //load datasource
            IEnumerable<VUsers2groups> vUsers2groups =
                usergroupsmodel.Users2Groups.List(
                q => q.groups_id == groups_id).Select(
                r => new VUsers2groups
                {
                    users_id = r.users_id,
                    groups_id = r.groups_id,
                    username = usergroupsmodel.Users.FirstOrDefault(q => q.users_id == r.users_id).users_username,
                    groupname = usergroupsmodel.Groups.FirstOrDefault(q => q.groups_id == r.groups_id).groups_name,
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VUsers2groups>(vUsers2groups);

            return ret;
        }

        private object GetDataSourceEdit_tabUsers2groups()
        {
            object ret = ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, vUsers2groupsBindingSource, new string[] { "users_id", "groups_id" });
            if (ret != null)
                comboBox_tabUsers2groups_users.SelectedValue = ((ugp_users2groups)ret).users_id;
            return ret;
        }

        private void AfterSaveAction_tabUsers2groups(object item)
        {
            if (!ABUIGHFData.SetBindingSourcePosition<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item, vUsers2groupsBindingSource))
                BindingSourceList_CurrentChanged(null, null, tabElement_tabUsers2groups);
        }

        private void button_tabUsers2groups_add_Click(object sender, EventArgs e)
        {
            if (vGroupsBindingSource.Current != null)
            {
                if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabUsers2groups))
                    return;

                AddClick(tabElement_tabUsers2groups);

                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).users_id = Convert.ToInt32(comboBox_tabUsers2groups_users.SelectedValue);
                ((ugp_users2groups)ugp_users2groupsBindingSource.Current).users2groups_logusername = Program.uighfApplication.UserLogin.LogUsername;

                SaveClick(tabElement_tabUsers2groups);
                ReloadAfterSave(tabElement_tabUsers2groups, (ugp_users2groups)ugp_users2groupsBindingSource.Current);
            }
        }

        private void button_tabUsers2groups_move_Click(object sender, EventArgs e)
        {
            int groups_id = -1;
            if (vGroupsBindingSource.Current != null)
            {
                groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
            }

            int users_id = -1;
            if (comboBox_tabUsers2groups_users.SelectedIndex != -1)
            {
                users_id = Convert.ToInt32(comboBox_tabUsers2groups_users.SelectedValue);
            }

            if (groups_id != -1 && users_id != -1)
            {
                int groupsmove_id = Convert.ToInt32(comboBox_tabUsers2groups_groupsmove.SelectedValue);

                ugp_users2groups item = usergroupsmodel.Users2Groups.FirstOrDefault(r => r.groups_id == groups_id && r.users_id == users_id);

                if (item != null && groupsmove_id != groups_id)
                {
                    if (MessageBox.Show("Do you really want to move this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        bool moved = false;
                        if (!usergroupsmodel.Users2Groups.Any(r => r.groups_id == groupsmove_id && r.users_id == users_id))
                        {
                            //add current item
                            ugp_users2groups item2 = new ugp_users2groups();
                            item2.users_id = users_id;
                            item2.groups_id = groupsmove_id;
                            item2.users2groups_logusername = Program.uighfApplication.UserLogin.LogUsername;

                            if (usergroupsmodel.Users2Groups.CanAdd(item2))
                            {
                                usergroupsmodel.Users2Groups.Add(item2);
                                moved = true;
                            }
                        }

                        if (moved)
                        {
                            //remove current item
                            if (usergroupsmodel.Users2Groups.CanRemove(item))
                                usergroupsmodel.Users2Groups.Remove(item);
                        }

                        comboBox_tabUsers2groups_groupsmove.SelectedIndex = -1;

                        ReloadAfterSave(tabElement_tabUsers2groups, null);
                    }
                }
            }
        }

        private void button_tabUsers2groups_moveall_Click(object sender, EventArgs e)
        {
            int groups_id = -1;
            if (vGroupsBindingSource.Current != null)
            {
                groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
            }

            int users_id = -1;
            if (comboBox_tabUsers2groups_users.SelectedIndex != -1)
            {
                users_id = Convert.ToInt32(comboBox_tabUsers2groups_users.SelectedValue);
            }

            if (groups_id != -1 && users_id != -1)
            {
                int groupsmove_id = Convert.ToInt32(comboBox_tabUsers2groups_groupsmove.SelectedValue);

                if (groupsmove_id != -1 && groupsmove_id != groups_id)
                {
                    if (MessageBox.Show("Do you really want to move this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        foreach (ugp_users2groups u in usergroupsmodel.Users2Groups.List(r => r.groups_id == groups_id).ToList())
                        {
                            if (!usergroupsmodel.Users2Groups.Any(r => r.groups_id == groupsmove_id && r.users_id == u.users_id))
                            {
                                //add current item
                                ugp_users2groups item2 = new ugp_users2groups();
                                item2.users_id = u.users_id;
                                item2.groups_id = groupsmove_id;
                                item2.users2groups_logusername = u.users2groups_logusername;

                                if (usergroupsmodel.Users2Groups.CanAdd(item2))
                                    usergroupsmodel.Users2Groups.Add(item2);
                            }

                            //remove current item
                            ugp_users2groups item = usergroupsmodel.Users2Groups.FirstOrDefault(r => r.groups_id == groups_id && r.users_id == u.users_id);
                            if (item != null)
                            {
                                if (usergroupsmodel.Users2Groups.CanRemove(item))
                                    usergroupsmodel.Users2Groups.Remove(item);
                            }
                        }

                        comboBox_tabUsers2groups_groupsmove.SelectedIndex = -1;

                        ReloadAfterSave(tabElement_tabUsers2groups, null);
                    }
                }
            }
        }

        private void Add_tabUsers2groups(object item)
        {
            ABUIGHFData.Add<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item);
        }

        private void comboBox_tabUsers2groups_users_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBoxHelper.AutoCompleteOnKeyPress((ComboBox)sender, e);
        }

        private void Remove_tabUsers2groups(object item)
        {
            ABUIGHFData.Remove<ugp_users2groups, ABUsersGroupsModel>(usergroupsmodel.Users2Groups, item);
        }

        #endregion


        #region tabGroups2groups2

        private void advancedDataGridView_tabGroups2groups2_main_FilterStringChanged(object sender, EventArgs e)
        {
            vGroups2groups2BindingSource.Filter = advancedDataGridView_tabGroups2groups2_main.FilterString;
        }

        private void advancedDataGridView_tabGroups2groups2_main_SortStringChanged(object sender, EventArgs e)
        {
            vGroups2groups2BindingSource.Sort = advancedDataGridView_tabGroups2groups2_main.SortString;
        }

        private object GetDataSourceList_tabGroups2groups2()
        {
            object ret = null;

            int groups_id = -1;

            if (vGroupsBindingSource.Current != null)
            {
                groups_id = (((DataRowView)vGroupsBindingSource.Current).Row).Field<int>("groups_id");
            }

            //load datasource
            IEnumerable<VGroups2groups> vGroups2groups =
                usergroupsmodel.Groups2Groups.List(
                q => q.groups_id_members == groups_id).Select(
                r => new VGroups2groups
                {
                    groups_id = r.groups_id,
                    groups_id_members = r.groups_id_members,
                    groupname = usergroupsmodel.Groups.FirstOrDefault(q => q.groups_id == r.groups_id).groups_name
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VGroups2groups>(vGroups2groups);

            return ret;
        }

        private void comboBox_tabGroups2groups_groups_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBoxHelper.AutoCompleteOnKeyPress((ComboBox)sender, e);
        }

        #endregion

    }
}
