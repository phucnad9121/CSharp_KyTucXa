namespace QuanLyYKienSinhVien
{
    partial class Support_Student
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.dgvYKien = new System.Windows.Forms.DataGridView();
            this.ykien_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sinhvien_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten_sinhvien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noi_dung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngay_gui = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dtpNgayGui = new System.Windows.Forms.DateTimePicker();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.txtTenSinhVien = new System.Windows.Forms.TextBox();
            this.txtSinhVienID = new System.Windows.Forms.TextBox();
            this.txtYKienID = new System.Windows.Forms.TextBox();
            this.lblNgayGui = new System.Windows.Forms.Label();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.lblTenSinhVien = new System.Windows.Forms.Label();
            this.lblSinhVienID = new System.Windows.Forms.Label();
            this.lblYKienID = new System.Windows.Forms.Label();
            this.txtPhanHoi = new System.Windows.Forms.TextBox();
            this.lblPhanHoi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYKien)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Location = new System.Drawing.Point(406, 358);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(506, 35);
            this.txtTimKiem.TabIndex = 27;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.Location = new System.Drawing.Point(206, 365);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(167, 21);
            this.lblTimKiem.TabIndex = 33;
            this.lblTimKiem.Text = "Tìm kiếm thông tin :\r\n";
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
            this.ngay_gui,
            this.Column1});
            this.dgvYKien.Location = new System.Drawing.Point(214, 413);
            this.dgvYKien.Name = "dgvYKien";
            this.dgvYKien.RowHeadersWidth = 62;
            this.dgvYKien.RowTemplate.Height = 25;
            this.dgvYKien.Size = new System.Drawing.Size(1105, 230);
            this.dgvYKien.TabIndex = 26;
            this.dgvYKien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYKien_CellContentClick);
            this.dgvYKien.SelectionChanged += new System.EventHandler(this.dgvYKien_SelectionChanged);
            // 
            // ykien_id
            // 
            this.ykien_id.DataPropertyName = "ykien_id";
            this.ykien_id.FillWeight = 89.31769F;
            this.ykien_id.HeaderText = "Mã ý kiến";
            this.ykien_id.MinimumWidth = 8;
            this.ykien_id.Name = "ykien_id";
            // 
            // sinhvien_id
            // 
            this.sinhvien_id.DataPropertyName = "sinhvien_id";
            this.sinhvien_id.FillWeight = 103.3671F;
            this.sinhvien_id.HeaderText = "ID sinh viên";
            this.sinhvien_id.MinimumWidth = 8;
            this.sinhvien_id.Name = "sinhvien_id";
            // 
            // ten_sinhvien
            // 
            this.ten_sinhvien.DataPropertyName = "ten_sinhvien";
            this.ten_sinhvien.FillWeight = 114.6637F;
            this.ten_sinhvien.HeaderText = "Họ và tên";
            this.ten_sinhvien.MinimumWidth = 8;
            this.ten_sinhvien.Name = "ten_sinhvien";
            // 
            // noi_dung
            // 
            this.noi_dung.DataPropertyName = "noi_dung";
            this.noi_dung.FillWeight = 101.8157F;
            this.noi_dung.HeaderText = "Nội dung";
            this.noi_dung.MinimumWidth = 8;
            this.noi_dung.Name = "noi_dung";
            // 
            // ngay_gui
            // 
            this.ngay_gui.DataPropertyName = "ngay_gui";
            this.ngay_gui.FillWeight = 95.45457F;
            this.ngay_gui.HeaderText = "Ngày gửi";
            this.ngay_gui.MinimumWidth = 8;
            this.ngay_gui.Name = "ngay_gui";
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "phan_hoi";
            this.Column1.FillWeight = 95.3813F;
            this.Column1.HeaderText = "Phản Hồi";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(867, 215);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 30);
            this.btnTimKiem.TabIndex = 25;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click_1);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(867, 174);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(120, 32);
            this.btnXoa.TabIndex = 24;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click_1);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(867, 131);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(120, 37);
            this.btnSua.TabIndex = 23;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click_1);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(867, 89);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 36);
            this.btnThem.TabIndex = 22;
            this.btnThem.Text = "Phản hồi";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click_1);
            // 
            // dtpNgayGui
            // 
            this.dtpNgayGui.Location = new System.Drawing.Point(405, 210);
            this.dtpNgayGui.Name = "dtpNgayGui";
            this.dtpNgayGui.Size = new System.Drawing.Size(428, 35);
            this.dtpNgayGui.TabIndex = 21;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoiDung.Location = new System.Drawing.Point(406, 262);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(572, 35);
            this.txtNoiDung.TabIndex = 20;
            // 
            // txtTenSinhVien
            // 
            this.txtTenSinhVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenSinhVien.Location = new System.Drawing.Point(405, 169);
            this.txtTenSinhVien.Name = "txtTenSinhVien";
            this.txtTenSinhVien.Size = new System.Drawing.Size(269, 35);
            this.txtTenSinhVien.TabIndex = 19;
            // 
            // txtSinhVienID
            // 
            this.txtSinhVienID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSinhVienID.Location = new System.Drawing.Point(405, 129);
            this.txtSinhVienID.Name = "txtSinhVienID";
            this.txtSinhVienID.Size = new System.Drawing.Size(269, 35);
            this.txtSinhVienID.TabIndex = 18;
            // 
            // txtYKienID
            // 
            this.txtYKienID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYKienID.Location = new System.Drawing.Point(405, 91);
            this.txtYKienID.Name = "txtYKienID";
            this.txtYKienID.Size = new System.Drawing.Size(269, 35);
            this.txtYKienID.TabIndex = 17;
            // 
            // lblNgayGui
            // 
            this.lblNgayGui.AutoSize = true;
            this.lblNgayGui.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayGui.Location = new System.Drawing.Point(206, 222);
            this.lblNgayGui.Name = "lblNgayGui";
            this.lblNgayGui.Size = new System.Drawing.Size(89, 21);
            this.lblNgayGui.TabIndex = 32;
            this.lblNgayGui.Text = "Ngày Gửi:";
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoiDung.Location = new System.Drawing.Point(207, 269);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(90, 21);
            this.lblNoiDung.TabIndex = 31;
            this.lblNoiDung.Text = "Nội Dung:";
            // 
            // lblTenSinhVien
            // 
            this.lblTenSinhVien.AutoSize = true;
            this.lblTenSinhVien.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSinhVien.Location = new System.Drawing.Point(206, 182);
            this.lblTenSinhVien.Name = "lblTenSinhVien";
            this.lblTenSinhVien.Size = new System.Drawing.Size(124, 21);
            this.lblTenSinhVien.TabIndex = 30;
            this.lblTenSinhVien.Text = "Tên Sinh Viên:";
            // 
            // lblSinhVienID
            // 
            this.lblSinhVienID.AutoSize = true;
            this.lblSinhVienID.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSinhVienID.Location = new System.Drawing.Point(206, 142);
            this.lblSinhVienID.Name = "lblSinhVienID";
            this.lblSinhVienID.Size = new System.Drawing.Size(115, 21);
            this.lblSinhVienID.TabIndex = 29;
            this.lblSinhVienID.Text = "Sinh Viên ID:";
            // 
            // lblYKienID
            // 
            this.lblYKienID.AutoSize = true;
            this.lblYKienID.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYKienID.Location = new System.Drawing.Point(206, 97);
            this.lblYKienID.Name = "lblYKienID";
            this.lblYKienID.Size = new System.Drawing.Size(92, 21);
            this.lblYKienID.TabIndex = 28;
            this.lblYKienID.Text = "ID Ý Kiến:";
            // 
            // txtPhanHoi
            // 
            this.txtPhanHoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhanHoi.Location = new System.Drawing.Point(406, 309);
            this.txtPhanHoi.Name = "txtPhanHoi";
            this.txtPhanHoi.Size = new System.Drawing.Size(572, 35);
            this.txtPhanHoi.TabIndex = 34;
            // 
            // lblPhanHoi
            // 
            this.lblPhanHoi.AutoSize = true;
            this.lblPhanHoi.Font = new System.Drawing.Font("Times New Roman", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanHoi.Location = new System.Drawing.Point(207, 316);
            this.lblPhanHoi.Name = "lblPhanHoi";
            this.lblPhanHoi.Size = new System.Drawing.Size(94, 21);
            this.lblPhanHoi.TabIndex = 35;
            this.lblPhanHoi.Text = "Phản Hồi :";
            // 
            // Support_Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 710);
            this.Controls.Add(this.txtPhanHoi);
            this.Controls.Add(this.lblPhanHoi);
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
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Support_Student";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hỗ Trợ Sinh Viên";
            this.Load += new System.EventHandler(this.Support_Student_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYKien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.DataGridView dgvYKien;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DateTimePicker dtpNgayGui;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.TextBox txtTenSinhVien;
        private System.Windows.Forms.TextBox txtSinhVienID;
        private System.Windows.Forms.TextBox txtYKienID;
        private System.Windows.Forms.Label lblNgayGui;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Label lblTenSinhVien;
        private System.Windows.Forms.Label lblSinhVienID;
        private System.Windows.Forms.Label lblYKienID;
        private System.Windows.Forms.TextBox txtPhanHoi;
        private System.Windows.Forms.Label lblPhanHoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ykien_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn sinhvien_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten_sinhvien;
        private System.Windows.Forms.DataGridViewTextBoxColumn noi_dung;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngay_gui;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    }
}