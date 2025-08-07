namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.nightControlBox1 = new ReaLTaiizor.Controls.NightControlBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btuHam = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnDashboard = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.pnSettings = new System.Windows.Forms.Panel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.pnAbout = new System.Windows.Forms.Panel();
            this.butAbout = new System.Windows.Forms.Button();
            this.menuContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btuMenu = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.SubMenu1 = new System.Windows.Forms.Button();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.SubMenu2 = new System.Windows.Forms.Button();
            this.pnLogout = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.MenuTransition = new System.Windows.Forms.Timer(this.components);
            this.SidebarTransition = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.btuHam)).BeginInit();
            this.panel1.SuspendLayout();
            this.Sidebar.SuspendLayout();
            this.pnDashboard.SuspendLayout();
            this.pnSettings.SuspendLayout();
            this.pnAbout.SuspendLayout();
            this.menuContainer.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel3.SuspendLayout();
            this.flowLayoutPanel3.SuspendLayout();
            this.panel8.SuspendLayout();
            this.pnLogout.SuspendLayout();
            this.SuspendLayout();
            // 
            // nightControlBox1
            // 
            this.nightControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nightControlBox1.BackColor = System.Drawing.Color.Transparent;
            this.nightControlBox1.CloseHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.nightControlBox1.CloseHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nightControlBox1.DefaultLocation = true;
            this.nightControlBox1.DisableMaximizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.nightControlBox1.DisableMinimizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.nightControlBox1.EnableCloseColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.EnableMaximizeButton = true;
            this.nightControlBox1.EnableMaximizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.EnableMinimizeButton = true;
            this.nightControlBox1.EnableMinimizeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.nightControlBox1.Location = new System.Drawing.Point(767, 0);
            this.nightControlBox1.MaximizeHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.nightControlBox1.MaximizeHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.MinimizeHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.nightControlBox1.MinimizeHoverForeColor = System.Drawing.Color.White;
            this.nightControlBox1.Name = "nightControlBox1";
            this.nightControlBox1.Size = new System.Drawing.Size(139, 31);
            this.nightControlBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "CODING IDEAS";
            // 
            // btuHam
            // 
            this.btuHam.Image = ((System.Drawing.Image)(resources.GetObject("btuHam.Image")));
            this.btuHam.Location = new System.Drawing.Point(10, 1);
            this.btuHam.Name = "btuHam";
            this.btuHam.Size = new System.Drawing.Size(44, 31);
            this.btuHam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btuHam.TabIndex = 1;
            this.btuHam.TabStop = false;
            this.btuHam.Click += new System.EventHandler(this.btuHam_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nightControlBox1);
            this.panel1.Controls.Add(this.btuHam);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(906, 32);
            this.panel1.TabIndex = 1;
            // 
            // Sidebar
            // 
            this.Sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.Sidebar.Controls.Add(this.pnDashboard);
            this.Sidebar.Controls.Add(this.menuContainer);
            this.Sidebar.Controls.Add(this.pnSettings);
            this.Sidebar.Controls.Add(this.pnAbout);
            this.Sidebar.Controls.Add(this.pnLogout);
            this.Sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.Sidebar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.Sidebar.Location = new System.Drawing.Point(0, 32);
            this.Sidebar.Name = "Sidebar";
            this.Sidebar.Size = new System.Drawing.Size(250, 647);
            this.Sidebar.TabIndex = 2;
            // 
            // pnDashboard
            // 
            this.pnDashboard.Controls.Add(this.button1);
            this.pnDashboard.Location = new System.Drawing.Point(3, 3);
            this.pnDashboard.Name = "pnDashboard";
            this.pnDashboard.Size = new System.Drawing.Size(247, 56);
            this.pnDashboard.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(29)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(-5, -15);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(282, 81);
            this.button1.TabIndex = 3;
            this.button1.Text = "       Dashboard";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnSettings
            // 
            this.pnSettings.Controls.Add(this.btnSettings);
            this.pnSettings.Location = new System.Drawing.Point(3, 122);
            this.pnSettings.Name = "pnSettings";
            this.pnSettings.Size = new System.Drawing.Size(255, 55);
            this.pnSettings.TabIndex = 7;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(29)))));
            this.btnSettings.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = ((System.Drawing.Image)(resources.GetObject("btnSettings.Image")));
            this.btnSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.Location = new System.Drawing.Point(-5, -13);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(301, 84);
            this.btnSettings.TabIndex = 3;
            this.btnSettings.Text = "       Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // pnAbout
            // 
            this.pnAbout.Controls.Add(this.butAbout);
            this.pnAbout.Location = new System.Drawing.Point(3, 183);
            this.pnAbout.Name = "pnAbout";
            this.pnAbout.Size = new System.Drawing.Size(255, 55);
            this.pnAbout.TabIndex = 6;
            // 
            // butAbout
            // 
            this.butAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(29)))));
            this.butAbout.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAbout.ForeColor = System.Drawing.Color.White;
            this.butAbout.Image = ((System.Drawing.Image)(resources.GetObject("butAbout.Image")));
            this.butAbout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.butAbout.Location = new System.Drawing.Point(-5, -13);
            this.butAbout.Name = "butAbout";
            this.butAbout.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.butAbout.Size = new System.Drawing.Size(301, 84);
            this.butAbout.TabIndex = 3;
            this.butAbout.Text = "       About";
            this.butAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.butAbout.UseVisualStyleBackColor = false;
            this.butAbout.Click += new System.EventHandler(this.butAbout_Click);
            // 
            // menuContainer
            // 
            this.menuContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.menuContainer.Controls.Add(this.panel7);
            this.menuContainer.Controls.Add(this.panel3);
            this.menuContainer.Controls.Add(this.flowLayoutPanel3);
            this.menuContainer.Location = new System.Drawing.Point(0, 64);
            this.menuContainer.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.menuContainer.Name = "menuContainer";
            this.menuContainer.Size = new System.Drawing.Size(255, 55);
            this.menuContainer.TabIndex = 7;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btuMenu);
            this.panel7.Location = new System.Drawing.Point(3, 3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(255, 55);
            this.panel7.TabIndex = 6;
            // 
            // btuMenu
            // 
            this.btuMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(29)))));
            this.btuMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btuMenu.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btuMenu.ForeColor = System.Drawing.Color.White;
            this.btuMenu.Image = ((System.Drawing.Image)(resources.GetObject("btuMenu.Image")));
            this.btuMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btuMenu.Location = new System.Drawing.Point(-2, -14);
            this.btuMenu.Margin = new System.Windows.Forms.Padding(0);
            this.btuMenu.Name = "btuMenu";
            this.btuMenu.Size = new System.Drawing.Size(301, 85);
            this.btuMenu.TabIndex = 3;
            this.btuMenu.Text = "      Menu";
            this.btuMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btuMenu.UseVisualStyleBackColor = false;
            this.btuMenu.Click += new System.EventHandler(this.btuMenu_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.SubMenu1);
            this.panel3.Location = new System.Drawing.Point(3, 64);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(255, 55);
            this.panel3.TabIndex = 5;
            // 
            // SubMenu1
            // 
            this.SubMenu1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.SubMenu1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubMenu1.ForeColor = System.Drawing.Color.White;
            this.SubMenu1.Image = ((System.Drawing.Image)(resources.GetObject("SubMenu1.Image")));
            this.SubMenu1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubMenu1.Location = new System.Drawing.Point(-4, -12);
            this.SubMenu1.Name = "SubMenu1";
            this.SubMenu1.Size = new System.Drawing.Size(301, 84);
            this.SubMenu1.TabIndex = 3;
            this.SubMenu1.Text = "       Sub Menu1";
            this.SubMenu1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubMenu1.UseVisualStyleBackColor = false;
            this.SubMenu1.Click += new System.EventHandler(this.SubMenu1_Click);
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.flowLayoutPanel3.Controls.Add(this.panel8);
            this.flowLayoutPanel3.Location = new System.Drawing.Point(3, 125);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(255, 250);
            this.flowLayoutPanel3.TabIndex = 8;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.SubMenu2);
            this.panel8.Location = new System.Drawing.Point(3, 3);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(255, 55);
            this.panel8.TabIndex = 6;
            // 
            // SubMenu2
            // 
            this.SubMenu2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.SubMenu2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubMenu2.ForeColor = System.Drawing.Color.White;
            this.SubMenu2.Image = ((System.Drawing.Image)(resources.GetObject("SubMenu2.Image")));
            this.SubMenu2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubMenu2.Location = new System.Drawing.Point(-4, -13);
            this.SubMenu2.Name = "SubMenu2";
            this.SubMenu2.Size = new System.Drawing.Size(301, 84);
            this.SubMenu2.TabIndex = 3;
            this.SubMenu2.Text = "       Sub Menu 2";
            this.SubMenu2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubMenu2.UseVisualStyleBackColor = false;
            this.SubMenu2.Click += new System.EventHandler(this.SubMenu2_Click);
            // 
            // pnLogout
            // 
            this.pnLogout.Controls.Add(this.btnLogout);
            this.pnLogout.Location = new System.Drawing.Point(3, 244);
            this.pnLogout.Name = "pnLogout";
            this.pnLogout.Size = new System.Drawing.Size(255, 55);
            this.pnLogout.TabIndex = 6;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(29)))));
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new System.Drawing.Point(-5, -13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(301, 84);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "       Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // MenuTransition
            // 
            this.MenuTransition.Interval = 10;
            // 
            // SidebarTransition
            // 
            this.SidebarTransition.Interval = 10;
            this.SidebarTransition.Tick += new System.EventHandler(this.SidebarTransition_Tick);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(906, 679);
            this.Controls.Add(this.Sidebar);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btuHam)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.Sidebar.ResumeLayout(false);
            this.pnDashboard.ResumeLayout(false);
            this.pnSettings.ResumeLayout(false);
            this.pnAbout.ResumeLayout(false);
            this.menuContainer.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.flowLayoutPanel3.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.pnLogout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.NightControlBox nightControlBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox btuHam;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel Sidebar;
        private System.Windows.Forms.Panel pnDashboard;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnAbout;
        private System.Windows.Forms.Button butAbout;
        private System.Windows.Forms.Panel pnLogout;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnSettings;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Timer MenuTransition;
        private System.Windows.Forms.Timer SidebarTransition;
        private System.Windows.Forms.FlowLayoutPanel menuContainer;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btuMenu;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button SubMenu1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button SubMenu2;
    }
}

