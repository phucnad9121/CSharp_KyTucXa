using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
//using Microsoft.Office.Interop.Excel;

namespace Nhom6_QuanLyKyTucXa
{
    public partial class QLAccount : Form
    {

        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        bool ktThem = true;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public QLAccount()
        {
            InitializeComponent();


        }




        private void QLAccount_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            KhoaMo(true);
            laynguonDG();
        }

        public void KhoaMo(bool b)
        {
            dgvAccount.Enabled = b;
            txtEmail.ReadOnly = b;
            txtLoainguoidung.ReadOnly = b;
            txtUsername.ReadOnly = b;
            txtPassword.ReadOnly = b;

            btnThem.Enabled = b;
            btnSua.Enabled = b;
            btnXoa.Enabled = b;

            btnGhi.Enabled = !b;
            btnHuy.Enabled = !b;
        }
        
        public void laynguonDG()
        {
            try
            {

                sql = "SELECT * FROM TaiKhoan";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvAccount.DataSource = dt;
                lblThongBao.Text = "Co " + dgvAccount.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void dgvAccount_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvAccount_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgvAccount.RowCount > 0)
                {
                    if (e.RowIndex >= 0)
                    {
                        vt = e;

                       
                    DataGridViewRow row = dgvAccount.Rows[e.RowIndex];
                        //txtTaikhoanid.Text = row.Cells[0].Value.ToString();
                        txtEmail.Text = row.Cells[0].Value.ToString();
                        txtLoainguoidung.Text = row.Cells[1].Value.ToString();
                        txtUsername.Text = row.Cells[2].Value.ToString();
                        txtPassword.Text = row.Cells[3].Value.ToString();
                    }
                }

            }
            catch (Exception ev)
            {
                MessageBox.Show("lỗi :" + ev.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void xoatrang()
        {
            txtEmail.Text = "";
            txtLoainguoidung.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xoatrang();
            ktThem = true;
            KhoaMo(false);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "") return;
            macu = txtEmail.Text;
            ktThem = false;
            KhoaMo(false);
            txtEmail.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                KhoaMo(true);
                dgvAccount_CellMouseClick(sender, vt);
            }
            catch (Exception ev) { }
        }

        

        private void btnGhi_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show("Chưa nhập email.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtEmail.Focus(); return;
            }
            if (txtLoainguoidung.Text == "")
            {
                MessageBox.Show("Chưa nhập loại người dùng.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtLoainguoidung.Focus(); return;
            }
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Chưa nhập tài khoản.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtUsername.Focus(); return;
            }
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Chưa nhập mật khẩu.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtPassword.Focus(); return;
            }
            if (ktThem == true)
            {
                if (ktTrungThem(txtEmail.Text) == true)
                {
                    MessageBox.Show("trùng email.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (ktTrungSua(txtEmail.Text) == true)
                {
                    MessageBox.Show("trùng email sửa.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (ktThem == true)
                sql = "insert into TaiKhoan(email,loai_nguoi_dung,username,password) values(N'"  + txtEmail.Text + "',N'" + txtLoainguoidung.Text + "',N'" + txtUsername.Text + "',N'" + txtPassword.Text + "')";
            else
                sql = "UPDATE TaiKhoan SET loai_nguoi_dung = N'" + txtLoainguoidung.Text +
                  "', username = N'" + txtUsername.Text +
                  "', password = N'" + txtPassword.Text +
                  "' WHERE email = N'" + macu + "'";
            if (conn.State != ConnectionState.Open) conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            KhoaMo(true);
            laynguonDG();
        }



        public bool ktTrungThem(string email)
        {
            sql = "SELECT * FROM TaiKhoan WHERE email = N'" + email + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            { 
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ktTrungSua(string email)
        {
            sql = "Select * from TaiKhoan where email = N'" + email + "' AND email <> N'" + macu + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            //if (string.IsNullOrEmpty(keyword))
            //{
            //    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            try
            {
                sql = @"SELECT * FROM TaiKhoan
                WHERE email LIKE N'%" + keyword + @"%' 
                   OR loai_nguoi_dung LIKE N'%" + keyword + @"%' 
                   OR username LIKE N'%" + keyword + @"%'
                   OR password LIKE N'%" + keyword + @"%'";
                   
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvAccount.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "") return;
            DialogResult kq = MessageBox.Show("Xóa đối tượng " + txtUsername.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                sql = "Delete from TaiKhoan where WHERE email = N'" + txtEmail.Text + "'";
                if (conn.State != ConnectionState.Open) conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                txtEmail.Text = "";
                txtLoainguoidung.Text = "";
                txtUsername.Text = "";
                txtPassword.Text = "";
                laynguonDG();
            }
        }
    }
}





