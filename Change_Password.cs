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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Nhom6_QuanLyKyTucXa
{
    public partial class Change_Password : Form
    {
        public Change_Password(String username)
        {
            InitializeComponent();
            currentUser = username;
            txtUserName.Text = currentUser;
            txtUserName.Enabled = false;
        }
        public String currentUser;
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPass.Text;
            string newPassword = TxtNewPassword.Text;
            string confirmPassword = txtConfirmPass.Text;

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Mật khẩu mới không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Chuỗi kết nối đến SQL Server
            string connectionString = @"Data Source=MR-DAN\MSSQLSERVER02;Initial Catalog=QLKyTucXa_Nhom6;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Kiểm tra mật khẩu hiện tại
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE username = @username AND password = @currentPassword";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@username", currentUser);
                    checkCommand.Parameters.AddWithValue("@currentPassword", currentPassword);

                    int userExists = (int)checkCommand.ExecuteScalar();

                    if (userExists == 0)
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu hiện tại không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Cập nhật mật khẩu mới
                    string updateQuery = "UPDATE TaiKhoan SET password = @newPassword WHERE username = @username";
                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCommand.Parameters.AddWithValue("@username", currentUser);

                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Đổi mật khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
