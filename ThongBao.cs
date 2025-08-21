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
    public partial class ThongBao : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        bool ktThem = true;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public ThongBao()
        {
            InitializeComponent();
            
        }

        private void ThongBao_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            KhoaMo(true);
            laynguonDG();
        }

        public void KhoaMo(bool b)
        {
            dgvThongbao.Enabled = b;
            txtidthongtin.ReadOnly = b;
            txttieude.ReadOnly = b;
            txtNoidung.ReadOnly = b;
            dtpNgaytao.Enabled = !b;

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

                sql = "SELECT * FROM ThongBao";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvThongbao.DataSource = dt;
                lblThongBao.Text = "Co " + dgvThongbao.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void dgvStaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvThongbao_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgvThongbao.RowCount > 0)
                {
                    if (e.RowIndex >= 0)
                    {
                        vt = e;
                        DataGridViewRow row = dgvThongbao.Rows[e.RowIndex];
                        txtidthongtin.Text = row.Cells[0].Value.ToString();
                        txttieude.Text = row.Cells[1].Value.ToString();
                        txtNoidung.Text = row.Cells[2].Value.ToString();
                        dtpNgaytao.Text = row.Cells[3].Value.ToString();
                        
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
            txtidthongtin.Text = "";
            txttieude.Text = "";
            txtNoidung.Text = "";
            dtpNgaytao.Text = "";
            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xoatrang();
            ktThem = true;
            KhoaMo(false);
            txtidthongtin.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtidthongtin.Text == "") return;
            macu = txtidthongtin.Text;
            ktThem = false;
            KhoaMo(false);
            txtidthongtin.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                KhoaMo(true);
                dgvThongbao_CellMouseClick(sender, vt);
            }
            catch (Exception ev) { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtidthongtin.Text == "") return;
            DialogResult kq = MessageBox.Show("Xóa thông báo " + txttieude.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                sql = "Delete from ThongBao where thongbao_id = N'" + txtidthongtin.Text + "'";
                if (conn.State != ConnectionState.Open) conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                txtidthongtin.Text = "";
                txttieude.Text = "";
                txtNoidung.Text = "";
                dtpNgaytao.Text = "";
                laynguonDG();
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            if (txtidthongtin.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtidthongtin.Focus(); return;
            }
            if (txttieude.Text == "")
            {
                MessageBox.Show("Chưa nhập tieude.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txttieude.Focus(); return;
            }
            if (txtNoidung.Text == "")
            {
                MessageBox.Show("Chưa nhập noi dung .", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNoidung.Focus(); return;
            }
            if (dtpNgaytao.Value.ToString("yyyy-MM-dd") == "")
            {
                MessageBox.Show("Chưa nhập ngay tao.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                dtpNgaytao.Focus(); return;
            }
            if (ktThem == true)
            {
                if (ktTrungThem(txtidthongtin.Text) == true)
                {
                    MessageBox.Show("trùng id thêm.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (ktTrungSua(txtidthongtin.Text) == true)
                {
                    MessageBox.Show("trùng id sửa.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (ktThem == true)
                sql = "insert into ThongBao(thongbao_id,tieu_de,noi_dung,ngay_tao) values(N'" + txtidthongtin.Text + "',N'" + txttieude.Text + "',N'" + txtNoidung.Text + "',N'" + dtpNgaytao.Value.ToString("yyyy-MM-dd") + "')";
            else
                sql = "UPDATE ThongBao SET thongbao_id = N'" + txtidthongtin.Text + "', " +"tieu_de = N'" + txttieude.Text + "', " + "noi_dung = N'" + txtNoidung.Text + "', " +"ngay_tao = N'" + dtpNgaytao.Value.ToString("yyyy-MM-dd") + "' " +"WHERE thongbao_id = N'" + macu + "'"; // macu là giá trị của thongbao_id
            if (conn.State != ConnectionState.Open) conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            KhoaMo(true);
            laynguonDG();
        }

        public bool ktTrungThem(string id)
        {
            sql = "SELECT * FROM ThongBao WHERE thongbao_id=N'" + id + "'";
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
            sql = "Select * from ThongBao where thongbao_id =N'" + id + "' and thongbao_id<> N'" + macu + "'";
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
                sql = @"SELECT * FROM ThongBao 
                WHERE thongbao_id LIKE N'%" + keyword + @"%' 
                   OR tieu_de LIKE N'%" + keyword + @"%' 
                   OR noi_dung LIKE N'%" + keyword + @"%'
                   OR ngay_tao LIKE N'%" + keyword + @"%'";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvThongbao.DataSource = dt;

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


        public void ExportFile(System.Data.DataTable dataTable, string sheetName, string title)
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "E1");

            head.MergeCells = true;

            head.Value2 = title;

            head.Font.Bold = true;

            head.Font.Name = "Times New Roman";

            head.Font.Size = "20";

            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

            // Tạo tiêu đề cột 

            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");

            cl1.Value2 = "ID Thông Báo";

            cl1.ColumnWidth = 12;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");

            cl2.Value2 = "Tiêu Đề";

            cl2.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");

            cl3.Value2 = "Nội Dung";
            cl3.ColumnWidth = 20.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");

            cl4.Value2 = "Ngày Tạo";

            cl4.ColumnWidth = 10.5;

            

            //Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");

            //cl6.Value2 = "Số điện thoại";

            //cl6.ColumnWidth = 18.5;

            //Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");

            //cl7.Value2 = "Địa chỉ";

            //cl7.ColumnWidth = 13.5;

            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "D3");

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
            DataColumn col1 = new DataColumn("thongbao_id");
            DataColumn col2 = new DataColumn("tieu_de");
            DataColumn col3 = new DataColumn("noi_dung");
            DataColumn col4 = new DataColumn("ngay_tao");

            dateTable.Columns.Add(col1);
            dateTable.Columns.Add(col2);
            dateTable.Columns.Add(col3);
            dateTable.Columns.Add(col4);


            foreach (DataGridViewRow dgvRow in dgvThongbao.Rows)
            {
                if (!dgvRow.IsNewRow && dgvRow.Cells[0].Value != null)
                {

                    DataRow dtrow = dateTable.NewRow();

                    dtrow[0] = dgvRow.Cells[0].Value;
                    dtrow[1] = dgvRow.Cells[1].Value;
                    dtrow[2] = dgvRow.Cells[2].Value;
                    dtrow[3] = dgvRow.Cells[3].Value;

                    dateTable.Rows.Add(dtrow);
                }
            }

            ExportFile(dateTable, "Danh sach thong bao", "DANH SÁCH THÔNG BÁO ");
        }

       
    }
}
