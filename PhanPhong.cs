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
    public partial class PhanPhong : Form
    {
        public PhanPhong()
        {
            InitializeComponent();
        }

        private void PhanPhong_Load(object sender, EventArgs e)
        {
            LoadSinhVienChuaCoPhong();
            LoadPhongTrong();
        }


        private void LoadSinhVienChuaCoPhong()
        {
            string query = "SELECT ma_sv, ho_ten, ngay_sinh, gioi_tinh, cmnd, so_dien_thoai, dia_chi FROM SinhVien WHERE phong_id IS NULL AND trang_thai = 'Da Duyet'";
            using (SqlConnection conn = function.ConnectDB())
            {
                if (conn != null) // Kiểm tra kết nối thành công
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dgvSinhVienChuaCoPhong.DataSource = dataTable;
                    }
                }
            }
        }

        private void LoadPhongTrong()
        {
            

            string query = "SELECT phong_id, ten_phong, suc_chua, so_luong_hien_tai, gia_phong FROM Phong WHERE so_luong_hien_tai < suc_chua AND tinh_trang NOT IN ('Bao Tri')";
            using (SqlConnection conn = function.ConnectDB())
            {
                if (conn != null) // Kiểm tra kết nối thành công
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dgvPhongTrong.DataSource = dataTable;
                    }
                }
            }
        }

        private void PhanPhongChoSinhVien(int maSinhVien, int phongId)
        {
            

            string checkPhongQuery = "SELECT tinh_trang FROM Phong WHERE phong_id = @phongId";
            string updateSinhVienQuery = "UPDATE SinhVien SET phong_id = @phongId WHERE ma_sv = @maSinhVien";
            string updatePhongQuery = "UPDATE Phong SET so_luong_hien_tai = so_luong_hien_tai + 1 WHERE phong_id = @phongId";

            using (SqlConnection conn = function.ConnectDB())
            {
                if (conn != null) // Kiểm tra kết nối thành công
                {
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        // Kiểm tra trạng thái của phòng
                        string tinhTrangPhong;
                        using (SqlCommand cmdCheckPhong = new SqlCommand(checkPhongQuery, conn, transaction))
                        {
                            cmdCheckPhong.Parameters.AddWithValue("@phongId", phongId);
                            tinhTrangPhong = (string)cmdCheckPhong.ExecuteScalar();
                        }

                        if (tinhTrangPhong == "Bao Tri" || tinhTrangPhong == "Da Full")
                        {
                            MessageBox.Show("Phòng đang bảo trì hoặc đã đầy, không thể phân phòng!");
                            transaction.Rollback();
                            return;
                        }

                        // Cập nhật bảng SinhVien
                        using (SqlCommand cmdSinhVien = new SqlCommand(updateSinhVienQuery, conn, transaction))
                        {
                            cmdSinhVien.Parameters.AddWithValue("@phongId", phongId);
                            cmdSinhVien.Parameters.AddWithValue("@maSinhVien", maSinhVien);
                            cmdSinhVien.ExecuteNonQuery();
                        }

                        // Cập nhật bảng Phong
                        using (SqlCommand cmdPhong = new SqlCommand(updatePhongQuery, conn, transaction))
                        {
                            cmdPhong.Parameters.AddWithValue("@phongId", phongId);
                            cmdPhong.ExecuteNonQuery();
                        }

                        // Commit giao dịch
                        transaction.Commit();
                        MessageBox.Show("Phân phòng thành công!");
                    }
                    catch (Exception ex)
                    {
                        // Rollback nếu có lỗi
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi phân phòng: " + ex.Message);
                    }
                }
            }
        }


        private void dgvPhongTrong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPhanPhong_Click(object sender, EventArgs e)
        {
            if (dgvSinhVienChuaCoPhong.SelectedRows.Count > 0 && dgvPhongTrong.SelectedRows.Count > 0)
            {
                int maSinhVien = Convert.ToInt32(dgvSinhVienChuaCoPhong.SelectedRows[0].Cells["ma_sv"].Value);
                int phongId = Convert.ToInt32(dgvPhongTrong.SelectedRows[0].Cells["phong_id"].Value);

                PhanPhongChoSinhVien(maSinhVien, phongId);

                // Tải lại dữ liệu
                LoadSinhVienChuaCoPhong();
                LoadPhongTrong();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên và phòng!");
            }
        }


    }
}
