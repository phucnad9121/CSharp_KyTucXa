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
    public partial class ConfirmSV : Form
    {
        public ConfirmSV()
        {
            InitializeComponent();
        }

        private void btnLoaddata_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = function.ConnectDB())
                {
                    string query = "SELECT ma_sv, ho_ten, ngay_sinh, gioi_tinh, cmnd, so_dien_thoai, dia_chi FROM SinhVien WHERE trang_thai = 'Cho Duyet'";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSinhVien.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSinhVien.SelectedRows.Count > 0)
                {
                    string maSinhVien = dgvSinhVien.SelectedRows[0].Cells["ma_sv"].Value.ToString();

                    using (SqlConnection conn = function.ConnectDB())
                    {
                        string query = "UPDATE SinhVien SET trang_thai = 'Da Duyet' WHERE ma_sv = @ma_sv";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ma_sv", maSinhVien);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Sinh viên đã được duyệt!", "Thông báo");
                    btnLoaddata_Click(sender, e); // Tải lại danh sách sinh viên chờ duyệt
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một sinh viên để duyệt.", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi");
            }
        }
    }
}
