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
        

        public Payfeestaff()
        {
            InitializeComponent();
            
        }

        private void Payfeestaff_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            //conn = function.ConnectDB();
            cboTrangThai.Items.Add("DangLam");
            cboTrangThai.Items.Add("DaNghi");
            cboTrangThai.SelectedIndex = 0;
            LoadData();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            int nv_id = Convert.ToInt32(txtidnv.Text); // Lấy nv_id từ textbox

            string query = "SELECT * FROM NhanVien WHERE nv_id = @nv_id";
            using (SqlConnection conn = function.ConnectDB())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nv_id", nv_id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Hiển thị dữ liệu vào các textbox
                    txtHoten.Text = reader["ho_ten"].ToString();
                    txtCmnd.Text = reader["cmnd"].ToString();
                    txtSDT.Text = reader["so_dien_thoai"].ToString();
                    
                    // Và các textbox khác
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên với mã ID này.");
                }
            }
        }

        

        

        private void btnTraluong_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu từ các textbox
                int nv_id = Convert.ToInt32(txtidnv.Text);
                string ho_ten = txtHoten.Text;
                string cmnd = txtCmnd.Text;
                DateTime thang = dtpNgaythang.Value;
                string so_dien_thoai = txtSDT.Text;
                string trang_thai = cboTrangThai.SelectedItem.ToString();
                decimal so_tien = Convert.ToDecimal(txtTraLuong.Text);

                // Thực hiện cập nhật thông tin lương
                string updateSql = @"INSERT INTO LuongNhanVien (nv_id, ho_ten, cmnd, thang, so_dien_thoai, trang_thai, so_tien)
                             VALUES (@nv_id, @ho_ten, @cmnd, @thang, @so_dien_thoai, @trang_thai, @so_tien)";

                using (SqlConnection conn = function.ConnectDB())
                {
                    SqlCommand cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@nv_id", nv_id);
                    cmd.Parameters.AddWithValue("@ho_ten", ho_ten);
                    cmd.Parameters.AddWithValue("@cmnd", cmnd);
                    cmd.Parameters.AddWithValue("@thang", thang);
                    cmd.Parameters.AddWithValue("@so_dien_thoai", so_dien_thoai);
                    cmd.Parameters.AddWithValue("@trang_thai", trang_thai);
                    cmd.Parameters.AddWithValue("@so_tien", so_tien);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thanh toán lương thành công!");

                // Cập nhật lại DataGridView
                LoadData();
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show($"sinh da dc tra luong", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = function.ConnectDB())
                {
                    if (conn == null)
                    {
                        MessageBox.Show("Không thể kết nối cơ sở dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string sql = "SELECT * FROM LuongNhanVien";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPayfeestaff.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtidnv.Clear();
            txtHoten.Clear();
            txtCmnd.Clear();
            txtSDT.Clear();
            txtTraLuong.Clear();
            cboTrangThai.SelectedIndex = 0;  // Chọn lại trạng thái mặc định là "DangLam"
            dtpNgaythang.Value = DateTime.Now;
        }



        public void ExportFile(DataTable dataTable, string sheetName, string title)
        {
            //Tạo các đối tượng Excel

            Microsoft.Office.Interop.Excel.Application oExcel = new Microsoft.Office.Interop.Excel.Application();

            Microsoft.Office.Interop.Excel.Workbooks oBooks;

            Microsoft.Office.Interop.Excel.Sheets oSheets;

            Microsoft.Office.Interop.Excel.Workbook oBook;

            Microsoft.Office.Interop.Excel.Worksheet oSheet;

            //Tạo mới một Excel WorkBook 

            oExcel.Visible = true;

            oExcel.DisplayAlerts = false;

            oExcel.Application.SheetsInNewWorkbook = 1;

            oBooks = oExcel.Workbooks;

            oBook = (Microsoft.Office.Interop.Excel.Workbook)(oExcel.Workbooks.Add(Type.Missing));

            oSheets = oBook.Worksheets;

            oSheet = (Microsoft.Office.Interop.Excel.Worksheet)oSheets.get_Item(1);

            oSheet.Name = sheetName;

            // Tạo phần Tiêu đề
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "G1");

            head.MergeCells = true;

            head.Value2 = title;

            head.Font.Bold = true;

            head.Font.Name = "Times New Roman";

            head.Font.Size = "20";

            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // Tạo tiêu đề cột 

            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");

            cl1.Value2 = "Mã nhân viên";

            cl1.ColumnWidth = 12;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");

            cl2.Value2 = "Họ tên";

            cl2.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");

            cl3.Value2 = "CMND";
            cl3.ColumnWidth = 12.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");

            cl4.Value2 = "Tháng";

            cl4.ColumnWidth = 10.5;

            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");

            cl5.Value2 = "SĐT";

            cl5.ColumnWidth = 20.5;

            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");

            cl6.Value2 = "Trạng thái";

            cl6.ColumnWidth = 18.5;

            Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");

            cl7.Value2 = "Số tiền";

            cl7.ColumnWidth = 13.5;

            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "G3");

            rowHead.Font.Bold = true;

            // Kẻ viền

            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;

            // Thiết lập màu nền

            rowHead.Interior.ColorIndex = 6;

            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // Tạo mảng theo datatable

            object[,] arr = new object[dataTable.Rows.Count, dataTable.Columns.Count];

            //Chuyển dữ liệu từ DataTable vào mảng đối tượng

            for (int row = 0; row < dataTable.Rows.Count; row++)
            {
                DataRow dataRow = dataTable.Rows[row];

                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    arr[row, col] = dataRow[col];
                }
            }

            //Thiết lập vùng điền dữ liệu

            int rowStart = 4;

            int columnStart = 1;

            int rowEnd = rowStart + dataTable.Rows.Count - 1;

            int columnEnd = dataTable.Columns.Count;

            // Ô bắt đầu điền dữ liệu

            Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];

            // Ô kết thúc điền dữ liệu

            Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];

            // Lấy về vùng điền dữ liệu

            Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);

            //Điền dữ liệu vào vùng đã thiết lập

            range.Value2 = arr;

            // Kẻ viền

            range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;

            // Căn giữa cột mã nhân viên

            //Microsoft.Office.Interop.Excel.Range c3 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnStart];

            //Microsoft.Office.Interop.Excel.Range c4 = oSheet.get_Range(c1, c3);

            //Căn giữa cả bảng 
            oSheet.get_Range(c1, c2).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dateTable = new System.Data.DataTable();
            DataColumn col1 = new DataColumn("nv_id");
            DataColumn col2 = new DataColumn("ho_ten");
            DataColumn col3 = new DataColumn("cmnd");
            DataColumn col4 = new DataColumn("thang");
            DataColumn col5 = new DataColumn("so_dien_thoai");
            DataColumn col6 = new DataColumn("trang_thai");
            DataColumn col7 = new DataColumn("so_tien");

            dateTable.Columns.Add(col1);
            dateTable.Columns.Add(col2);
            dateTable.Columns.Add(col3);
            dateTable.Columns.Add(col4);
            dateTable.Columns.Add(col5);
            dateTable.Columns.Add(col6);
            dateTable.Columns.Add(col7);


            foreach (DataGridViewRow dgvRow in dgvPayfeestaff.Rows)
            {
                if (!dgvRow.IsNewRow && dgvRow.Cells[0].Value != null)
                {

                    DataRow dtrow = dateTable.NewRow();

                    dtrow[0] = dgvRow.Cells[0].Value;
                    dtrow[1] = dgvRow.Cells[1].Value;
                    dtrow[2] = dgvRow.Cells[2].Value;
                    dtrow[3] = dgvRow.Cells[3].Value;
                    dtrow[4] = dgvRow.Cells[4].Value;
                    dtrow[5] = dgvRow.Cells[5].Value;
                    dtrow[6] = dgvRow.Cells[6].Value;

                    dateTable.Rows.Add(dtrow);
                }
            }

            ExportFile(dateTable, "Danh sach", "DANH SÁCH THANH TOÁN LƯƠNG");


        }
    }
}
        

