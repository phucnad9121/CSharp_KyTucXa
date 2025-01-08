using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyYKienSinhVien
{
    public partial class YKien : Form
    {
        private string connectionString = @"Server=Mr-Dan\MSSQLSERVER02;Database=QLKyTucXa_Nhom6;Trusted_Connection=True;";

        public YKien()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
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
                    //string query = "SELECT * FROM YKienHoTro";
                    //using (SqlCommand cmd = new SqlCommand(query, conn))
                    //{
                    //    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    //    DataTable dt = new DataTable();
                    //    da.Fill(dt);
                    //    dgvYKien.DataSource = dt;


                    string query = "SELECT ykien_id, sinhvien_id, ten_sinhvien, noi_dung, ngay_gui FROM YKienHoTro";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvYKien.DataSource = dt;

                        // Tùy chỉnh hiển thị (nếu cần)
                        dgvYKien.Columns["ykien_id"].HeaderText = "Ý kiến id";
                        dgvYKien.Columns["sinhvien_id"].HeaderText = "Mã Sinh Viên";
                        dgvYKien.Columns["ten_sinhvien"].HeaderText = "Tên Sinh Viên";
                        dgvYKien.Columns["noi_dung"].HeaderText = "Nội Dung";
                        dgvYKien.Columns["ngay_gui"].HeaderText = "Ngày Gửi";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO YKienHoTro (ykien_id, sinhvien_id, ten_sinhvien, noi_dung, ngay_gui) VALUES (@YKienID, @SinhVienID, @TenSinhVien, @NoiDung, @NgayGui)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@YKienID", txtYKienID.Text);
                        cmd.Parameters.AddWithValue("@SinhVienID", txtSinhVienID.Text);
                        cmd.Parameters.AddWithValue("@TenSinhVien", txtTenSinhVien.Text);
                        cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text);
                        cmd.Parameters.AddWithValue("@NgayGui", dtpNgayGui.Value);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvYKien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs())
            {
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string ykienId = dgvYKien.SelectedRows[0].Cells[0].Value.ToString(); // Lấy ykien_id dưới dạng chuỗi
                    conn.Open();
                    string query = "UPDATE YKienHoTro SET sinhvien_id = @SinhVienID, ten_sinhvien = @TenSinhVien, noi_dung = @NoiDung, ngay_gui = @NgayGui WHERE ykien_id = @YKienID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@YKienID", ykienId); // NVARCHAR(50)
                        cmd.Parameters.AddWithValue("@SinhVienID", txtSinhVienID.Text);
                        cmd.Parameters.AddWithValue("@TenSinhVien", txtTenSinhVien.Text);
                        cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text);
                        cmd.Parameters.AddWithValue("@NgayGui", dtpNgayGui.Value);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Sửa thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvYKien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string ykienId = dgvYKien.SelectedRows[0].Cells[0].Value.ToString(); // Lấy ykien_id dưới dạng chuỗi
                    conn.Open();
                    string query = "DELETE FROM YKienHoTro WHERE ykien_id = @YKienID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@YKienID", ykienId); // NVARCHAR(50)

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM YKienHoTro WHERE sinhvien_id LIKE @SearchText OR ten_sinhvien LIKE @SearchText OR noi_dung LIKE @SearchText";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", "%" + txtTimKiem.Text + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvYKien.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy ý kiến với thông tin này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtYKienID.Text) || string.IsNullOrWhiteSpace(txtSinhVienID.Text) || string.IsNullOrWhiteSpace(txtTenSinhVien.Text) || string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }



        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
