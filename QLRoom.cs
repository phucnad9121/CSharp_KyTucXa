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
    public partial class QLRoom : Form
    {

        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        bool ktThem = true;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public QLRoom()
        {
            InitializeComponent();
        }

        private void QLRoom_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            KhoaMo(true);
            laynguonDG();
        }

        public void KhoaMo(bool b)
        {
            dgvRoom.Enabled = b;
            txtMaphong.ReadOnly = b;
            txtTenphong.ReadOnly = b;
            txtSucchua.ReadOnly = b;
            txtSoluong.ReadOnly = b;
            txtGiaphong.ReadOnly = b;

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

                sql = "SELECT * FROM Phong";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvRoom.DataSource = dt;
                lblThongBao.Text = "Co " + dgvRoom.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }



        }

        private void dgvRoom_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgvRoom.RowCount > 0)
                {
                    if (e.RowIndex >= 0)
                    {
                        vt = e;
                        DataGridViewRow row = dgvRoom.Rows[e.RowIndex];
                        txtMaphong.Text = row.Cells[0].Value.ToString();
                        txtTenphong.Text = row.Cells[1].Value.ToString();
                        txtSucchua.Text = row.Cells[2].Value.ToString();
                        txtSoluong.Text = row.Cells[3].Value.ToString();
                        txtGiaphong.Text = row.Cells[4].Value.ToString();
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
            txtMaphong.Text = "";
            txtTenphong.Text = "";
            txtSucchua.Text = "";
            txtSoluong.Text = "";
            txtGiaphong.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xoatrang();
            ktThem = true;
            
            KhoaMo(false);
            txtMaphong.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaphong.Text == "") return;
            macu = txtMaphong.Text;
            ktThem = false;
            
            KhoaMo(false);
            txtMaphong.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                KhoaMo(true);
                dgvRoom_CellMouseClick(sender, vt);
            }
            catch (Exception ev) { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaphong.Text == "") return;
            DialogResult kq = MessageBox.Show("Xóa đối tượng " + txtMaphong.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                sql = "Delete from Phong where phong_id = N'" + txtMaphong.Text + "'";
                if (conn.State != ConnectionState.Open) conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                txtMaphong.Text = "";
                txtTenphong.Text = "";
                txtSucchua.Text = "";
                txtSoluong.Text = "";
                txtGiaphong.Text = "";
                laynguonDG();
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            if (txtMaphong.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtMaphong.Focus(); return;
            }
            if (txtTenphong.Text == "")
            {
                MessageBox.Show("Chưa nhập id.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtTenphong.Focus(); return;
            }
            if (int.TryParse(txtSucchua.Text, out int sucChua) && sucChua > 10)
            {
                MessageBox.Show("Bạn có chắc chắn muốn sửa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }

            if (txtSucchua.Text == "")
            {
                MessageBox.Show("Chưa nhập loại người dùng.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSucchua.Focus(); return;
            }
            if (txtSoluong.Text == "")
            {
                MessageBox.Show("Chưa nhập ngày sinh.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSoluong.Focus(); return;
            }
            if (txtGiaphong.Text == "")
            {
                MessageBox.Show("Chưa nhập điểm.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtGiaphong.Focus(); return;
            }
            if (ktThem == true)
            {
                if (ktTrungThem(txtMaphong.Text) == true)
                {
                    MessageBox.Show("trùng id thêm.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (ktTrungSua(txtMaphong.Text) == true)
                {
                    MessageBox.Show("trùng id sửa.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (ktThem == true)
            {
                if (string.IsNullOrWhiteSpace(txtMaphong.Text)) // Đảm bảo phong_id không trống
                {
                    MessageBox.Show("Chưa nhập mã phòng.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtMaphong.Focus();
                    return;
                }
                if (ktTrungThem(txtMaphong.Text) == true)
                {
                    MessageBox.Show("Trùng ID khi thêm.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                sql = "INSERT INTO Phong(phong_id, ten_phong, suc_chua, so_luong_hien_tai, gia_phong) VALUES (@phong_id, @ten_phong, @suc_chua, @so_luong_hien_tai, @gia_phong)";
            }
            else
            {
                sql = "UPDATE Phong SET ten_phong=@ten_phong, suc_chua=@suc_chua, so_luong_hien_tai=@so_luong_hien_tai, gia_phong=@gia_phong WHERE phong_id=@phong_id";
            }

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@phong_id", txtMaphong.Text);  // Thêm phong_id
                cmd.Parameters.AddWithValue("@ten_phong", txtTenphong.Text);
                cmd.Parameters.AddWithValue("@suc_chua", txtSucchua.Text);
                cmd.Parameters.AddWithValue("@so_luong_hien_tai", txtSoluong.Text);
                cmd.Parameters.AddWithValue("@gia_phong", Convert.ToDecimal(txtGiaphong.Text));
                cmd.ExecuteNonQuery();
            }


            KhoaMo(true);
            laynguonDG();
        }

        public bool ktTrungThem(string id)
        {
            sql = "SELECT * FROM Phong WHERE phong_id=N'" + id + "'";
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
            sql = "Select * from Phong where phong_id =N'" + id + "' and phong_id<> N'" + macu + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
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

            cl1.Value2 = "Mã phòng";

            cl1.ColumnWidth = 12;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");

            cl2.Value2 = "Tên Phòng";

            cl2.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");

            cl3.Value2 = "Sức Chứa";
            cl3.ColumnWidth = 12.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");

            cl4.Value2 = "Số lượng hiện tại";

            cl4.ColumnWidth = 10.5;

            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");

            cl5.Value2 = "Gia Phong";

            cl5.ColumnWidth = 20.5;

            

            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "E3");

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
            DataColumn col1 = new DataColumn("phong_id");
            DataColumn col2 = new DataColumn("ten_phong");
            DataColumn col3 = new DataColumn("suc_chua");
            DataColumn col4 = new DataColumn("so_luong_hien_tai");
            DataColumn col5 = new DataColumn("gia_phong");


            dateTable.Columns.Add(col1);
            dateTable.Columns.Add(col2);
            dateTable.Columns.Add(col3);
            dateTable.Columns.Add(col4);
            dateTable.Columns.Add(col5);


            foreach (DataGridViewRow dgvRow in dgvRoom.Rows)
            {
                if (!dgvRow.IsNewRow && dgvRow.Cells[0].Value != null)
                {
                    DataRow dtrow = dateTable.NewRow();

                    dtrow[0] = dgvRow.Cells[0].Value;
                    dtrow[1] = dgvRow.Cells[1].Value;
                    dtrow[2] = dgvRow.Cells[2].Value;
                    dtrow[3] = dgvRow.Cells[3].Value;
                    dtrow[4] = dgvRow.Cells[4].Value;


                    dateTable.Rows.Add(dtrow);
                }
            }

            ExportFile(dateTable, "Phong", "DANH SÁCH PHÒNG");
        }

        private void dgvRoom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void TimKiem(string keyword)
        {
            try
            {
                sql = @"SELECT * FROM Phong 
                WHERE phong_id LIKE N'%" + keyword + @"%' 
                   OR ten_phong LIKE N'%" + keyword + @"%' 
                   OR suc_chua LIKE N'%" + keyword + @"%'
                   OR so_luong_hien_tai LIKE N'%" + keyword + @"%'
                   OR gia_phong LIKE N'%" + keyword + @"%'";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);
                dgvRoom.DataSource = dt;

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
