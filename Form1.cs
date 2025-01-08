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

namespace Nhom6_QuanLyKyTucXa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtAccount.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tài khoản", "Thông báo");
                txtAccount.Focus();
                return;
            }
            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mật khẩu", "Thông báo");
                txtPassword.Focus();
                return;
            } // kiểm tra dữ liệu nhập vào với các trường có bị trống không

            string connectionString = @"Data Source=Mr-Dan\MSSQLSERVER02;Initial Catalog=QLKyTucXa_Nhom6;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open(); // mở kết nối đến cơ sở dl

                    // Truy vấn để kiểm tra tài khoản và mật khẩu
                    string query = "SELECT loai_nguoi_dung FROM TaiKhoan WHERE username = @Username AND password = @Password"; // Truy vấn sẽ kiểm tra xem có tài khoản nào có tên đăng nhập (username) và mật khẩu (password) trùng khớp hay không.
                    using (SqlCommand cmd = new SqlCommand(query, conn)) // kết nối câu lệnh conn và query
                    {
                        cmd.Parameters.AddWithValue("@Username", txtAccount.Text.Trim()); // loại bỏ khoảng trắng giữa đầu và cuối 
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                        string userType = (string)cmd.ExecuteScalar();

                        if (userType != null)
                        {
                            // Đăng nhập thành công
                            MessageBox.Show("Đăng nhập thành công", "Thông báo");
                            // Ẩn form hiện tại
                            this.Hide();
                            Form2 f = new Form2(userType, txtAccount.Text.Trim()); // Chuyển loại người dùng


                            f.ShowDialog(); // hiển thị form 2 
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác", "Thông báo");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn có chắc chắn muốn thoát không ?", "Xác nhận", MessageBoxButtons.YesNo);
            if (thoat == DialogResult.Yes) // bien nguoi dung luu duoi dang hop thoai
            {
                Close();
            }
            if (thoat == DialogResult.No)
                MessageBox.Show("Mời bạn tiếp tục đăng nhập", "Thông báo");
        }

        private void chkSave_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblsignup_Click(object sender, EventArgs e)
        {
            Register register = new Register();
            register.ShowDialog();
        }

        private void lblquenmk_Click(object sender, EventArgs e)
        {
            Forget_Password forget_Password = new Forget_Password();
            forget_Password.ShowDialog();
        }


    }
}
