namespace Nhom6_QuanLyKyTucXa
{
    partial class PhanPhong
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
            this.dgvPhongTrong = new System.Windows.Forms.DataGridView();
            this.btnPhanPhong = new System.Windows.Forms.Button();
            this.dgvSinhVienChuaCoPhong = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ma_sv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ho_ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngay_sinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioi_tinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.so_dien_thoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dia_chi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phong_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ten_phong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.suc_chua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.so_luong_hien_tai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia_phong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongTrong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVienChuaCoPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPhongTrong
            // 
            this.dgvPhongTrong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhongTrong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhongTrong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.phong_id,
            this.ten_phong,
            this.suc_chua,
            this.so_luong_hien_tai,
            this.gia_phong});
            this.dgvPhongTrong.Location = new System.Drawing.Point(135, 375);
            this.dgvPhongTrong.Name = "dgvPhongTrong";
            this.dgvPhongTrong.RowHeadersWidth = 62;
            this.dgvPhongTrong.RowTemplate.Height = 28;
            this.dgvPhongTrong.Size = new System.Drawing.Size(1199, 239);
            this.dgvPhongTrong.TabIndex = 0;
            this.dgvPhongTrong.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhongTrong_CellContentClick);
            // 
            // btnPhanPhong
            // 
            this.btnPhanPhong.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnPhanPhong.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPhanPhong.Location = new System.Drawing.Point(616, 630);
            this.btnPhanPhong.Name = "btnPhanPhong";
            this.btnPhanPhong.Size = new System.Drawing.Size(253, 68);
            this.btnPhanPhong.TabIndex = 1;
            this.btnPhanPhong.Text = "Phân Phòng";
            this.btnPhanPhong.UseVisualStyleBackColor = false;
            this.btnPhanPhong.Click += new System.EventHandler(this.btnPhanPhong_Click);
            // 
            // dgvSinhVienChuaCoPhong
            // 
            this.dgvSinhVienChuaCoPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVienChuaCoPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinhVienChuaCoPhong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ma_sv,
            this.ho_ten,
            this.ngay_sinh,
            this.gioi_tinh,
            this.cmnd,
            this.so_dien_thoai,
            this.dia_chi});
            this.dgvSinhVienChuaCoPhong.Location = new System.Drawing.Point(135, 69);
            this.dgvSinhVienChuaCoPhong.Name = "dgvSinhVienChuaCoPhong";
            this.dgvSinhVienChuaCoPhong.RowHeadersWidth = 62;
            this.dgvSinhVienChuaCoPhong.RowTemplate.Height = 28;
            this.dgvSinhVienChuaCoPhong.Size = new System.Drawing.Size(1199, 252);
            this.dgvSinhVienChuaCoPhong.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(130, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Sinh Viên Đăng Ký Phòng :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(130, 336);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Phòng Trống :";
            // 
            // ma_sv
            // 
            this.ma_sv.DataPropertyName = "ma_sv";
            this.ma_sv.HeaderText = "Mã Sinh Viên";
            this.ma_sv.MinimumWidth = 8;
            this.ma_sv.Name = "ma_sv";
            // 
            // ho_ten
            // 
            this.ho_ten.DataPropertyName = "ho_ten";
            this.ho_ten.HeaderText = "Họ Tên";
            this.ho_ten.MinimumWidth = 8;
            this.ho_ten.Name = "ho_ten";
            // 
            // ngay_sinh
            // 
            this.ngay_sinh.DataPropertyName = "ngay_sinh";
            this.ngay_sinh.HeaderText = "Ngày Sinh";
            this.ngay_sinh.MinimumWidth = 8;
            this.ngay_sinh.Name = "ngay_sinh";
            // 
            // gioi_tinh
            // 
            this.gioi_tinh.DataPropertyName = "gioi_tinh";
            this.gioi_tinh.HeaderText = "Giới Tính";
            this.gioi_tinh.MinimumWidth = 8;
            this.gioi_tinh.Name = "gioi_tinh";
            // 
            // cmnd
            // 
            this.cmnd.DataPropertyName = "cmnd";
            this.cmnd.HeaderText = "CMND";
            this.cmnd.MinimumWidth = 8;
            this.cmnd.Name = "cmnd";
            // 
            // so_dien_thoai
            // 
            this.so_dien_thoai.DataPropertyName = "so_dien_thoai";
            this.so_dien_thoai.HeaderText = "Số Điện Thoại";
            this.so_dien_thoai.MinimumWidth = 8;
            this.so_dien_thoai.Name = "so_dien_thoai";
            // 
            // dia_chi
            // 
            this.dia_chi.DataPropertyName = "dia_chi";
            this.dia_chi.HeaderText = "Địa Chỉ";
            this.dia_chi.MinimumWidth = 8;
            this.dia_chi.Name = "dia_chi";
            // 
            // phong_id
            // 
            this.phong_id.DataPropertyName = "phong_id";
            this.phong_id.HeaderText = "ID Phòng";
            this.phong_id.MinimumWidth = 8;
            this.phong_id.Name = "phong_id";
            // 
            // ten_phong
            // 
            this.ten_phong.DataPropertyName = "ten_phong";
            this.ten_phong.HeaderText = "Tên Phòng";
            this.ten_phong.MinimumWidth = 8;
            this.ten_phong.Name = "ten_phong";
            // 
            // suc_chua
            // 
            this.suc_chua.DataPropertyName = "suc_chua";
            this.suc_chua.HeaderText = "Sức Chứa";
            this.suc_chua.MinimumWidth = 8;
            this.suc_chua.Name = "suc_chua";
            // 
            // so_luong_hien_tai
            // 
            this.so_luong_hien_tai.DataPropertyName = "so_luong_hien_tai";
            this.so_luong_hien_tai.HeaderText = "Số Lượng Hiện Tại";
            this.so_luong_hien_tai.MinimumWidth = 8;
            this.so_luong_hien_tai.Name = "so_luong_hien_tai";
            // 
            // gia_phong
            // 
            this.gia_phong.DataPropertyName = "gia_phong";
            this.gia_phong.HeaderText = "Giá Phòng";
            this.gia_phong.MinimumWidth = 8;
            this.gia_phong.Name = "gia_phong";
            // 
            // PhanPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1495, 710);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvSinhVienChuaCoPhong);
            this.Controls.Add(this.btnPhanPhong);
            this.Controls.Add(this.dgvPhongTrong);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PhanPhong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phân Phòng Cho Sinh Viên Đăng Ký";
            this.Load += new System.EventHandler(this.PhanPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongTrong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVienChuaCoPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPhongTrong;
        private System.Windows.Forms.Button btnPhanPhong;
        private System.Windows.Forms.DataGridView dgvSinhVienChuaCoPhong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ma_sv;
        private System.Windows.Forms.DataGridViewTextBoxColumn ho_ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngay_sinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioi_tinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn cmnd;
        private System.Windows.Forms.DataGridViewTextBoxColumn so_dien_thoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn dia_chi;
        private System.Windows.Forms.DataGridViewTextBoxColumn phong_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ten_phong;
        private System.Windows.Forms.DataGridViewTextBoxColumn suc_chua;
        private System.Windows.Forms.DataGridViewTextBoxColumn so_luong_hien_tai;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia_phong;
    }
}