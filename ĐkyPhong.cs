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
    public partial class ĐkyPhong : Form
    {
        public ĐkyPhong()
        {
            InitializeComponent();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = function.ConnectDB())
                {
                    string query = "INSERT INTO SinhVien (ma_sv, ho_ten, ngay_sinh, gioi_tinh, cmnd, so_dien_thoai, dia_chi) " +
                                   "VALUES (@ma_sv, @ho_ten, @ngay_sinh, @gioi_tinh, @cmnd, @so_dien_thoai, @dia_chi)"; // chèn dữ liệu vào bảng
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma_sv", txtMasv.Text); // tham số được thay thế bằng các gtri ng dùng nhập vào trong các  textbox
                    cmd.Parameters.AddWithValue("@ho_ten", txtHoten.Text);
                    cmd.Parameters.AddWithValue("@ngay_sinh", txtNgaysinh.Text);
                    cmd.Parameters.AddWithValue("@gioi_tinh", txtGioitinh.Text);
                    cmd.Parameters.AddWithValue("@cmnd", txtCmnd.Text);
                    cmd.Parameters.AddWithValue("@so_dien_thoai", txtSDT.Text);
                    cmd.Parameters.AddWithValue("@dia_chi", txtDiachi.Text);

                    cmd.ExecuteNonQuery(); // thực thi câu lệnh sql khi nó không trả về gì
                }

                MessageBox.Show("Đăng ký thành công!", "Thông báo");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi");
            }
        }

        private void ĐkyPhong_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170); // giúp form được đặt tại 1 vị trí cụ thể là 97,170 khi mở

        }
    }
}
