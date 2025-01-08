namespace Nhom6_QuanLyKyTucXa
{
    partial class QLRoom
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
            this.lblkeyword = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtkeyword = new System.Windows.Forms.TextBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.txtGiaphong = new System.Windows.Forms.TextBox();
            this.lblGiaphong = new System.Windows.Forms.Label();
            this.txtMaphong = new System.Windows.Forms.TextBox();
            this.lblMaphong = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtSucchua = new System.Windows.Forms.TextBox();
            this.txtSoluong = new System.Windows.Forms.TextBox();
            this.txtTenphong = new System.Windows.Forms.TextBox();
            this.lblSucchua = new System.Windows.Forms.Label();
            this.lblSoluong = new System.Windows.Forms.Label();
            this.lblTenphong = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.dgvRoom = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoom)).BeginInit();
            this.SuspendLayout();
            // 
            // lblkeyword
            // 
            this.lblkeyword.AutoSize = true;
            this.lblkeyword.Location = new System.Drawing.Point(975, 213);
            this.lblkeyword.Name = "lblkeyword";
            this.lblkeyword.Size = new System.Drawing.Size(98, 25);
            this.lblkeyword.TabIndex = 99;
            this.lblkeyword.Text = "Từ khóa :";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1296, 207);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(154, 38);
            this.btnSearch.TabIndex = 98;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtkeyword
            // 
            this.txtkeyword.Location = new System.Drawing.Point(1079, 210);
            this.txtkeyword.Name = "txtkeyword";
            this.txtkeyword.Size = new System.Drawing.Size(198, 33);
            this.txtkeyword.TabIndex = 97;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(1274, 128);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(176, 43);
            this.btnThongKe.TabIndex = 96;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // txtGiaphong
            // 
            this.txtGiaphong.Location = new System.Drawing.Point(263, 143);
            this.txtGiaphong.Name = "txtGiaphong";
            this.txtGiaphong.Size = new System.Drawing.Size(232, 33);
            this.txtGiaphong.TabIndex = 94;
            // 
            // lblGiaphong
            // 
            this.lblGiaphong.AutoSize = true;
            this.lblGiaphong.Location = new System.Drawing.Point(99, 146);
            this.lblGiaphong.Name = "lblGiaphong";
            this.lblGiaphong.Size = new System.Drawing.Size(114, 25);
            this.lblGiaphong.TabIndex = 92;
            this.lblGiaphong.Text = "Giá phòng :";
            // 
            // txtMaphong
            // 
            this.txtMaphong.Location = new System.Drawing.Point(263, 24);
            this.txtMaphong.Name = "txtMaphong";
            this.txtMaphong.Size = new System.Drawing.Size(232, 33);
            this.txtMaphong.TabIndex = 91;
            // 
            // lblMaphong
            // 
            this.lblMaphong.AutoSize = true;
            this.lblMaphong.Location = new System.Drawing.Point(97, 27);
            this.lblMaphong.Name = "lblMaphong";
            this.lblMaphong.Size = new System.Drawing.Size(112, 25);
            this.lblMaphong.TabIndex = 90;
            this.lblMaphong.Text = "Mã Phòng :";
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Location = new System.Drawing.Point(103, 278);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(110, 25);
            this.lblThongBao.TabIndex = 89;
            this.lblThongBao.Text = "Số bản ghi ";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(1303, 278);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(134, 25);
            this.lblError.TabIndex = 88;
            this.lblError.Text = "Thông báo lỗi";
            // 
            // txtSucchua
            // 
            this.txtSucchua.Location = new System.Drawing.Point(667, 23);
            this.txtSucchua.Name = "txtSucchua";
            this.txtSucchua.Size = new System.Drawing.Size(232, 33);
            this.txtSucchua.TabIndex = 86;
            // 
            // txtSoluong
            // 
            this.txtSoluong.Location = new System.Drawing.Point(667, 87);
            this.txtSoluong.Name = "txtSoluong";
            this.txtSoluong.Size = new System.Drawing.Size(232, 33);
            this.txtSoluong.TabIndex = 85;
            // 
            // txtTenphong
            // 
            this.txtTenphong.Location = new System.Drawing.Point(263, 84);
            this.txtTenphong.Name = "txtTenphong";
            this.txtTenphong.Size = new System.Drawing.Size(232, 33);
            this.txtTenphong.TabIndex = 84;
            // 
            // lblSucchua
            // 
            this.lblSucchua.AutoSize = true;
            this.lblSucchua.Location = new System.Drawing.Point(544, 26);
            this.lblSucchua.Name = "lblSucchua";
            this.lblSucchua.Size = new System.Drawing.Size(106, 25);
            this.lblSucchua.TabIndex = 82;
            this.lblSucchua.Text = "Sức chứa :";
            // 
            // lblSoluong
            // 
            this.lblSoluong.AutoSize = true;
            this.lblSoluong.Location = new System.Drawing.Point(544, 90);
            this.lblSoluong.Name = "lblSoluong";
            this.lblSoluong.Size = new System.Drawing.Size(103, 25);
            this.lblSoluong.TabIndex = 81;
            this.lblSoluong.Text = "Số lượng :";
            // 
            // lblTenphong
            // 
            this.lblTenphong.AutoSize = true;
            this.lblTenphong.Location = new System.Drawing.Point(97, 87);
            this.lblTenphong.Name = "lblTenphong";
            this.lblTenphong.Size = new System.Drawing.Size(116, 25);
            this.lblTenphong.TabIndex = 80;
            this.lblTenphong.Text = "Tên phòng :";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(1023, 74);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(176, 43);
            this.btnSua.TabIndex = 79;
            this.btnSua.Text = "Sửa TT Phòng";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(1023, 131);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 43);
            this.btnXoa.TabIndex = 78;
            this.btnXoa.Text = "Xóa Phòng";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnGhi
            // 
            this.btnGhi.Location = new System.Drawing.Point(1220, 17);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(230, 43);
            this.btnGhi.TabIndex = 77;
            this.btnGhi.Text = "Ghi thông tin phòng";
            this.btnGhi.UseVisualStyleBackColor = true;
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(1274, 74);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(176, 43);
            this.btnHuy.TabIndex = 76;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // dgvRoom
            // 
            this.dgvRoom.AllowUserToAddRows = false;
            this.dgvRoom.AllowUserToDeleteRows = false;
            this.dgvRoom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dgvRoom.Location = new System.Drawing.Point(178, 329);
            this.dgvRoom.Name = "dgvRoom";
            this.dgvRoom.ReadOnly = true;
            this.dgvRoom.RowHeadersWidth = 62;
            this.dgvRoom.RowTemplate.Height = 28;
            this.dgvRoom.Size = new System.Drawing.Size(1087, 350);
            this.dgvRoom.TabIndex = 75;
            this.dgvRoom.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRoom_CellContentClick);
            this.dgvRoom.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRoom_CellMouseClick);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(1023, 17);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(176, 43);
            this.btnThem.TabIndex = 100;
            this.btnThem.Text = "Thêm Phòng";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "phong_id";
            this.Column1.HeaderText = "Mã phòng";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "ten_phong";
            this.Column2.HeaderText = "Tên phòng";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 150;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "suc_chua";
            this.Column3.HeaderText = "Sức chứa";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 200;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "so_luong_hien_tai";
            this.Column4.HeaderText = "Số lượng hiện tại";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 300;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "gia_phong";
            this.Column5.HeaderText = "Giá phòng";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 250;
            // 
            // QLRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 710);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblkeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtkeyword);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtGiaphong);
            this.Controls.Add(this.lblGiaphong);
            this.Controls.Add(this.txtMaphong);
            this.Controls.Add(this.lblMaphong);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txtSucchua);
            this.Controls.Add(this.txtSoluong);
            this.Controls.Add(this.txtTenphong);
            this.Controls.Add(this.lblSucchua);
            this.Controls.Add(this.lblSoluong);
            this.Controls.Add(this.lblTenphong);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnGhi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.dgvRoom);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLRoom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QLRoom";
            this.Load += new System.EventHandler(this.QLRoom_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblkeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtkeyword;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.TextBox txtGiaphong;
        private System.Windows.Forms.Label lblGiaphong;
        private System.Windows.Forms.TextBox txtMaphong;
        private System.Windows.Forms.Label lblMaphong;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TextBox txtSucchua;
        private System.Windows.Forms.TextBox txtSoluong;
        private System.Windows.Forms.TextBox txtTenphong;
        private System.Windows.Forms.Label lblSucchua;
        private System.Windows.Forms.Label lblSoluong;
        private System.Windows.Forms.Label lblTenphong;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.DataGridView dgvRoom;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}