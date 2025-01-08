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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            cboUsertype.Items.Add("Admin");
            cboUsertype.Items.Add("NhanVien");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ các TextBox
            string email = txtEmail.Text.Trim();
            string loaiNguoiDung = cboUsertype.SelectedItem?.ToString();
            string username = txtTenTaiKhoan.Text.Trim();
            string password = txtMatKhau.Text.Trim();
            string confirmPassword = txtXNMK.Text.Trim();

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(loaiNguoiDung) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kết nối cơ sở dữ liệu
            string connectionString = "Data Source=Mr-Dan\\MSSQLSERVER02;Initial Catalog=QLKyTucXa_Nhom6;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Kiểm tra trùng lặp email và username
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE email = @Email OR username = @Username";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", email);
                        checkCmd.Parameters.AddWithValue("@Username", username);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Email hoặc tên đăng nhập đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Thêm dữ liệu vào bảng TaiKhoan
                    string insertQuery = @"INSERT INTO TaiKhoan (email, loai_nguoi_dung, username, password)
                                VALUES (@Email, @LoaiNguoiDung, @Username, @Password)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Email", email);
                        insertCmd.Parameters.AddWithValue("@LoaiNguoiDung", loaiNguoiDung);
                        insertCmd.Parameters.AddWithValue("@Username", username);
                        insertCmd.Parameters.AddWithValue("@Password", password);

                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Sau khi đăng ký thành công, có thể làm trống các TextBox hoặc đóng form
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Đăng ký thất bại. Vui lòng thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
