namespace Nhom6_QuanLyKyTucXa
{
    partial class TinhTrangPhong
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
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvPhong = new System.Windows.Forms.DataGridView();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtHuHai = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCapNhatHuHai = new System.Windows.Forms.Button();
            this.lblthemtingtrang = new System.Windows.Forms.Label();
            this.cboTinhTrang = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(603, 88);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(192, 52);
            this.btnTimKiem.TabIndex = 5;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvPhong
            // 
            this.dgvPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhong.Location = new System.Drawing.Point(86, 227);
            this.dgvPhong.Name = "dgvPhong";
            this.dgvPhong.RowHeadersWidth = 62;
            this.dgvPhong.RowTemplate.Height = 28;
            this.dgvPhong.Size = new System.Drawing.Size(909, 287);
            this.dgvPhong.TabIndex = 3;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(310, 101);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(232, 33);
            this.txtTimKiem.TabIndex = 88;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(121, 104);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(113, 25);
            this.lblTimKiem.TabIndex = 86;
            this.lblTimKiem.Text = "Tìm Kiếm :";
            this.lblTimKiem.Click += new System.EventHandler(this.lblHoten_Click);
            // 
            // txtHuHai
            // 
            this.txtHuHai.Location = new System.Drawing.Point(310, 157);
            this.txtHuHai.Name = "txtHuHai";
            this.txtHuHai.Size = new System.Drawing.Size(232, 33);
            this.txtHuHai.TabIndex = 95;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(121, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 94;
            this.label1.Text = "Hư Hại :";
            // 
            // btnCapNhatHuHai
            // 
            this.btnCapNhatHuHai.Location = new System.Drawing.Point(603, 146);
            this.btnCapNhatHuHai.Name = "btnCapNhatHuHai";
            this.btnCapNhatHuHai.Size = new System.Drawing.Size(192, 52);
            this.btnCapNhatHuHai.TabIndex = 96;
            this.btnCapNhatHuHai.Text = "Cập Nhật Hư Hại";
            this.btnCapNhatHuHai.UseVisualStyleBackColor = true;
            this.btnCapNhatHuHai.Click += new System.EventHandler(this.btnCapNhatHuHai_Click);
            // 
            // lblthemtingtrang
            // 
            this.lblthemtingtrang.AutoSize = true;
            this.lblthemtingtrang.Location = new System.Drawing.Point(121, 47);
            this.lblthemtingtrang.Name = "lblthemtingtrang";
            this.lblthemtingtrang.Size = new System.Drawing.Size(126, 25);
            this.lblthemtingtrang.TabIndex = 90;
            this.lblthemtingtrang.Text = " Tình Trạng :";
            // 
            // cboTinhTrang
            // 
            this.cboTinhTrang.FormattingEnabled = true;
            this.cboTinhTrang.Location = new System.Drawing.Point(310, 44);
            this.cboTinhTrang.Name = "cboTinhTrang";
            this.cboTinhTrang.Size = new System.Drawing.Size(232, 33);
            this.cboTinhTrang.TabIndex = 93;
            // 
            // TinhTrangPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 562);
            this.Controls.Add(this.btnCapNhatHuHai);
            this.Controls.Add(this.txtHuHai);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboTinhTrang);
            this.Controls.Add(this.lblthemtingtrang);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.dgvPhong);
            this.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "TinhTrangPhong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TinhTrangPhong";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvPhong;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtHuHai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCapNhatHuHai;
        private System.Windows.Forms.Label lblthemtingtrang;
        private System.Windows.Forms.ComboBox cboTinhTrang;
    }
}