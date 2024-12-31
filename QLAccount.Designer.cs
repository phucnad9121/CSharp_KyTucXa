namespace Nhom6_QuanLyKyTucXa
{
    partial class QLAccount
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
            this.dgvAccount = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.lblNguoidungid = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblLoainguoidung = new System.Windows.Forms.Label();
            this.txtNguoidungid = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtLoainguoidung = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.txtTaikhoanid = new System.Windows.Forms.TextBox();
            this.lbltaikhoanid = new System.Windows.Forms.Label();
            this.btnThongKe = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccount)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAccount
            // 
            this.dgvAccount.AllowUserToAddRows = false;
            this.dgvAccount.AllowUserToDeleteRows = false;
            this.dgvAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccount.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dgvAccount.Location = new System.Drawing.Point(106, 348);
            this.dgvAccount.Name = "dgvAccount";
            this.dgvAccount.ReadOnly = true;
            this.dgvAccount.RowHeadersWidth = 62;
            this.dgvAccount.RowTemplate.Height = 28;
            this.dgvAccount.Size = new System.Drawing.Size(1308, 350);
            this.dgvAccount.TabIndex = 0;
            this.dgvAccount.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAccount_CellContentClick);
            this.dgvAccount.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAccount_CellMouseClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "taikhoan_id";
            this.Column1.HeaderText = "taikhoan_id";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 250;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "nguoi_dung_id";
            this.Column2.HeaderText = "nguoi_dung_id";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 300;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "loai_nguoi_dung";
            this.Column3.HeaderText = "loai_nguoi_dung";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 200;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "username";
            this.Column4.HeaderText = "username";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 250;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "password";
            this.Column5.HeaderText = "password";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 200;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(106, 283);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(176, 43);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "Thêm người dùng";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(1238, 283);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(176, 43);
            this.btnHuy.TabIndex = 2;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnGhi
            // 
            this.btnGhi.Location = new System.Drawing.Point(897, 283);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(257, 43);
            this.btnGhi.TabIndex = 3;
            this.btnGhi.Text = "Ghi thông tin người dùng";
            this.btnGhi.UseVisualStyleBackColor = true;
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(634, 283);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 43);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa người dùng";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(368, 283);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(176, 43);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa người dùng";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // lblNguoidungid
            // 
            this.lblNguoidungid.AutoSize = true;
            this.lblNguoidungid.Location = new System.Drawing.Point(130, 84);
            this.lblNguoidungid.Name = "lblNguoidungid";
            this.lblNguoidungid.Size = new System.Drawing.Size(151, 25);
            this.lblNguoidungid.TabIndex = 6;
            this.lblNguoidungid.Text = "Người dùng Id :";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(577, 148);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(108, 25);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password :";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(577, 84);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(117, 25);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "User name :";
            // 
            // lblLoainguoidung
            // 
            this.lblLoainguoidung.AutoSize = true;
            this.lblLoainguoidung.Location = new System.Drawing.Point(130, 148);
            this.lblLoainguoidung.Name = "lblLoainguoidung";
            this.lblLoainguoidung.Size = new System.Drawing.Size(167, 25);
            this.lblLoainguoidung.TabIndex = 9;
            this.lblLoainguoidung.Text = "Loại người dùng :";
            // 
            // txtNguoidungid
            // 
            this.txtNguoidungid.Location = new System.Drawing.Point(296, 81);
            this.txtNguoidungid.Name = "txtNguoidungid";
            this.txtNguoidungid.Size = new System.Drawing.Size(232, 33);
            this.txtNguoidungid.TabIndex = 10;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(700, 145);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(232, 33);
            this.txtPassword.TabIndex = 11;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(700, 81);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(232, 33);
            this.txtUsername.TabIndex = 12;
            // 
            // txtLoainguoidung
            // 
            this.txtLoainguoidung.Location = new System.Drawing.Point(296, 145);
            this.txtLoainguoidung.Name = "txtLoainguoidung";
            this.txtLoainguoidung.Size = new System.Drawing.Size(232, 33);
            this.txtLoainguoidung.TabIndex = 13;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(1064, 101);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(134, 25);
            this.lblError.TabIndex = 14;
            this.lblError.Text = "Thông báo lỗi";
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Location = new System.Drawing.Point(1064, 148);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(110, 25);
            this.lblThongBao.TabIndex = 15;
            this.lblThongBao.Text = "Số bản ghi ";
            // 
            // txtTaikhoanid
            // 
            this.txtTaikhoanid.Location = new System.Drawing.Point(296, 21);
            this.txtTaikhoanid.Name = "txtTaikhoanid";
            this.txtTaikhoanid.Size = new System.Drawing.Size(232, 33);
            this.txtTaikhoanid.TabIndex = 17;
            // 
            // lbltaikhoanid
            // 
            this.lbltaikhoanid.AutoSize = true;
            this.lbltaikhoanid.Location = new System.Drawing.Point(130, 24);
            this.lbltaikhoanid.Name = "lbltaikhoanid";
            this.lbltaikhoanid.Size = new System.Drawing.Size(135, 25);
            this.lbltaikhoanid.TabIndex = 16;
            this.lbltaikhoanid.Text = "Tài khoản id :";
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(1069, 24);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(176, 43);
            this.btnThongKe.TabIndex = 18;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // QLAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 710);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtTaikhoanid);
            this.Controls.Add(this.lbltaikhoanid);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txtLoainguoidung);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtNguoidungid);
            this.Controls.Add(this.lblLoainguoidung);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblNguoidungid);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnGhi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvAccount);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLAccount";
            this.Text = "QLAccount";
            this.Load += new System.EventHandler(this.QLAccount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAccount;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Label lblNguoidungid;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblLoainguoidung;
        private System.Windows.Forms.TextBox txtNguoidungid;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtLoainguoidung;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.TextBox txtTaikhoanid;
        private System.Windows.Forms.Label lbltaikhoanid;
        private System.Windows.Forms.Button btnThongKe;
    }
}