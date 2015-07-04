#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using AB.UI.GHF;

namespace AB.UsersGroups.Manager
{
    public partial class FormMain : ABUIGHFFormMain
    {
        public FormMain()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinimizeAllForms(this);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllForms(this);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayAbout();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormUsers));
        }

        private void groupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormGroups));
        }
    }
}
