namespace Nhom6_QuanLyKyTucXa
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChangepass = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManagestaff = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManagestudent = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConfirm = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNotification = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPayfeestaff = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLRoom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhanPhong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSupportStudent = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStaff = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStatisticalroom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpinion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSignuproom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRoom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStatusroom = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDiagram = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNews = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.toolStripContainer2 = new System.Windows.Forms.ToolStripContainer();
            this.toolStripContainer3 = new System.Windows.Forms.ToolStripContainer();
            this.toolStripContainer4 = new System.Windows.Forms.ToolStripContainer();
            this.toolStripContainer5 = new System.Windows.Forms.ToolStripContainer();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.toolStripContainer2.SuspendLayout();
            this.toolStripContainer3.ContentPanel.SuspendLayout();
            this.toolStripContainer3.SuspendLayout();
            this.toolStripContainer4.SuspendLayout();
            this.toolStripContainer5.ContentPanel.SuspendLayout();
            this.toolStripContainer5.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSystem,
            this.mnuManage,
            this.mnuStaff,
            this.mnuRoom,
            this.mnuNews});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5);
            this.menuStrip1.Size = new System.Drawing.Size(1498, 64);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // mnuSystem
            // 
            this.mnuSystem.BackColor = System.Drawing.Color.Silver;
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogout,
            this.mnuChangepass});
            this.mnuSystem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuSystem.ForeColor = System.Drawing.Color.Black;
            this.mnuSystem.Image = ((System.Drawing.Image)(resources.GetObject("mnuSystem.Image")));
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Padding = new System.Windows.Forms.Padding(6, 20, 4, 0);
            this.mnuSystem.Size = new System.Drawing.Size(152, 54);
            this.mnuSystem.Text = "Hệ Thống";
            this.mnuSystem.Click += new System.EventHandler(this.hỗTrợSinhViênToolStripMenuItem_Click);
            // 
            // mnuLogout
            // 
            this.mnuLogout.BackColor = System.Drawing.Color.Silver;
            this.mnuLogout.Image = ((System.Drawing.Image)(resources.GetObject("mnuLogout.Image")));
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(254, 38);
            this.mnuLogout.Text = "Đăng xuất";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // mnuChangepass
            // 
            this.mnuChangepass.BackColor = System.Drawing.Color.Silver;
            this.mnuChangepass.Image = ((System.Drawing.Image)(resources.GetObject("mnuChangepass.Image")));
            this.mnuChangepass.Name = "mnuChangepass";
            this.mnuChangepass.Size = new System.Drawing.Size(254, 38);
            this.mnuChangepass.Text = "Đổi mật khẩu";
            this.mnuChangepass.Click += new System.EventHandler(this.mnuChangepass_Click);
            // 
            // mnuManage
            // 
            this.mnuManage.BackColor = System.Drawing.Color.Silver;
            this.mnuManage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuManagestaff,
            this.mnuManagestudent,
            this.mnuQLAccount,
            this.mnuNotification,
            this.mnuPayfeestaff,
            this.mnuQLRoom,
            this.mnuSupportStudent});
            this.mnuManage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuManage.ForeColor = System.Drawing.Color.Black;
            this.mnuManage.Image = ((System.Drawing.Image)(resources.GetObject("mnuManage.Image")));
            this.mnuManage.Name = "mnuManage";
            this.mnuManage.Padding = new System.Windows.Forms.Padding(6, 20, 4, 0);
            this.mnuManage.Size = new System.Drawing.Size(245, 54);
            this.mnuManage.Text = "Danh Mục Quản Lý";
            this.mnuManage.Click += new System.EventHandler(this.mnuManage_Click);
            // 
            // mnuManagestaff
            // 
            this.mnuManagestaff.BackColor = System.Drawing.Color.Silver;
            this.mnuManagestaff.Image = ((System.Drawing.Image)(resources.GetObject("mnuManagestaff.Image")));
            this.mnuManagestaff.Name = "mnuManagestaff";
            this.mnuManagestaff.Size = new System.Drawing.Size(450, 38);
            this.mnuManagestaff.Text = "Quản Lý Nhân Viên";
            this.mnuManagestaff.Click += new System.EventHandler(this.mnuManagestaff_Click);
            // 
            // mnuManagestudent
            // 
            this.mnuManagestudent.BackColor = System.Drawing.Color.Silver;
            this.mnuManagestudent.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuConfirm});
            this.mnuManagestudent.Image = ((System.Drawing.Image)(resources.GetObject("mnuManagestudent.Image")));
            this.mnuManagestudent.Name = "mnuManagestudent";
            this.mnuManagestudent.Size = new System.Drawing.Size(450, 38);
            this.mnuManagestudent.Text = "Quản Lý Sinh Viên";
            this.mnuManagestudent.Click += new System.EventHandler(this.mnuManagestudent_Click);
            // 
            // mnuConfirm
            // 
            this.mnuConfirm.Name = "mnuConfirm";
            this.mnuConfirm.Size = new System.Drawing.Size(275, 38);
            this.mnuConfirm.Text = "Duyệt sinh viên";
            this.mnuConfirm.Click += new System.EventHandler(this.mnuConfirm_Click);
            // 
            // mnuQLAccount
            // 
            this.mnuQLAccount.BackColor = System.Drawing.Color.Silver;
            this.mnuQLAccount.Image = ((System.Drawing.Image)(resources.GetObject("mnuQLAccount.Image")));
            this.mnuQLAccount.Name = "mnuQLAccount";
            this.mnuQLAccount.Size = new System.Drawing.Size(450, 38);
            this.mnuQLAccount.Text = "Quản lý Tài Khoản";
            this.mnuQLAccount.Click += new System.EventHandler(this.mnuQLAccount_Click);
            // 
            // mnuNotification
            // 
            this.mnuNotification.BackColor = System.Drawing.Color.Silver;
            this.mnuNotification.Image = ((System.Drawing.Image)(resources.GetObject("mnuNotification.Image")));
            this.mnuNotification.Name = "mnuNotification";
            this.mnuNotification.Size = new System.Drawing.Size(450, 38);
            this.mnuNotification.Text = "Thông báo ";
            this.mnuNotification.Click += new System.EventHandler(this.mnuNotification_Click);
            // 
            // mnuPayfeestaff
            // 
            this.mnuPayfeestaff.BackColor = System.Drawing.Color.Silver;
            this.mnuPayfeestaff.Image = ((System.Drawing.Image)(resources.GetObject("mnuPayfeestaff.Image")));
            this.mnuPayfeestaff.Name = "mnuPayfeestaff";
            this.mnuPayfeestaff.Size = new System.Drawing.Size(450, 38);
            this.mnuPayfeestaff.Text = "Thanh toán lương cho nhân viên";
            this.mnuPayfeestaff.Click += new System.EventHandler(this.mnuPayfeestaff_Click);
            // 
            // mnuQLRoom
            // 
            this.mnuQLRoom.BackColor = System.Drawing.Color.Silver;
            this.mnuQLRoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPhanPhong});
            this.mnuQLRoom.Image = ((System.Drawing.Image)(resources.GetObject("mnuQLRoom.Image")));
            this.mnuQLRoom.Name = "mnuQLRoom";
            this.mnuQLRoom.Size = new System.Drawing.Size(450, 38);
            this.mnuQLRoom.Text = "Quản Lý Phòng";
            this.mnuQLRoom.Click += new System.EventHandler(this.mnuQLRoom_Click_1);
            // 
            // mnuPhanPhong
            // 
            this.mnuPhanPhong.Name = "mnuPhanPhong";
            this.mnuPhanPhong.Size = new System.Drawing.Size(241, 38);
            this.mnuPhanPhong.Text = "Phân phòng";
            this.mnuPhanPhong.Click += new System.EventHandler(this.mnuPhanPhong_Click);
            // 
            // mnuSupportStudent
            // 
            this.mnuSupportStudent.BackColor = System.Drawing.Color.Silver;
            this.mnuSupportStudent.Image = ((System.Drawing.Image)(resources.GetObject("mnuSupportStudent.Image")));
            this.mnuSupportStudent.Name = "mnuSupportStudent";
            this.mnuSupportStudent.Size = new System.Drawing.Size(450, 38);
            this.mnuSupportStudent.Text = "Hỗ Trợ Sinh Viên";
            this.mnuSupportStudent.Click += new System.EventHandler(this.mnuSupportStudent_Click_1);
            // 
            // mnuStaff
            // 
            this.mnuStaff.BackColor = System.Drawing.Color.Silver;
            this.mnuStaff.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStatisticalroom,
            this.mnuOpinion,
            this.mnuSignuproom});
            this.mnuStaff.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuStaff.ForeColor = System.Drawing.Color.Black;
            this.mnuStaff.Image = ((System.Drawing.Image)(resources.GetObject("mnuStaff.Image")));
            this.mnuStaff.Name = "mnuStaff";
            this.mnuStaff.Padding = new System.Windows.Forms.Padding(6, 20, 4, 0);
            this.mnuStaff.Size = new System.Drawing.Size(269, 54);
            this.mnuStaff.Text = "Danh Mục Nhân Viên";
            // 
            // mnuStatisticalroom
            // 
            this.mnuStatisticalroom.BackColor = System.Drawing.Color.Silver;
            this.mnuStatisticalroom.Image = ((System.Drawing.Image)(resources.GetObject("mnuStatisticalroom.Image")));
            this.mnuStatisticalroom.Name = "mnuStatisticalroom";
            this.mnuStatisticalroom.Size = new System.Drawing.Size(419, 38);
            this.mnuStatisticalroom.Text = "Thống kê phí phòng";
            this.mnuStatisticalroom.Click += new System.EventHandler(this.mnuStatisticFeeRoom_Click);
            // 
            // mnuOpinion
            // 
            this.mnuOpinion.BackColor = System.Drawing.Color.Silver;
            this.mnuOpinion.Image = ((System.Drawing.Image)(resources.GetObject("mnuOpinion.Image")));
            this.mnuOpinion.Name = "mnuOpinion";
            this.mnuOpinion.Size = new System.Drawing.Size(419, 38);
            this.mnuOpinion.Text = "Ý kiến từ sinh viên";
            this.mnuOpinion.Click += new System.EventHandler(this.mnuOpinion_Click);
            // 
            // mnuSignuproom
            // 
            this.mnuSignuproom.BackColor = System.Drawing.Color.Silver;
            this.mnuSignuproom.Image = ((System.Drawing.Image)(resources.GetObject("mnuSignuproom.Image")));
            this.mnuSignuproom.Name = "mnuSignuproom";
            this.mnuSignuproom.Size = new System.Drawing.Size(419, 38);
            this.mnuSignuproom.Text = "Đăng ký phòng cho Sinh Viên";
            this.mnuSignuproom.Click += new System.EventHandler(this.mnuSignuproom_Click);
            // 
            // mnuRoom
            // 
            this.mnuRoom.BackColor = System.Drawing.Color.Silver;
            this.mnuRoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStatusroom,
            this.mnuDiagram});
            this.mnuRoom.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuRoom.Image = ((System.Drawing.Image)(resources.GetObject("mnuRoom.Image")));
            this.mnuRoom.Name = "mnuRoom";
            this.mnuRoom.Size = new System.Drawing.Size(231, 54);
            this.mnuRoom.Text = "Danh Mục Phòng";
            // 
            // mnuStatusroom
            // 
            this.mnuStatusroom.BackColor = System.Drawing.Color.Silver;
            this.mnuStatusroom.Image = ((System.Drawing.Image)(resources.GetObject("mnuStatusroom.Image")));
            this.mnuStatusroom.Name = "mnuStatusroom";
            this.mnuStatusroom.Size = new System.Drawing.Size(297, 38);
            this.mnuStatusroom.Text = "Tình trạng phòng";
            this.mnuStatusroom.Click += new System.EventHandler(this.mnuStatusroom_Click);
            // 
            // mnuDiagram
            // 
            this.mnuDiagram.BackColor = System.Drawing.Color.Silver;
            this.mnuDiagram.Image = ((System.Drawing.Image)(resources.GetObject("mnuDiagram.Image")));
            this.mnuDiagram.Name = "mnuDiagram";
            this.mnuDiagram.Size = new System.Drawing.Size(297, 38);
            this.mnuDiagram.Text = "Sơ đồ phòng";
            this.mnuDiagram.Click += new System.EventHandler(this.mnuDiagram_Click);
            // 
            // mnuNews
            // 
            this.mnuNews.BackColor = System.Drawing.Color.Silver;
            this.mnuNews.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuNews.ForeColor = System.Drawing.Color.Black;
            this.mnuNews.Image = ((System.Drawing.Image)(resources.GetObject("mnuNews.Image")));
            this.mnuNews.Name = "mnuNews";
            this.mnuNews.Padding = new System.Windows.Forms.Padding(6, 20, 4, 0);
            this.mnuNews.Size = new System.Drawing.Size(128, 54);
            this.mnuNews.Text = "Tin Tức";
            this.mnuNews.Click += new System.EventHandler(this.mnuNews_Click);
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(1498, 747);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.Size = new System.Drawing.Size(1498, 772);
            this.toolStripContainer1.TabIndex = 3;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer2
            // 
            // 
            // toolStripContainer2.ContentPanel
            // 
            this.toolStripContainer2.ContentPanel.Size = new System.Drawing.Size(1498, 747);
            this.toolStripContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer2.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer2.Name = "toolStripContainer2";
            this.toolStripContainer2.Size = new System.Drawing.Size(1498, 772);
            this.toolStripContainer2.TabIndex = 4;
            this.toolStripContainer2.Text = "toolStripContainer2";
            // 
            // toolStripContainer3
            // 
            // 
            // toolStripContainer3.ContentPanel
            // 
            this.toolStripContainer3.ContentPanel.AutoScroll = true;
            this.toolStripContainer3.ContentPanel.Controls.Add(this.toolStripContainer2);
            this.toolStripContainer3.ContentPanel.Controls.Add(this.toolStripContainer1);
            this.toolStripContainer3.ContentPanel.Size = new System.Drawing.Size(1498, 772);
            this.toolStripContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer3.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer3.Name = "toolStripContainer3";
            this.toolStripContainer3.Size = new System.Drawing.Size(1498, 797);
            this.toolStripContainer3.TabIndex = 6;
            this.toolStripContainer3.Text = "toolStripContainer3";
            // 
            // toolStripContainer4
            // 
            // 
            // toolStripContainer4.ContentPanel
            // 
            this.toolStripContainer4.ContentPanel.Size = new System.Drawing.Size(256, 342);
            this.toolStripContainer4.Location = new System.Drawing.Point(8, 25);
            this.toolStripContainer4.Name = "toolStripContainer4";
            this.toolStripContainer4.Size = new System.Drawing.Size(256, 367);
            this.toolStripContainer4.TabIndex = 7;
            this.toolStripContainer4.Text = "toolStripContainer4";
            // 
            // toolStripContainer5
            // 
            // 
            // toolStripContainer5.ContentPanel
            // 
            this.toolStripContainer5.ContentPanel.Controls.Add(this.pictureBox1);
            this.toolStripContainer5.ContentPanel.Size = new System.Drawing.Size(1498, 733);
            this.toolStripContainer5.ContentPanel.Load += new System.EventHandler(this.toolStripContainer5_ContentPanel_Load);
            this.toolStripContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer5.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer5.Name = "toolStripContainer5";
            this.toolStripContainer5.Size = new System.Drawing.Size(1498, 797);
            this.toolStripContainer5.TabIndex = 8;
            this.toolStripContainer5.Text = "toolStripContainer5";
            // 
            // toolStripContainer5.TopToolStripPanel
            // 
            this.toolStripContainer5.TopToolStripPanel.Controls.Add(this.menuStrip1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1498, 727);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1498, 797);
            this.Controls.Add(this.toolStripContainer5);
            this.Controls.Add(this.toolStripContainer4);
            this.Controls.Add(this.toolStripContainer3);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Ký Túc Xá";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.toolStripContainer2.ResumeLayout(false);
            this.toolStripContainer2.PerformLayout();
            this.toolStripContainer3.ContentPanel.ResumeLayout(false);
            this.toolStripContainer3.ResumeLayout(false);
            this.toolStripContainer3.PerformLayout();
            this.toolStripContainer4.ResumeLayout(false);
            this.toolStripContainer4.PerformLayout();
            this.toolStripContainer5.ContentPanel.ResumeLayout(false);
            this.toolStripContainer5.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer5.ResumeLayout(false);
            this.toolStripContainer5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuManage;
        private System.Windows.Forms.ToolStripMenuItem mnuManagestaff;
        private System.Windows.Forms.ToolStripMenuItem mnuQLAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuStaff;
        private System.Windows.Forms.ToolStripMenuItem mnuNews;
        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.ToolStripContainer toolStripContainer2;
        private System.Windows.Forms.ToolStripContainer toolStripContainer3;
        private System.Windows.Forms.ToolStripMenuItem mnuManagestudent;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuChangepass;
        private System.Windows.Forms.ToolStripMenuItem mnuStatisticalroom;
        private System.Windows.Forms.ToolStripContainer toolStripContainer4;
        private System.Windows.Forms.ToolStripContainer toolStripContainer5;
        private System.Windows.Forms.ToolStripMenuItem mnuNotification;
        private System.Windows.Forms.ToolStripMenuItem mnuRoom;
        private System.Windows.Forms.ToolStripMenuItem mnuStatusroom;
        private System.Windows.Forms.ToolStripMenuItem mnuDiagram;
        private System.Windows.Forms.ToolStripMenuItem mnuPayfeestaff;
        private System.Windows.Forms.ToolStripMenuItem mnuConfirm;
        private System.Windows.Forms.ToolStripMenuItem mnuQLRoom;
        private System.Windows.Forms.ToolStripMenuItem mnuPhanPhong;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem mnuOpinion;
        private System.Windows.Forms.ToolStripMenuItem mnuSignuproom;
        private System.Windows.Forms.ToolStripMenuItem mnuSupportStudent;
    }
}