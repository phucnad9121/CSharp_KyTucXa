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
    public partial class Payfeestaff : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        string sql = "";

        public Payfeestaff()
        {
            InitializeComponent();
            LoadData();
        }

        private void Payfeestaff_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            LoadData();
        }

        

        private void LoadData()
        {
            
                try
                {
                    conn.Open(); // Mở kết nối
                    string query = "SELECT * FROM LuongNhanVien"; // Câu lệnh SQL lấy tất cả dữ liệu
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn)) // Bộ lấy dữ liệu
                    {
                        DataTable dt = new DataTable(); // Tạo bảng tạm trong bộ nhớ
                        da.Fill(dt); // Đổ dữ liệu từ SQL vào bảng tạm
                        dgvPayfeestaff.DataSource = dt; // Gán dữ liệu từ bảng tạm lên DataGridView
                    }
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi nếu có
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidnv.Text))
            {
                MessageBox.Show("Vui lòng nhập ID để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM LuongNhanVien WHERE nv_id = @nv_id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nv_id", txtidnv.Text);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtHoten.Text = reader["ho_ten"].ToString();
                                txtSDT.Text = reader["so_dien_thoai"].ToString();
                                txtCmnd.Text = reader["cmnd"].ToString();
                                txtTrangthai.Text = reader["trang_thai"].ToString();
                                dtpNgaythang.Value = DateTime.Parse(reader["thang"].ToString());

                                btnTraluong.Enabled = true;
                                btnClear.Enabled = true;
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy nhân viên với ID này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }

        

        private void btThem_Click(object sender, EventArgs e)
        {

        }

        private void btSua_Click(object sender, EventArgs e)
        {

        }

        private void btXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnTraluong_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidnv.Text) || string.IsNullOrWhiteSpace(txtTraLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập ID và số lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
                try
                {
                    conn.Open();
                    string query = "UPDATE LuongNhanVien SET so_tien = @so_tien WHERE nv_id = @nv_id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nv_id", txtidnv.Text);
                        cmd.Parameters.AddWithValue("@so_tien", txtTraLuong.Text);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Trả lương thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên để trả lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }

        
    }
}
        

