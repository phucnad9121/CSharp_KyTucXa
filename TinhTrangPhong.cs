using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Nhom6_QuanLyKyTucXa
{
    public partial class TinhTrangPhong : Form
    {
        // Chuỗi kết nối đến SQL Server
        private SqlConnection connection = new SqlConnection(@"Data Source=Mr-Dan\MSSQLSERVER02;Initial Catalog=QLKyTucXa_Nhom6;Integrated Security=True");

        public TinhTrangPhong()
        {
            InitializeComponent();
            LoadData(); // Tải dữ liệu vào DataGridView khi form khởi động
            this.Load += new EventHandler(FormTinhTrangPhong_Load);
        }

        // Phương thức tải dữ liệu từ SQL Server vào DataGridView
        private void LoadData()
        {
            
            try
            {
                // Mở kết nối
                connection.Open();

                // Truy vấn dữ liệu từ bảng Phong
                string query = "SELECT phong_id AS 'Mã phòng', ten_phong AS 'Tên phòng', suc_chua AS 'Sức chứa', so_luong_hien_tai AS 'Số lượng hiện tại', gia_phong AS 'Giá phòng', tinh_trang AS 'Tình trạng', hu_hai AS 'Hư hại' FROM Phong";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                // Gán dữ liệu vào DataGridView
                dgvPhong.DataSource = table;

                // Đóng kết nối
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        // Phương thức tải các giá trị vào ComboBox khi form khởi động
        private void FormTinhTrangPhong_Load(object sender, EventArgs e)
        {
            cboTinhTrang.Items.Add("Con Trong");
            cboTinhTrang.Items.Add("Da Full");
            cboTinhTrang.Items.Add("Bao Tri");
            cboTinhTrang.SelectedIndex = 0;
        }

        // Phương thức tìm kiếm phòng theo tên phòng
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                connection.Open();

                // Truy vấn tìm kiếm theo tên phòng
                string query = "SELECT phong_id AS 'Mã phòng', ten_phong AS 'Tên phòng', suc_chua AS 'Sức chứa', so_luong_hien_tai AS 'Số lượng hiện tại', gia_phong AS 'Giá phòng', tinh_trang AS 'Tình trạng' FROM Phong WHERE ten_phong LIKE @TenPhong";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@TenPhong", "%" + txtTimKiem.Text + "%");
                DataTable table = new DataTable();
                adapter.Fill(table);

                // Gán dữ liệu vào DataGridView
                dgvPhong.DataSource = table;

                // Đóng kết nối
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void lblHoten_Click(object sender, EventArgs e)
        {

        }

        private void btnCapNhatHuHai_Click(object sender, EventArgs e)
        {
            if (dgvPhong.SelectedRows.Count > 0)
            {
                // Lấy mã phòng và giá trị hư hại mới từ giao diện
                string phongId = dgvPhong.SelectedRows[0].Cells["Mã phòng"].Value.ToString();
                string huHai = txtHuHai.Text.Trim();

                try
                {
                    // Mở kết nối
                    connection.Open();

                    // Cập nhật cột hư hại

                    string query = "UPDATE Phong SET hu_hai = @HuHai WHERE phong_id = @PhongId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@HuHai", huHai);
                    command.Parameters.AddWithValue("@PhongId", phongId);

                    command.ExecuteNonQuery();

                    // Đóng kết nối và thông báo thành công
                    connection.Close();
                    MessageBox.Show("Cập nhật tình trạng hư hại thành công!");

                    // Tải lại dữ liệu
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phòng để cập nhật hư hại!");
            }
        }
    }
}