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
    public partial class QLStaff : Form
    {

        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        bool ktThem = true;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public QLStaff()
        {
            InitializeComponent();
        }


        public void ExportFile(System.Data.DataTable dataTable, string sheetName, string title)
        {
            //Tạo các đối tượng Excel

            Microsoft.Office.Interop.Excel.Application oExcel = new Microsoft.Office.Interop.Excel.Application();

            Microsoft.Office.Interop.Excel.Workbooks oBooks;

            Microsoft.Office.Interop.Excel.Sheets oSheets;

            Microsoft.Office.Interop.Excel.Workbook oBook;

            Microsoft.Office.Interop.Excel.Worksheet oSheet;

            //Tạo mới một Excel WorkBook 

            oExcel.Visible = true; // Mở Excel và hiển thị nó cho người dùng.

            oExcel.DisplayAlerts = false; // Tắt các thông báo của Excel 

            oExcel.Application.SheetsInNewWorkbook = 1; //  Chỉ tạo một sheet trong workbook mới.

            oBooks = oExcel.Workbooks; 

            oBook = (Microsoft.Office.Interop.Excel.Workbook)(oExcel.Workbooks.Add(Type.Missing)); // Tạo một workbook mới.

            oSheets = oBook.Worksheets;

            oSheet = (Microsoft.Office.Interop.Excel.Worksheet)oSheets.get_Item(1); // Lấy sheet đầu tiên trong workbook.

            oSheet.Name = sheetName; // Đặt tên cho sheet là giá trị từ tham số sheetName.

            // Tạo phần Tiêu đề từ A1 - I1
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "I1");

            head.MergeCells = true; // hợp nhất các ô từ a1 đến i1

            head.Value2 = title; // Gán tiêu đề cho vùng ô từ A1 đến I1.

            head.Font.Bold = true; // đặt chữ in đậm

            head.Font.Name = "Times New Roman"; // font chữ

            head.Font.Size = "20"; // kích thước chữ

            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter; // Căn giữa 2 tiêu đề

            // Tạo tiêu đề cột 

            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");

            cl1.Value2 = "ID"; // gán tên cột

            cl1.ColumnWidth = 12; // độ rộng của cột

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");

            cl2.Value2 = "Họ tên";

            cl2.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");

            cl3.Value2 = "Ngày sinh";
            cl3.ColumnWidth = 20.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");

            cl4.Value2 = "Giới tính";

            cl4.ColumnWidth = 10.5;

            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");

            cl5.Value2 = "Cmnd";

            cl5.ColumnWidth = 20.5;

            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");

            cl6.Value2 = "SĐT";

            cl6.ColumnWidth = 18.5;

            Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");

            cl7.Value2 = "Địa chỉ";

            cl7.ColumnWidth = 13.5;
            Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("H3", "H3");

            cl8.Value2 = "Ngày bđ";

            cl8.ColumnWidth = 18.5;

            Microsoft.Office.Interop.Excel.Range cl9 = oSheet.get_Range("I3", "I3");

            cl9.Value2 = "Lương cb";

            cl9.ColumnWidth = 13.5;

            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "I3");

            rowHead.Font.Bold = true;

            // Kẻ viền

            rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;

            // Thiết lập màu nền

            rowHead.Interior.ColorIndex = 6;

            rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // Tạo mảng theo datatable

            object[,] arr = new object[dataTable.Rows.Count, dataTable.Columns.Count];

            //Chuyển dữ liệu từ DataTable sang mảng đối tượng( Chuyển dl datatable sang thành 1 mảng 2 chiều rồi gán dữ liệu vào vùng Exel  

            for (int row = 0; row < dataTable.Rows.Count; row++)
            {
                DataRow dataRow = dataTable.Rows[row];

                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    arr[row, col] = dataRow[col];
                }
            }

            //Thiết lập vùng điền dữ liệu vào exel

            int rowStart = 4; // dữ liệu hiển thị từ dòng thứ 4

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

 

            //Căn giữa toàn bộ các bảng dữ liệu 
            oSheet.get_Range(c1, c2).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
        }


        private void btnThongKe_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dateTable = new System.Data.DataTable();
            DataColumn col1 = new DataColumn("id");
            DataColumn col2 = new DataColumn("hoten");
            DataColumn col3 = new DataColumn("ngaysinh");
            DataColumn col4 = new DataColumn("gioitinh");
            DataColumn col5 = new DataColumn("cmnd");
            DataColumn col6 = new DataColumn("sdt");
            DataColumn col7 = new DataColumn("diachi");
            DataColumn col8 = new DataColumn("ngaybd");
            DataColumn col9 = new DataColumn("luongcb");

            dateTable.Columns.Add(col1);
            dateTable.Columns.Add(col2);
            dateTable.Columns.Add(col3);
            dateTable.Columns.Add(col4);
            dateTable.Columns.Add(col5);
            dateTable.Columns.Add(col6);
            dateTable.Columns.Add(col7);
            dateTable.Columns.Add(col8);
            dateTable.Columns.Add(col9);

            foreach (DataGridViewRow dgvRow in dgvStaff.Rows)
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
                    dtrow[7] = dgvRow.Cells[7].Value;
                    dtrow[8] = dgvRow.Cells[8].Value;

                    dateTable.Rows.Add(dtrow);
                }
            }

            ExportFile(dateTable, "Danh sach", "DANH SÁCH NHÂN VIÊN ");
        }


        private void QLStaff_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            KhoaMo(true);
            laynguonDG();
        }


        public void KhoaMo(bool b)
        {
            dgvStaff.Enabled = b;
            txtidnv.ReadOnly = b;
            txtHoten.ReadOnly = b;
            txtNgaysinh.ReadOnly = b;
            txtGioitinh.ReadOnly = b;
            txtCmnd.ReadOnly = b;
            txtSDT.ReadOnly = b;
            txtDiachi.ReadOnly = b;
            txtNgaybd.ReadOnly = b;
            txtLuongcb.ReadOnly = b;

            btnThem.Enabled = b;
            btnSua.Enabled = b;
            btnXoa.Enabled = b;

            btnGhi.Enabled = !b;
            btnHuy.Enabled = !b;

        }

        public void laynguonDG()
        {
            try
            {

                sql = "SELECT * FROM NhanVien";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvStaff.DataSource = dt;
                lblThongBao.Text = "Co " + dgvStaff.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void dgvStaff_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgvStaff.RowCount > 0)
                {
                    if (e.RowIndex >= 0)
                    {
                        vt = e;
                        DataGridViewRow row = dgvStaff.Rows[e.RowIndex];
                        txtidnv.Text = row.Cells[0].Value.ToString();
                        txtHoten.Text = row.Cells[1].Value.ToString();
                        txtNgaysinh.Text = row.Cells[2].Value.ToString();
                        txtGioitinh.Text = row.Cells[3].Value.ToString();
                        txtCmnd.Text = row.Cells[4].Value.ToString();
                        txtSDT.Text = row.Cells[5].Value.ToString();
                        txtDiachi.Text = row.Cells[6].Value.ToString();
                        txtNgaybd.Text = row.Cells[7].Value.ToString();
                        txtLuongcb.Text = row.Cells[8].Value.ToString();
                    }
                }


            }
            catch (Exception ev)
            {
                MessageBox.Show("lỗi :" + ev.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void xoatrang()
        {
            txtidnv.Text = "";
            txtHoten.Text = "";
            txtNgaysinh.Text = "";
            txtGioitinh.Text = "";
            txtCmnd.Text = "";
            txtSDT.Text = "";
            txtDiachi.Text = "";
            txtDiachi.Text = "";
            txtDiachi.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xoatrang();
            ktThem = true;
            KhoaMo(false);
            txtidnv.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtidnv.Text == "") return;
            macu = txtidnv.Text;
            ktThem = false;
            KhoaMo(false);
            txtidnv.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                KhoaMo(true);
                dgvStaff_CellMouseClick(sender, vt);
            }
            catch (Exception ev) { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtidnv.Text == "") return;
            DialogResult kq = MessageBox.Show("Xóa đối tượng " + txtHoten.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                sql = "Delete from NhanVien where nv_id = N'" + txtidnv.Text + "'";
                if (conn.State != ConnectionState.Open) conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                txtidnv.Text = "";
                txtHoten.Text = "";
                txtNgaysinh.Text = "";
                txtGioitinh.Text = "";
                txtCmnd.Text = "";
                txtSDT.Text = "";
                txtDiachi.Text = "";
                txtNgaybd.Text = "";
                txtLuongcb.Text = "";
                laynguonDG();
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            if (txtidnv.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtidnv.Focus(); return;
            }
            if (txtHoten.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtHoten.Focus(); return;
            }
            if (txtNgaysinh.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNgaysinh.Focus(); return;
            }
            if (txtGioitinh.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtGioitinh.Focus(); return;
            }
            if (txtCmnd.Text == "")
            {
                MessageBox.Show("Chưa nhập loại người dùng.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtCmnd.Focus(); return;
            }
            if (txtSDT.Text == "")
            {
                MessageBox.Show("Chưa nhập ngày sinh.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSDT.Focus(); return;
            }
            if (txtDiachi.Text == "")
            {
                MessageBox.Show("Chưa nhập điểm.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDiachi.Focus(); return;
            }
            if (txtNgaybd.Text == "")
            {
                MessageBox.Show("Chưa nhập điểm.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNgaybd.Focus(); return;
            }
            if (txtLuongcb.Text == "")
            {
                MessageBox.Show("Chưa nhập điểm.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtLuongcb.Focus(); return;
            }
            if (ktThem == true)
            {
                if (ktTrungThem(txtidnv.Text) == true)
                {
                    MessageBox.Show("trùng id thêm.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (ktTrungSua(txtidnv.Text) == true)
                {
                    MessageBox.Show("trùng id sửa.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (ktThem == true)
                sql = "insert into NhanVien(nv_id,ho_ten,ngay_sinh,gioi_tinh,cmnd,so_dien_thoai,dia_chi,ngay_bat_dau,luong_co_ban) values(N'" + txtidnv.Text + "',N'" + txtHoten.Text + "',N'" + txtNgaysinh.Text + "',N'" + txtGioitinh.Text + "',N'" + txtCmnd.Text + "',N'" + txtSDT.Text + "',N'" + txtDiachi.Text + "',N'" + txtNgaybd.Text + "',N'" + txtLuongcb.Text + "')";
            else
                sql = "update NhanVien set nv_id=N'" + txtidnv.Text + "', ho_ten=N'" + txtHoten.Text + "', ngay_sinh=N'" + txtNgaysinh.Text + "', gioi_tinh=N'" + txtGioitinh.Text + "', cmnd=N'" + txtCmnd.Text + "', so_dien_thoai=N'" + txtSDT.Text + "', dia_chi=N'" + txtDiachi.Text + "', ngay_bat_dau=N'" + txtNgaybd.Text + "', luong_co_ban=N'" + txtLuongcb.Text + "' where nv_id=N'" + macu + "'";
            if (conn.State != ConnectionState.Open) conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            KhoaMo(true);
            laynguonDG();
        }

        public bool ktTrungThem(string id)
        {
            sql = "SELECT * FROM NhanVien WHERE nv_id=N'" + id + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool ktTrungSua(string id)
        {
            sql = "Select * from NhanVien where nv_id =N'" + id + "' and nv_id<> N'" + macu + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        public void TimKiem(string keyword)
        {
            try
            {
                sql = @"SELECT * FROM NhanVien 
                WHERE nv_id LIKE N'%" + keyword + @"%' 
                   OR ho_ten LIKE N'%" + keyword + @"%' 
                   OR ngay_sinh LIKE N'%" + keyword + @"%'
                   OR gioi_tinh LIKE N'%" + keyword + @"%'
                   OR cmnd LIKE N'%" + keyword + @"%'
                   OR so_dien_thoai LIKE N'%" + keyword + @"%'
                   OR dia_chi LIKE N'%" + keyword + @"%'
                   OR ngay_bat_dau LIKE N'%" + keyword + @"%'
                   OR luong_co_ban LIKE N'%" + keyword + @"%'";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvStaff.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtkeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TimKiem(keyword);
        }
    }
}
