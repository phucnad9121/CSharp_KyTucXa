namespace Nhom6_QuanLyKyTucXa
{
    partial class QLStaff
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
            this.btnThongKe = new System.Windows.Forms.Button();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.lblDiachi = new System.Windows.Forms.Label();
            this.txtidnv = new System.Windows.Forms.TextBox();
            this.lblidnv = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtCmnd = new System.Windows.Forms.TextBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.lblCmnd = new System.Windows.Forms.Label();
            this.lblHoten = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNgaybd = new System.Windows.Forms.TextBox();
            this.txtLuongcb = new System.Windows.Forms.TextBox();
            this.lblNgaybd = new System.Windows.Forms.Label();
            this.lblLuongcb = new System.Windows.Forms.Label();
            this.lblGioitinh = new System.Windows.Forms.Label();
            this.lblNgaysinh = new System.Windows.Forms.Label();
            this.txtGioitinh = new System.Windows.Forms.TextBox();
            this.txtNgaysinh = new System.Windows.Forms.TextBox();
            this.txtkeyword = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblkeyword = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(1260, 129);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(176, 43);
            this.btnThongKe.TabIndex = 63;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(653, 19);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(232, 33);
            this.txtSDT.TabIndex = 62;
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(653, 83);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.Size = new System.Drawing.Size(232, 33);
            this.txtDiachi.TabIndex = 61;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(531, 27);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(66, 25);
            this.lblSDT.TabIndex = 60;
            this.lblSDT.Text = "SĐT :";
            // 
            // lblDiachi
            // 
            this.lblDiachi.AutoSize = true;
            this.lblDiachi.Location = new System.Drawing.Point(522, 92);
            this.lblDiachi.Name = "lblDiachi";
            this.lblDiachi.Size = new System.Drawing.Size(88, 25);
            this.lblDiachi.TabIndex = 59;
            this.lblDiachi.Text = "Địa chỉ :";
            // 
            // txtidnv
            // 
            this.txtidnv.Location = new System.Drawing.Point(249, 20);
            this.txtidnv.Name = "txtidnv";
            this.txtidnv.Size = new System.Drawing.Size(232, 33);
            this.txtidnv.TabIndex = 58;
            // 
            // lblidnv
            // 
            this.lblidnv.AutoSize = true;
            this.lblidnv.Location = new System.Drawing.Point(83, 23);
            this.lblidnv.Name = "lblidnv";
            this.lblidnv.Size = new System.Drawing.Size(144, 25);
            this.lblidnv.TabIndex = 57;
            this.lblidnv.Text = "ID Nhân Viên :";
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Location = new System.Drawing.Point(56, 320);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(110, 25);
            this.lblThongBao.TabIndex = 56;
            this.lblThongBao.Text = "Số bản ghi ";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(1302, 320);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(134, 25);
            this.lblError.TabIndex = 55;
            this.lblError.Text = "Thông báo lỗi";
            // 
            // txtCmnd
            // 
            this.txtCmnd.Location = new System.Drawing.Point(249, 271);
            this.txtCmnd.Name = "txtCmnd";
            this.txtCmnd.Size = new System.Drawing.Size(232, 33);
            this.txtCmnd.TabIndex = 52;
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(249, 80);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.Size = new System.Drawing.Size(232, 33);
            this.txtHoten.TabIndex = 51;
            // 
            // lblCmnd
            // 
            this.lblCmnd.AutoSize = true;
            this.lblCmnd.Location = new System.Drawing.Point(83, 274);
            this.lblCmnd.Name = "lblCmnd";
            this.lblCmnd.Size = new System.Drawing.Size(76, 25);
            this.lblCmnd.TabIndex = 48;
            this.lblCmnd.Text = "Cmnd :";
            // 
            // lblHoten
            // 
            this.lblHoten.AutoSize = true;
            this.lblHoten.Location = new System.Drawing.Point(83, 83);
            this.lblHoten.Name = "lblHoten";
            this.lblHoten.Size = new System.Drawing.Size(82, 25);
            this.lblHoten.TabIndex = 47;
            this.lblHoten.Text = "Họ tên :";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(1003, 74);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(176, 43);
            this.btnSua.TabIndex = 46;
            this.btnSua.Text = "Sửa Nhân Viên";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.AutoSize = true;
            this.btnXoa.Location = new System.Drawing.Point(1003, 129);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 43);
            this.btnXoa.TabIndex = 45;
            this.btnXoa.Text = "Xóa Nhân Viên";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnGhi
            // 
            this.btnGhi.Location = new System.Drawing.Point(1260, 13);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(176, 43);
            this.btnGhi.TabIndex = 44;
            this.btnGhi.Text = "Ghi Thông Tin";
            this.btnGhi.UseVisualStyleBackColor = true;
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(1260, 70);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(176, 43);
            this.btnHuy.TabIndex = 43;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThem
            // 
            this.btnThem.AutoSize = true;
            this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThem.Location = new System.Drawing.Point(1003, 20);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(202, 43);
            this.btnThem.TabIndex = 42;
            this.btnThem.Text = "Thêm Nhân Viên";
            this.btnThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dgvStaff
            // 
            this.dgvStaff.AllowUserToAddRows = false;
            this.dgvStaff.AllowUserToDeleteRows = false;
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStaff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9});
            this.dgvStaff.Location = new System.Drawing.Point(61, 348);
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersWidth = 62;
            this.dgvStaff.RowTemplate.Height = 28;
            this.dgvStaff.Size = new System.Drawing.Size(1375, 350);
            this.dgvStaff.TabIndex = 41;
            this.dgvStaff.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvStaff_CellMouseClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "nv_id";
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "ho_ten";
            this.Column2.HeaderText = "Họ tên";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "ngay_sinh";
            this.Column3.HeaderText = "Ngày sinh";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "gioi_tinh";
            this.Column4.HeaderText = "Giới tính";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "cmnd";
            this.Column5.HeaderText = "Cmnd";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "so_dien_thoai";
            this.Column6.HeaderText = "Số điện thoại";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "dia_chi";
            this.Column7.HeaderText = "Địa chỉ";
            this.Column7.MinimumWidth = 8;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.DataPropertyName = "ngay_bat_dau";
            this.Column8.HeaderText = "Ngày bd";
            this.Column8.MinimumWidth = 8;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.DataPropertyName = "luong_co_ban";
            this.Column9.HeaderText = "lương cb";
            this.Column9.MinimumWidth = 8;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // txtNgaybd
            // 
            this.txtNgaybd.Location = new System.Drawing.Point(653, 146);
            this.txtNgaybd.Name = "txtNgaybd";
            this.txtNgaybd.Size = new System.Drawing.Size(232, 33);
            this.txtNgaybd.TabIndex = 67;
            // 
            // txtLuongcb
            // 
            this.txtLuongcb.Location = new System.Drawing.Point(653, 207);
            this.txtLuongcb.Name = "txtLuongcb";
            this.txtLuongcb.Size = new System.Drawing.Size(232, 33);
            this.txtLuongcb.TabIndex = 66;
            // 
            // lblNgaybd
            // 
            this.lblNgaybd.AutoSize = true;
            this.lblNgaybd.Location = new System.Drawing.Point(519, 154);
            this.lblNgaybd.Name = "lblNgaybd";
            this.lblNgaybd.Size = new System.Drawing.Size(99, 25);
            this.lblNgaybd.TabIndex = 65;
            this.lblNgaybd.Text = "Ngày bđ :";
            // 
            // lblLuongcb
            // 
            this.lblLuongcb.AutoSize = true;
            this.lblLuongcb.Location = new System.Drawing.Point(522, 218);
            this.lblLuongcb.Name = "lblLuongcb";
            this.lblLuongcb.Size = new System.Drawing.Size(107, 25);
            this.lblLuongcb.TabIndex = 64;
            this.lblLuongcb.Text = "Lương cb :";
            // 
            // lblGioitinh
            // 
            this.lblGioitinh.AutoSize = true;
            this.lblGioitinh.Location = new System.Drawing.Point(83, 210);
            this.lblGioitinh.Name = "lblGioitinh";
            this.lblGioitinh.Size = new System.Drawing.Size(102, 25);
            this.lblGioitinh.TabIndex = 49;
            this.lblGioitinh.Text = "Giới tính :";
            // 
            // lblNgaysinh
            // 
            this.lblNgaysinh.AutoSize = true;
            this.lblNgaysinh.Location = new System.Drawing.Point(83, 147);
            this.lblNgaysinh.Name = "lblNgaysinh";
            this.lblNgaysinh.Size = new System.Drawing.Size(112, 25);
            this.lblNgaysinh.TabIndex = 50;
            this.lblNgaysinh.Text = "Ngày sinh :";
            // 
            // txtGioitinh
            // 
            this.txtGioitinh.Location = new System.Drawing.Point(249, 207);
            this.txtGioitinh.Name = "txtGioitinh";
            this.txtGioitinh.Size = new System.Drawing.Size(232, 33);
            this.txtGioitinh.TabIndex = 53;
            // 
            // txtNgaysinh
            // 
            this.txtNgaysinh.Location = new System.Drawing.Point(249, 144);
            this.txtNgaysinh.Name = "txtNgaysinh";
            this.txtNgaysinh.Size = new System.Drawing.Size(232, 33);
            this.txtNgaysinh.TabIndex = 54;
            // 
            // txtkeyword
            // 
            this.txtkeyword.Location = new System.Drawing.Point(1071, 215);
            this.txtkeyword.Name = "txtkeyword";
            this.txtkeyword.Size = new System.Drawing.Size(198, 33);
            this.txtkeyword.TabIndex = 69;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1282, 210);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(154, 38);
            this.btnSearch.TabIndex = 70;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblkeyword
            // 
            this.lblkeyword.AutoSize = true;
            this.lblkeyword.Location = new System.Drawing.Point(967, 218);
            this.lblkeyword.Name = "lblkeyword";
            this.lblkeyword.Size = new System.Drawing.Size(98, 25);
            this.lblkeyword.TabIndex = 71;
            this.lblkeyword.Text = "Từ khóa :";
            // 
            // QLStaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 710);
            this.Controls.Add(this.lblkeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtkeyword);
            this.Controls.Add(this.txtNgaybd);
            this.Controls.Add(this.txtLuongcb);
            this.Controls.Add(this.lblNgaybd);
            this.Controls.Add(this.lblLuongcb);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.txtDiachi);
            this.Controls.Add(this.lblSDT);
            this.Controls.Add(this.lblDiachi);
            this.Controls.Add(this.txtidnv);
            this.Controls.Add(this.lblidnv);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txtNgaysinh);
            this.Controls.Add(this.txtGioitinh);
            this.Controls.Add(this.txtCmnd);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.lblNgaysinh);
            this.Controls.Add(this.lblGioitinh);
            this.Controls.Add(this.lblCmnd);
            this.Controls.Add(this.lblHoten);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnGhi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvStaff);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLStaff";
            this.Text = "QLStaff";
            this.Load += new System.EventHandler(this.QLStaff_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblDiachi;
        private System.Windows.Forms.TextBox txtidnv;
        private System.Windows.Forms.Label lblidnv;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TextBox txtCmnd;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.Label lblCmnd;
        private System.Windows.Forms.Label lblHoten;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.TextBox txtNgaybd;
        private System.Windows.Forms.TextBox txtLuongcb;
        private System.Windows.Forms.Label lblNgaybd;
        private System.Windows.Forms.Label lblLuongcb;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.Label lblGioitinh;
        private System.Windows.Forms.Label lblNgaysinh;
        private System.Windows.Forms.TextBox txtGioitinh;
        private System.Windows.Forms.TextBox txtNgaysinh;
        private System.Windows.Forms.TextBox txtkeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblkeyword;
    }
}