using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
namespace QuanLyYKienSinhVien
{
    partial class YKien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtYKienID = new System.Windows.Forms.TextBox();
            this.txtSinhVienID = new System.Windows.Forms.TextBox();
            this.txtTenSinhVien = new System.Windows.Forms.TextBox();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.dtpNgayGui = new System.Windows.Forms.DateTimePicker();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvYKien = new System.Windows.Forms.DataGridView();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblYKienID = new System.Windows.Forms.Label();
            this.lblSinhVienID = new System.Windows.Forms.Label();
            this.lblTenSinhVien = new System.Windows.Forms.Label();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.lblNgayGui = new System.Windows.Forms.Label();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.ykien_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sinhvien_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten_sinhvien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noi_dung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngay_gui = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYKien)).BeginInit();
            this.SuspendLayout();
            // 
            // txtYKienID
            // 
            this.txtYKienID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYKienID.Location = new System.Drawing.Point(164, 57);
            this.txtYKienID.Name = "txtYKienID";
            this.txtYKienID.Size = new System.Drawing.Size(269, 28);
            this.txtYKienID.TabIndex = 0;
            // 
            // txtSinhVienID
            // 
            this.txtSinhVienID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSinhVienID.Location = new System.Drawing.Point(164, 95);
            this.txtSinhVienID.Name = "txtSinhVienID";
            this.txtSinhVienID.Size = new System.Drawing.Size(269, 28);
            this.txtSinhVienID.TabIndex = 1;
            // 
            // txtTenSinhVien
            // 
            this.txtTenSinhVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenSinhVien.Location = new System.Drawing.Point(164, 135);
            this.txtTenSinhVien.Name = "txtTenSinhVien";
            this.txtTenSinhVien.Size = new System.Drawing.Size(269, 28);
            this.txtTenSinhVien.TabIndex = 2;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoiDung.Location = new System.Drawing.Point(164, 228);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(572, 28);
            this.txtNoiDung.TabIndex = 3;
            // 
            // dtpNgayGui
            // 
            this.dtpNgayGui.Location = new System.Drawing.Point(164, 176);
            this.dtpNgayGui.Name = "dtpNgayGui";
            this.dtpNgayGui.Size = new System.Drawing.Size(269, 28);
            this.dtpNgayGui.TabIndex = 4;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(798, 186);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 36);
            this.btnThem.TabIndex = 5;
            this.btnThem.Text = "Thêm ý kiến";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(798, 228);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(120, 37);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(798, 271);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(120, 32);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(798, 309);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 28);
            this.btnTimKiem.TabIndex = 8;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvYKien
            // 
            this.dgvYKien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvYKien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYKien.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvYKien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvYKien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYKien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ykien_id,
            this.sinhvien_id,
            this.ten_sinhvien,
            this.noi_dung,
            this.ngay_gui});
            this.dgvYKien.Location = new System.Drawing.Point(38, 345);
            this.dgvYKien.Name = "dgvYKien";
            this.dgvYKien.RowHeadersWidth = 62;
            this.dgvYKien.RowTemplate.Height = 25;
            this.dgvYKien.Size = new System.Drawing.Size(880, 163);
            this.dgvYKien.TabIndex = 9;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Location = new System.Drawing.Point(230, 311);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(506, 28);
            this.txtTimKiem.TabIndex = 10;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblYKienID
            // 
            this.lblYKienID.AutoSize = true;
            this.lblYKienID.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYKienID.Location = new System.Drawing.Point(34, 57);
            this.lblYKienID.Name = "lblYKienID";
            this.lblYKienID.Size = new System.Drawing.Size(92, 21);
            this.lblYKienID.TabIndex = 11;
            this.lblYKienID.Text = "ID Ý Kiến:";
            // 
            // lblSinhVienID
            // 
            this.lblSinhVienID.AutoSize = true;
            this.lblSinhVienID.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSinhVienID.Location = new System.Drawing.Point(34, 102);
            this.lblSinhVienID.Name = "lblSinhVienID";
            this.lblSinhVienID.Size = new System.Drawing.Size(115, 21);
            this.lblSinhVienID.TabIndex = 12;
            this.lblSinhVienID.Text = "Sinh Viên ID:";
            // 
            // lblTenSinhVien
            // 
            this.lblTenSinhVien.AutoSize = true;
            this.lblTenSinhVien.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSinhVien.Location = new System.Drawing.Point(34, 142);
            this.lblTenSinhVien.Name = "lblTenSinhVien";
            this.lblTenSinhVien.Size = new System.Drawing.Size(124, 21);
            this.lblTenSinhVien.TabIndex = 13;
            this.lblTenSinhVien.Text = "Tên Sinh Viên:";
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoiDung.Location = new System.Drawing.Point(34, 235);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(90, 21);
            this.lblNoiDung.TabIndex = 14;
            this.lblNoiDung.Text = "Nội Dung:";
            // 
            // lblNgayGui
            // 
            this.lblNgayGui.AutoSize = true;
            this.lblNgayGui.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayGui.Location = new System.Drawing.Point(34, 182);
            this.lblNgayGui.Name = "lblNgayGui";
            this.lblNgayGui.Size = new System.Drawing.Size(89, 21);
            this.lblNgayGui.TabIndex = 15;
            this.lblNgayGui.Text = "Ngày Gửi:";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.Location = new System.Drawing.Point(34, 316);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(167, 21);
            this.lblTimKiem.TabIndex = 16;
            this.lblTimKiem.Text = "Tìm kiếm thông tin :\r\n";
//            this.lblTimKiem.Click += new System.EventHandler(this.lblTimKiem_Click);
            // 
            // ykien_id
            // 
            this.ykien_id.DataPropertyName = "ykien_id";
            this.ykien_id.FillWeight = 93.64275F;
            this.ykien_id.HeaderText = "Mã ý kiến";
            this.ykien_id.MinimumWidth = 8;
            this.ykien_id.Name = "ykien_id";
            // 
            // sinhvien_id
            // 
            this.sinhvien_id.DataPropertyName = "sinhvien_id";
            this.sinhvien_id.FillWeight = 108.3725F;
            this.sinhvien_id.HeaderText = "ID sinh viên";
            this.sinhvien_id.MinimumWidth = 8;
            this.sinhvien_id.Name = "sinhvien_id";
            // 
            // ten_sinhvien
            // 
            this.ten_sinhvien.DataPropertyName = "ten_sinhvien";
            this.ten_sinhvien.FillWeight = 120.2161F;
            this.ten_sinhvien.HeaderText = "Họ và tên";
            this.ten_sinhvien.MinimumWidth = 8;
            this.ten_sinhvien.Name = "ten_sinhvien";
            // 
            // noi_dung
            // 
            this.noi_dung.DataPropertyName = "noi_dung";
            this.noi_dung.FillWeight = 106.746F;
            this.noi_dung.HeaderText = "Nội dung";
            this.noi_dung.MinimumWidth = 8;
            this.noi_dung.Name = "noi_dung";
            // 
            // ngay_gui
            // 
            this.ngay_gui.DataPropertyName = "ngay_gui";
            this.ngay_gui.FillWeight = 71.02274F;
            this.ngay_gui.HeaderText = "Ngày gửi";
            this.ngay_gui.MinimumWidth = 8;
            this.ngay_gui.Name = "ngay_gui";
            // 
            // YKien
            // 
            this.ClientSize = new System.Drawing.Size(1017, 548);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.dgvYKien);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dtpNgayGui);
            this.Controls.Add(this.txtNoiDung);
            this.Controls.Add(this.txtTenSinhVien);
            this.Controls.Add(this.txtSinhVienID);
            this.Controls.Add(this.txtYKienID);
            this.Controls.Add(this.lblNgayGui);
            this.Controls.Add(this.lblNoiDung);
            this.Controls.Add(this.lblTenSinhVien);
            this.Controls.Add(this.lblSinhVienID);
            this.Controls.Add(this.lblYKienID);
            this.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "YKien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Ý Kiến Sinh Viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYKien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox txtYKienID;
        private System.Windows.Forms.TextBox txtSinhVienID;
        private System.Windows.Forms.TextBox txtTenSinhVien;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.DateTimePicker dtpNgayGui;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvYKien;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblYKienID;
        private System.Windows.Forms.Label lblSinhVienID;
        private System.Windows.Forms.Label lblTenSinhVien;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Label lblNgayGui;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn ykien_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn sinhvien_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten_sinhvien;
        private System.Windows.Forms.DataGridViewTextBoxColumn noi_dung;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngay_gui;
    }
}