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

    public partial class StatisticFeeRoom : Form
    {
        private string connectionString = @"Data Source=Mr-Dan\MSSQLSERVER02;Initial Catalog=QLKyTucXa_Nhom6;Integrated Security=True;";

        public StatisticFeeRoom()
        {
            InitializeComponent();
        }

        private void StatisticFeeRoom_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM ThanhToanPhong";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPayfeeroom.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void TinhTongTien()
        {
            try
            {
                if (int.TryParse(txtSoDien.Text, out int soDien) &&
                    int.TryParse(txtSoNuoc.Text, out int soNuoc) &&
                    int.TryParse(txtGiaPhong.Text, out int giaPhong))
                {
                    int tienDien = soDien * 2500; // Đơn giá điện: 2500 VNĐ/kWh
                    int tienNuoc = soNuoc * 25000; // Đơn giá nước: 25000 VNĐ/m³
                    int tongTien = giaPhong + tienDien + tienNuoc;

                    // Hiển thị tổng tiền lên TextBox
                    txtTongTien.Text = tongTien.ToString("N0"); // Format tiền với dấu ngăn cách
                }
                else
                {
                    txtTongTien.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính toán: " + ex.Message);
            }
        }

 


        private void btnThanhToan_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhongID.Text) || cboThang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập mã phòng và chọn tháng thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                UPDATE ThanhToanPhong 
                SET TrangThaiThanhToan = 'Đã thanh toán', NgayThanhToan = GETDATE() 
                WHERE phong_id = @phong_id AND Thang = @Thang";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@phong_id", txtPhongID.Text);
                        cmd.Parameters.AddWithValue("@Thang", cboThang.SelectedItem.ToString());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thanh toán thành công!");
                            LoadData(); // Tải lại dữ liệu
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu thanh toán cho tháng này!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thanh toán: " + ex.Message);
                }
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT * FROM ThanhToanPhong 
                WHERE phong_id LIKE @SearchText AND Thang = @Thang";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", "%" + txtPhongID.Text + "%");
                        cmd.Parameters.AddWithValue("@Thang", cboThang.SelectedItem);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPayfeeroom.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy dữ liệu cho tháng này!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
                }
            }



        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            if (cboThang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tháng thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                INSERT INTO ThanhToanPhong 
                (phong_id, ten_phong, gia_phong, SoDien, SoNuoc, TongTien, TrangThaiThanhToan, NgayThanhToan, Thang)
                VALUES 
                (@phong_id, @ten_phong, @gia_phong, @SoDien, @SoNuoc, @TongTien, @TrangThaiThanhToan, GETDATE(), @Thang)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        int giaPhong = Convert.ToInt32(txtGiaPhong.Text);
                        int soDien = int.Parse(txtSoDien.Text);
                        int soNuoc = int.Parse(txtSoNuoc.Text);
                        int tienDien = soDien * 2500;
                        int tienNuoc = soNuoc * 25000;
                        int tongTien = giaPhong + tienDien + tienNuoc;

                        cmd.Parameters.AddWithValue("@phong_id", txtPhongID.Text);
                        cmd.Parameters.AddWithValue("@ten_phong", txtTenPhong.Text);
                        cmd.Parameters.AddWithValue("@gia_phong", giaPhong);
                        cmd.Parameters.AddWithValue("@SoDien", soDien);
                        cmd.Parameters.AddWithValue("@SoNuoc", soNuoc);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        cmd.Parameters.AddWithValue("@TrangThaiThanhToan", "Chưa thanh toán");
                        cmd.Parameters.AddWithValue("@Thang", cboThang.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Lưu thành công!");
                        LoadData(); // Tải lại dữ liệu
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
                }
            }
        }

        private void txtSoDien_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void txtSoNuoc_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void LuuThongTinThanhToan()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO ThanhToanPhong (phong_id, ten_phong, gia_phong, SoDien, SoNuoc, TongTien, TrangThaiThanhToan, NgayThanhToan) " +
                                   "VALUES (@phong_id, @ten_phong, @gia_phong, @SoDien, @SoNuoc, @TongTien, @TrangThaiThanhToan, @NgayThanhToan)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@phong_id", txtPhongID.Text);
                        cmd.Parameters.AddWithValue("@ten_phong", txtTenPhong.Text);
                        cmd.Parameters.AddWithValue("@gia_phong", Convert.ToDecimal(txtGiaPhong.Text));
                        cmd.Parameters.AddWithValue("@SoDien", int.Parse(txtSoDien.Text));
                        cmd.Parameters.AddWithValue("@SoNuoc", int.Parse(txtSoNuoc.Text));
                        cmd.Parameters.AddWithValue("@TongTien", Convert.ToDecimal(txtTongTien.Text));
                        cmd.Parameters.AddWithValue("@TrangThaiThanhToan", "Chưa thanh toán"); // Trạng thái mặc định
                        cmd.Parameters.AddWithValue("@NgayThanhToan", DBNull.Value); // Ngày thanh toán chưa có

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Lưu thông tin thanh toán thành công!");
                        LoadData(); // Load lại dữ liệu vào DataGridView
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPhongID.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phòng!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSoDien.Text) || !int.TryParse(txtSoDien.Text, out _))
            {
                MessageBox.Show("Số điện phải là số nguyên hợp lệ!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSoNuoc.Text) || !int.TryParse(txtSoNuoc.Text, out _))
            {
                MessageBox.Show("Số nước phải là số nguyên hợp lệ!");
                return false;
            }
            return true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhongID.Text) || cboThang.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập mã phòng và chọn tháng thanh toán cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa thông tin thanh toán cho phòng này?", "Xóa thông tin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = @"
                    DELETE FROM ThanhToanPhong 
                    WHERE phong_id = @phong_id AND Thang = @Thang";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@phong_id", txtPhongID.Text);
                            cmd.Parameters.AddWithValue("@Thang", cboThang.SelectedItem.ToString());

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Xóa thông tin thanh toán thành công!");
                                LoadData(); // Tải lại dữ liệu
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy dữ liệu thanh toán để xóa!");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message);
                    }
                }
            }
        }

        private void txtPhongID_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPhongID.Text) && cboThang.SelectedIndex != -1)
            {
                LoadPhongDetails(txtPhongID.Text, cboThang.SelectedItem.ToString());
            }
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPhongID.Text) && cboThang.SelectedIndex != -1)
            {
                LoadPhongDetails(txtPhongID.Text, cboThang.SelectedItem.ToString());
            }
        }

        private void LoadPhongDetails(string phongID, string thang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT ten_phong, gia_phong 
                FROM Phong
                WHERE phong_id = @phong_id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@phong_id", phongID);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            txtTenPhong.Text = reader["ten_phong"].ToString();
                            txtGiaPhong.Text = reader["gia_phong"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lấy dữ liệu phòng: " + ex.Message);
                }
            }
        }
    }
}