using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        FormDashboard dashboard;
        FormSub1 sub1;
        FormSubManue1 sub2;
        FormAbout about;
        Setting Settings;
        public Form1()
        {
            InitializeComponent();
            mdiProp();
            MenuTransition.Tick += new EventHandler(MenuTransition_Tick);
        }

        bool menuExpand = false;
        bool SidebarExpand = true;

        private void mdiProp()
        {
            this.SetBevel(false);
            Controls.OfType<MdiClient>().FirstOrDefault().BackColor = Color.FromArgb(232, 234, 237);
        }

            private void MenuTransition_Tick(object sender, EventArgs e)
        {
            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 178)
                {
                    MenuTransition.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                menuContainer.Height -= 10;
                if (menuContainer.Height <= 55)
                {
                    MenuTransition.Stop();
                    menuExpand = false;
                }
            }
        }

        private void btuMenu_Click(object sender, EventArgs e)
        {
            MenuTransition.Start();
        }

        private void SidebarTransition_Tick(object sender, EventArgs e)
        {
            if (SidebarExpand)
            {
                Sidebar.Width -= 10;
                if (Sidebar.Width <= 35)
                {
                    SidebarExpand = false;
                    SidebarTransition.Stop();
                    pnDashboard.Width = Sidebar.Width;
                    pnLogout.Width = Sidebar.Width;
                    pnSettings.Width = Sidebar.Width;
                    pnAbout.Width = Sidebar.Width;
                    menuContainer.Width = Sidebar.Width;
                }
            }
            else
            {
                Sidebar.Width += 10;
                if (Sidebar.Width >= 250)
                {
                    SidebarExpand = true;
                    SidebarTransition.Stop();
                    pnDashboard.Width=Sidebar.Width;
                    pnLogout.Width = Sidebar.Width;
                    pnSettings.Width = Sidebar.Width;
                    pnAbout.Width = Sidebar.Width;
                    menuContainer.Width = Sidebar.Width;
                }
            }
        }

        private void btuHam_Click(object sender, EventArgs e)
        {
            SidebarTransition.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(dashboard==null)
            {

                dashboard =new FormDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.MdiParent = this;
                dashboard.Dock = DockStyle.Fill;
                dashboard.Show();


            }
            else
            {
                dashboard.Activate();
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            dashboard=null;
        }

        private void SubMenu1_Click(object sender, EventArgs e)
        {
            if (sub1 == null)
            {
                sub1 = new FormSub1();
                sub1.FormClosed += Sub1_FormClosed;
                sub1.MdiParent = this;
                sub1.Dock = DockStyle.Fill;
                sub1.Show();
            }
            else
            {
                sub1.Activate();
            }
        }
        private void Sub1_FormClosed(object sender, FormClosedEventArgs e)
        {
            sub1=null;
        }

        private void SubMenu2_Click(object sender, EventArgs e)
        {
            if(sub2 == null)
            {
                sub2 = new FormSubManue1();
                sub2.FormClosed += Sub2_FormClosed;
                sub2.MdiParent = this;
                sub2.Dock = DockStyle.Fill;
                sub2.Show();
            }
            else
            {
                sub2.Activate();
            }
        }
        private void Sub2_FormClosed(object sender, FormClosedEventArgs e)
        {
            sub2 = null;
        }

        private void butAbout_Click(object sender, EventArgs e)
        {
            if (about == null)
            {
                about = new FormAbout();
                about.FormClosed += about_FormClosed;
                about.MdiParent = this;
                about.Dock = DockStyle.Fill;
                about.Show();
            }
            else
            {
                about.Activate();
            }
        }
        private void about_FormClosed(object sender, FormClosedEventArgs e)
        {
            about = null;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {

            if (Settings == null)
            {
                Settings = new Setting();
                Settings.FormClosed += Setting_FormClosed;
                Settings.MdiParent = this;
                Settings.Dock = DockStyle.Fill;
                Settings.Show();
            }
            else
            {
                Settings.Activate();
            }
        }
        private void Setting_FormClosed(object sender, FormClosedEventArgs e)
        {
            Settings = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
 