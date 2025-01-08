using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyYKienSinhVien
{
    public partial class Support_Student : Form
    {
        private string connectionString = @"Server=Mr-Dan\MSSQLSERVER02;Database=QLKyTucXa_Nhom6;Trusted_Connection=True;";

        public Support_Student()
        {
            InitializeComponent();
        }

        private void Support_Student_Load(object sender, EventArgs e)
        {
            LoadData();
            SetTextBoxStates();
        }


        private void SetTextBoxStates()
        {
            // Các TextBox khác chỉ đọc
            txtYKienID.ReadOnly = true;
            txtSinhVienID.ReadOnly = true;
            txtTenSinhVien.ReadOnly = true;
            txtNoiDung.ReadOnly = true;

            // Chỉ cho phép nhập vào txtPhanHoi và txtTimKiem
            txtPhanHoi.ReadOnly = false;
            txtTimKiem.ReadOnly = false;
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


                    string query = "SELECT ykien_id, sinhvien_id, ten_sinhvien, noi_dung, ngay_gui, phan_hoi FROM YKienHoTro";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvYKien.DataSource = dt;

                        // Tùy chỉnh hiển thị
                        dgvYKien.Columns["ykien_id"].HeaderText = "Ý kiến ID";
                        dgvYKien.Columns["sinhvien_id"].HeaderText = "Mã Sinh Viên";
                        dgvYKien.Columns["ten_sinhvien"].HeaderText = "Tên Sinh Viên";
                        dgvYKien.Columns["noi_dung"].HeaderText = "Nội Dung";
                        dgvYKien.Columns["ngay_gui"].HeaderText = "Ngày Gửi";
                        //dgvYKien.Columns["phan_hoi"].HeaderText = "Phản Hồi";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void dgvYKien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvYKien.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvYKien.SelectedRows[0];
                txtYKienID.Text = row.Cells["ykien_id"].Value?.ToString();
                txtSinhVienID.Text = row.Cells["sinhvien_id"].Value?.ToString();
                txtTenSinhVien.Text = row.Cells["ten_sinhvien"].Value?.ToString();
                txtNoiDung.Text = row.Cells["noi_dung"].Value?.ToString();
                //txtPhanHoi.Text = row.Cells["phan_hoi"].Value?.ToString();
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYKienID.Text))
            {
                MessageBox.Show("Vui lòng chọn một ý kiến để phản hồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE YKienHoTro SET phan_hoi = @PhanHoi WHERE ykien_id = @YKienID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PhanHoi", txtPhanHoi.Text);
                        cmd.Parameters.AddWithValue("@YKienID", txtYKienID.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Phản hồi đã được lưu thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvYKien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string ykienId = dgvYKien.SelectedRows[0].Cells[0].Value.ToString(); // Lấy ykien_id dưới dạng chuỗi
                    conn.Open();
                    string query = "UPDATE YKienHoTro SET phan_hoi = @PhanHoi WHERE ykien_id = @YKienID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@YKienID", ykienId); // NVARCHAR(50)
                        cmd.Parameters.AddWithValue("@PhanHoi", txtPhanHoi.Text); // Ghi dữ liệu vào cột phản hồi

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Phản hồi đã được cập nhật!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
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

        private void btnTimKiem_Click_1(object sender, EventArgs e)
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

        private void dgvYKien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
