namespace Nhom6_QuanLyKyTucXa
{
    partial class ThongBao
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
            this.txtNoidung = new System.Windows.Forms.TextBox();
            this.lblNoidung = new System.Windows.Forms.Label();
            this.lblNgaytao = new System.Windows.Forms.Label();
            this.txtidthongtin = new System.Windows.Forms.TextBox();
            this.lblidthongtin = new System.Windows.Forms.Label();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txttieude = new System.Windows.Forms.TextBox();
            this.lblTieude = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dgvThongbao = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtpNgaytao = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongbao)).BeginInit();
            this.SuspendLayout();
            // 
            // lblkeyword
            // 
            this.lblkeyword.AutoSize = true;
            this.lblkeyword.Location = new System.Drawing.Point(342, 209);
            this.lblkeyword.Name = "lblkeyword";
            this.lblkeyword.Size = new System.Drawing.Size(98, 25);
            this.lblkeyword.TabIndex = 101;
            this.lblkeyword.Text = "Từ khóa :";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(739, 201);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(154, 38);
            this.btnSearch.TabIndex = 100;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtkeyword
            // 
            this.txtkeyword.Location = new System.Drawing.Point(446, 201);
            this.txtkeyword.Name = "txtkeyword";
            this.txtkeyword.Size = new System.Drawing.Size(277, 33);
            this.txtkeyword.TabIndex = 99;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(1174, 136);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(176, 43);
            this.btnThongKe.TabIndex = 94;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // txtNoidung
            // 
            this.txtNoidung.Location = new System.Drawing.Point(575, 19);
            this.txtNoidung.Name = "txtNoidung";
            this.txtNoidung.Size = new System.Drawing.Size(318, 33);
            this.txtNoidung.TabIndex = 93;
            // 
            // lblNoidung
            // 
            this.lblNoidung.AutoSize = true;
            this.lblNoidung.Location = new System.Drawing.Point(465, 22);
            this.lblNoidung.Name = "lblNoidung";
            this.lblNoidung.Size = new System.Drawing.Size(105, 25);
            this.lblNoidung.TabIndex = 91;
            this.lblNoidung.Text = "Nội dung :";
            // 
            // lblNgaytao
            // 
            this.lblNgaytao.AutoSize = true;
            this.lblNgaytao.Location = new System.Drawing.Point(465, 86);
            this.lblNgaytao.Name = "lblNgaytao";
            this.lblNgaytao.Size = new System.Drawing.Size(104, 25);
            this.lblNgaytao.TabIndex = 90;
            this.lblNgaytao.Text = "Ngày tạo :";
            // 
            // txtidthongtin
            // 
            this.txtidthongtin.Location = new System.Drawing.Point(208, 23);
            this.txtidthongtin.Name = "txtidthongtin";
            this.txtidthongtin.Size = new System.Drawing.Size(232, 33);
            this.txtidthongtin.TabIndex = 89;
            // 
            // lblidthongtin
            // 
            this.lblidthongtin.AutoSize = true;
            this.lblidthongtin.Location = new System.Drawing.Point(68, 23);
            this.lblidthongtin.Name = "lblidthongtin";
            this.lblidthongtin.Size = new System.Drawing.Size(135, 25);
            this.lblidthongtin.TabIndex = 88;
            this.lblidthongtin.Text = "ID Thông tin :";
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Location = new System.Drawing.Point(1067, 217);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(110, 25);
            this.lblThongBao.TabIndex = 87;
            this.lblThongBao.Text = "Số bản ghi ";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(136, 217);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(134, 25);
            this.lblError.TabIndex = 86;
            this.lblError.Text = "Thông báo lỗi";
            // 
            // txttieude
            // 
            this.txttieude.Location = new System.Drawing.Point(208, 83);
            this.txttieude.Name = "txttieude";
            this.txttieude.Size = new System.Drawing.Size(232, 33);
            this.txttieude.TabIndex = 82;
            // 
            // lblTieude
            // 
            this.lblTieude.AutoSize = true;
            this.lblTieude.Location = new System.Drawing.Point(68, 83);
            this.lblTieude.Name = "lblTieude";
            this.lblTieude.Size = new System.Drawing.Size(91, 25);
            this.lblTieude.TabIndex = 78;
            this.lblTieude.Text = "Tiêu đề :";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(969, 80);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(176, 43);
            this.btnSua.TabIndex = 77;
            this.btnSua.Text = "Sửa thông tin";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(969, 139);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 43);
            this.btnXoa.TabIndex = 76;
            this.btnXoa.Text = "Xóa thông tin";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnGhi
            // 
            this.btnGhi.Location = new System.Drawing.Point(1174, 20);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(176, 43);
            this.btnGhi.TabIndex = 75;
            this.btnGhi.Text = "Ghi thông tin";
            this.btnGhi.UseVisualStyleBackColor = true;
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(1174, 77);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(176, 43);
            this.btnHuy.TabIndex = 74;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(969, 23);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(176, 43);
            this.btnThem.TabIndex = 73;
            this.btnThem.Text = "Thêm thông tin";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dgvThongbao
            // 
            this.dgvThongbao.AllowUserToAddRows = false;
            this.dgvThongbao.AllowUserToDeleteRows = false;
            this.dgvThongbao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongbao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvThongbao.Location = new System.Drawing.Point(141, 245);
            this.dgvThongbao.Name = "dgvThongbao";
            this.dgvThongbao.ReadOnly = true;
            this.dgvThongbao.RowHeadersWidth = 62;
            this.dgvThongbao.RowTemplate.Height = 28;
            this.dgvThongbao.Size = new System.Drawing.Size(1067, 313);
            this.dgvThongbao.TabIndex = 72;
            this.dgvThongbao.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStaff_CellContentClick);
            this.dgvThongbao.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvThongbao_CellMouseClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "thongbao_id";
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 150;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "tieu_de";
            this.Column2.HeaderText = "Tiêu đề";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 200;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "noi_dung";
            this.Column3.HeaderText = "Nội dung";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 300;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "ngay_tao";
            this.Column4.HeaderText = "Ngày tạo";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 160;
            // 
            // dtpNgaytao
            // 
            this.dtpNgaytao.Location = new System.Drawing.Point(575, 83);
            this.dtpNgaytao.Name = "dtpNgaytao";
            this.dtpNgaytao.Size = new System.Drawing.Size(318, 33);
            this.dtpNgaytao.TabIndex = 102;
            // 
            // ThongBao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1359, 599);
            this.Controls.Add(this.dtpNgaytao);
            this.Controls.Add(this.lblkeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtkeyword);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtNoidung);
            this.Controls.Add(this.lblNoidung);
            this.Controls.Add(this.lblNgaytao);
            this.Controls.Add(this.txtidthongtin);
            this.Controls.Add(this.lblidthongtin);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.txttieude);
            this.Controls.Add(this.lblTieude);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnGhi);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvThongbao);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ThongBao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ThongBao";
            this.Load += new System.EventHandler(this.ThongBao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongbao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblkeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtkeyword;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.TextBox txtNoidung;
        private System.Windows.Forms.Label lblNoidung;
        private System.Windows.Forms.Label lblNgaytao;
        private System.Windows.Forms.TextBox txtidthongtin;
        private System.Windows.Forms.Label lblidthongtin;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TextBox txttieude;
        private System.Windows.Forms.Label lblTieude;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvThongbao;
        private System.Windows.Forms.DateTimePicker dtpNgaytao;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
    }
}