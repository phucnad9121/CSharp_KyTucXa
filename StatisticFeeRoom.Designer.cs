namespace Nhom6_QuanLyKyTucXa
{
    partial class StatisticFeeRoom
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
            this.txtSoNuoc = new System.Windows.Forms.TextBox();
            this.lbltiennuoc = new System.Windows.Forms.Label();
            this.lblngaythang = new System.Windows.Forms.Label();
            this.dtpNgaythang = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.txtPhongID = new System.Windows.Forms.TextBox();
            this.lblidphong = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtSoDien = new System.Windows.Forms.TextBox();
            this.txtTenPhong = new System.Windows.Forms.TextBox();
            this.lbltiendien = new System.Windows.Forms.Label();
            this.lbltenphong = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.dgvPayfeeroom = new System.Windows.Forms.DataGridView();
            this.btnLuu = new System.Windows.Forms.Button();
            this.txtGiaPhong = new System.Windows.Forms.TextBox();
            this.lblGiaPhong = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            this.cboThang = new System.Windows.Forms.ComboBox();
            this.lblThang = new System.Windows.Forms.Label();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayfeeroom)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSoNuoc
            // 
            this.txtSoNuoc.Location = new System.Drawing.Point(277, 181);
            this.txtSoNuoc.Name = "txtSoNuoc";
            this.txtSoNuoc.Size = new System.Drawing.Size(232, 33);
            this.txtSoNuoc.TabIndex = 116;
            this.txtSoNuoc.TextChanged += new System.EventHandler(this.txtSoNuoc_TextChanged);
            // 
            // lbltiennuoc
            // 
            this.lbltiennuoc.AutoSize = true;
            this.lbltiennuoc.Location = new System.Drawing.Point(111, 184);
            this.lbltiennuoc.Name = "lbltiennuoc";
            this.lbltiennuoc.Size = new System.Drawing.Size(119, 25);
            this.lbltiennuoc.TabIndex = 115;
            this.lbltiennuoc.Text = "Tiền Nước :";
            // 
            // lblngaythang
            // 
            this.lblngaythang.AutoSize = true;
            this.lblngaythang.Location = new System.Drawing.Point(111, 237);
            this.lblngaythang.Name = "lblngaythang";
            this.lblngaythang.Size = new System.Drawing.Size(131, 25);
            this.lblngaythang.TabIndex = 114;
            this.lblngaythang.Text = "Ngày Tháng :";
            // 
            // dtpNgaythang
            // 
            this.dtpNgaythang.Location = new System.Drawing.Point(277, 231);
            this.dtpNgaythang.Name = "dtpNgaythang";
            this.dtpNgaythang.Size = new System.Drawing.Size(346, 33);
            this.dtpNgaythang.TabIndex = 113;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(712, 246);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(176, 43);
            this.btnThongKe.TabIndex = 112;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            // 
            // txtPhongID
            // 
            this.txtPhongID.Location = new System.Drawing.Point(277, 19);
            this.txtPhongID.Name = "txtPhongID";
            this.txtPhongID.Size = new System.Drawing.Size(232, 33);
            this.txtPhongID.TabIndex = 109;
            this.txtPhongID.TextChanged += new System.EventHandler(this.txtPhongID_TextChanged);
            // 
            // lblidphong
            // 
            this.lblidphong.AutoSize = true;
            this.lblidphong.Location = new System.Drawing.Point(111, 22);
            this.lblidphong.Name = "lblidphong";
            this.lblidphong.Size = new System.Drawing.Size(104, 25);
            this.lblidphong.TabIndex = 108;
            this.lblidphong.Text = "ID phòng :";
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Location = new System.Drawing.Point(926, 281);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(110, 25);
            this.lblThongBao.TabIndex = 107;
            this.lblThongBao.Text = "Số bản ghi ";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(926, 245);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(134, 25);
            this.lblError.TabIndex = 106;
            this.lblError.Text = "Thông báo lỗi";
            // 
            // txtSoDien
            // 
            this.txtSoDien.Location = new System.Drawing.Point(277, 130);
            this.txtSoDien.Name = "txtSoDien";
            this.txtSoDien.Size = new System.Drawing.Size(232, 33);
            this.txtSoDien.TabIndex = 105;
            this.txtSoDien.TextChanged += new System.EventHandler(this.txtSoDien_TextChanged);
            // 
            // txtTenPhong
            // 
            this.txtTenPhong.Location = new System.Drawing.Point(277, 74);
            this.txtTenPhong.Name = "txtTenPhong";
            this.txtTenPhong.Size = new System.Drawing.Size(232, 33);
            this.txtTenPhong.TabIndex = 104;
            // 
            // lbltiendien
            // 
            this.lbltiendien.AutoSize = true;
            this.lbltiendien.Location = new System.Drawing.Point(111, 133);
            this.lbltiendien.Name = "lbltiendien";
            this.lbltiendien.Size = new System.Drawing.Size(117, 25);
            this.lbltiendien.TabIndex = 103;
            this.lbltiendien.Text = "Tiền Điện : ";
            // 
            // lbltenphong
            // 
            this.lbltenphong.AutoSize = true;
            this.lbltenphong.Location = new System.Drawing.Point(111, 77);
            this.lbltenphong.Name = "lbltenphong";
            this.lbltenphong.Size = new System.Drawing.Size(117, 25);
            this.lbltenphong.TabIndex = 102;
            this.lbltenphong.Text = "Tên Phòng :";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(712, 134);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(176, 43);
            this.btnTimKiem.TabIndex = 101;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(712, 188);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(176, 43);
            this.btnThanhToan.TabIndex = 100;
            this.btnThanhToan.Text = "Thanh Toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click_1);
            // 
            // dgvPayfeeroom
            // 
            this.dgvPayfeeroom.AllowUserToAddRows = false;
            this.dgvPayfeeroom.AllowUserToDeleteRows = false;
            this.dgvPayfeeroom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayfeeroom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9});
            this.dgvPayfeeroom.Location = new System.Drawing.Point(51, 331);
            this.dgvPayfeeroom.Name = "dgvPayfeeroom";
            this.dgvPayfeeroom.ReadOnly = true;
            this.dgvPayfeeroom.RowHeadersWidth = 62;
            this.dgvPayfeeroom.RowTemplate.Height = 28;
            this.dgvPayfeeroom.Size = new System.Drawing.Size(1421, 350);
            this.dgvPayfeeroom.TabIndex = 99;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(919, 134);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(176, 43);
            this.btnLuu.TabIndex = 121;
            this.btnLuu.Text = "Luu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // txtGiaPhong
            // 
            this.txtGiaPhong.Location = new System.Drawing.Point(711, 22);
            this.txtGiaPhong.Name = "txtGiaPhong";
            this.txtGiaPhong.Size = new System.Drawing.Size(232, 33);
            this.txtGiaPhong.TabIndex = 123;
            // 
            // lblGiaPhong
            // 
            this.lblGiaPhong.AutoSize = true;
            this.lblGiaPhong.Location = new System.Drawing.Point(545, 25);
            this.lblGiaPhong.Name = "lblGiaPhong";
            this.lblGiaPhong.Size = new System.Drawing.Size(115, 25);
            this.lblGiaPhong.TabIndex = 122;
            this.lblGiaPhong.Text = "Giá Phòng :";
            // 
            // txtTongTien
            // 
            this.txtTongTien.Location = new System.Drawing.Point(711, 77);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(232, 33);
            this.txtTongTien.TabIndex = 125;
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new System.Drawing.Point(545, 80);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(114, 25);
            this.lblTongTien.TabIndex = 124;
            this.lblTongTien.Text = "Tổng Tiền :";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(919, 188);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 43);
            this.btnXoa.TabIndex = 126;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // cboThang
            // 
            this.cboThang.FormattingEnabled = true;
            this.cboThang.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cboThang.Location = new System.Drawing.Point(277, 281);
            this.cboThang.Name = "cboThang";
            this.cboThang.Size = new System.Drawing.Size(346, 33);
            this.cboThang.TabIndex = 127;
            this.cboThang.SelectedIndexChanged += new System.EventHandler(this.cboThang_SelectedIndexChanged);
            // 
            // lblThang
            // 
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new System.Drawing.Point(111, 284);
            this.lblThang.Name = "lblThang";
            this.lblThang.Size = new System.Drawing.Size(78, 25);
            this.lblThang.TabIndex = 128;
            this.lblThang.Text = "Tháng :";
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "phong_id";
            this.Column1.HeaderText = "ID Phong";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 135;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "ten_phong";
            this.Column2.HeaderText = "Tên Phòng";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 150;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "SoDien";
            this.Column3.HeaderText = "Số Điện";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 140;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "SoNuoc";
            this.Column4.HeaderText = "Số Nước";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 140;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "Thang";
            this.Column5.HeaderText = "Tháng";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 120;
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "gia_phong";
            this.Column6.HeaderText = "Giá Phòng";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 150;
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "TongTien";
            this.Column7.HeaderText = "Tổng Tiền";
            this.Column7.MinimumWidth = 8;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 150;
            // 
            // Column8
            // 
            this.Column8.DataPropertyName = "TrangThaiThanhToan";
            this.Column8.HeaderText = "Trạng Thái";
            this.Column8.MinimumWidth = 8;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Width = 150;
            // 
            // Column9
            // 
            this.Column9.DataPropertyName = "NgayThanhToan";
            this.Column9.HeaderText = "Ngày thanh toán";
            this.Column9.MinimumWidth = 8;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Width = 200;
            // 
            // StatisticFeeRoom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 731);
            this.Controls.Add(this.lblThang);
            this.Controls.Add(this.cboThang);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.txtTongTien);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.txtGiaPhong);
            this.Controls.Add(this.lblGiaPhong);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.txtSoNuoc);
            this.Controls.Add(this.lbltiennuoc);
            this.Controls.Add(this.lblngaythang);
            this.Controls.Add(this.dtpNgaythang);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtPhongID);
            this.Controls.Add(this.lblidphong);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txtSoDien);
            this.Controls.Add(this.txtTenPhong);
            this.Controls.Add(this.lbltiendien);
            this.Controls.Add(this.lbltenphong);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnThanhToan);
            this.Controls.Add(this.dgvPayfeeroom);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "StatisticFeeRoom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StatisticFeeRoom";
            this.Load += new System.EventHandler(this.StatisticFeeRoom_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayfeeroom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSoNuoc;
        private System.Windows.Forms.Label lbltiennuoc;
        private System.Windows.Forms.Label lblngaythang;
        private System.Windows.Forms.DateTimePicker dtpNgaythang;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.TextBox txtPhongID;
        private System.Windows.Forms.Label lblidphong;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TextBox txtSoDien;
        private System.Windows.Forms.TextBox txtTenPhong;
        private System.Windows.Forms.Label lbltiendien;
        private System.Windows.Forms.Label lbltenphong;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.DataGridView dgvPayfeeroom;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.TextBox txtGiaPhong;
        private System.Windows.Forms.Label lblGiaPhong;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.ComboBox cboThang;
        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewLinkColumn Column3;
        private System.Windows.Forms.DataGridViewLinkColumn Column4;
        private System.Windows.Forms.DataGridViewLinkColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
    }
}