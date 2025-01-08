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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
//using Microsoft.Office.Interop.Excel;

namespace Nhom6_QuanLyKyTucXa
{
    public partial class QLAccount : Form
    {


        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        bool ktThem = true;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public QLAccount()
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

            cl1.Value2 = "Email";

            cl1.ColumnWidth = 12;

            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");

            cl2.Value2 = "loại người dùng";

            cl2.ColumnWidth = 25.0;

            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");

            cl3.Value2 = "username";
            cl3.ColumnWidth = 20.0;

            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");

            cl4.Value2 = "Password";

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
            DataColumn col1 = new DataColumn("nguoidungid");
            DataColumn col2 = new DataColumn("loainguoidung");
            DataColumn col3 = new DataColumn("username");
            DataColumn col4 = new DataColumn("password");

            dateTable.Columns.Add(col1);
            dateTable.Columns.Add(col2);
            dateTable.Columns.Add(col3);
            dateTable.Columns.Add(col4);
            
           
                foreach (DataGridViewRow dgvRow in dgvAccount.Rows)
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

                ExportFile(dateTable, "Danh sach", "DANH SÁCH TÀI KHOẢN ");
                

        }


        private void QLAccount_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            KhoaMo(true);
            laynguonDG();
        }

        public void KhoaMo(bool b)
        {
            dgvAccount.Enabled = b;
            txtEmail.ReadOnly = b;
            txtLoainguoidung.ReadOnly = b;
            txtUsername.ReadOnly = b;
            txtPassword.ReadOnly = b;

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

                sql = "SELECT * FROM TaiKhoan";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvAccount.DataSource = dt;
                lblThongBao.Text = "Co " + dgvAccount.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void dgvAccount_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvAccount_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgvAccount.RowCount > 0)
                {
                    if (e.RowIndex >= 0)
                    {
                        vt = e;
                        DataGridViewRow row = dgvAccount.Rows[e.RowIndex];
                        //txtTaikhoanid.Text = row.Cells[0].Value.ToString();
                        txtEmail.Text = row.Cells[0].Value.ToString();
                        txtLoainguoidung.Text = row.Cells[1].Value.ToString();
                        txtUsername.Text = row.Cells[2].Value.ToString();
                        txtPassword.Text = row.Cells[3].Value.ToString();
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
            txtEmail.Text = "";
            txtLoainguoidung.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xoatrang();
            ktThem = true;
            KhoaMo(false);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "") return;
            macu = txtEmail.Text;
            ktThem = false;
            KhoaMo(false);
            txtEmail.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                KhoaMo(true);
                dgvAccount_CellMouseClick(sender, vt);
            }
            catch (Exception ev) { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "") return;
            DialogResult kq = MessageBox.Show("Xóa đối tượng " + txtUsername.Text + " không?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                sql = "Delete from TaiKhoan where WHERE email = N'" + txtEmail.Text + "'";
                if (conn.State != ConnectionState.Open) conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                txtEmail.Text = "";
                txtLoainguoidung.Text = "";
                txtUsername.Text = "";
                txtPassword.Text = "";
                laynguonDG();
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show("Chưa nhập email.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtEmail.Focus(); return;
            }
            if (txtLoainguoidung.Text == "")
            {
                MessageBox.Show("Chưa nhập loại người dùng.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtLoainguoidung.Focus(); return;
            }
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Chưa nhập tài khoản.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtUsername.Focus(); return;
            }
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Chưa nhập mật khẩu.", "Thông Báo",
                   MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtPassword.Focus(); return;
            }
            if (ktThem == true)
            {
                if (ktTrungThem(txtEmail.Text) == true)
                {
                    MessageBox.Show("trùng email.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            else
            {
                if (ktTrungSua(txtEmail.Text) == true)
                {
                    MessageBox.Show("trùng email sửa.", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (ktThem == true)
                sql = "insert into TaiKhoan(email,loai_nguoi_dung,username,password) values(N'"  + txtEmail.Text + "',N'" + txtLoainguoidung.Text + "',N'" + txtUsername.Text + "',N'" + txtPassword.Text + "')";
            else
                sql = "UPDATE TaiKhoan SET loai_nguoi_dung = N'" + txtLoainguoidung.Text +
                  "', username = N'" + txtUsername.Text +
                  "', password = N'" + txtPassword.Text +
                  "' WHERE email = N'" + macu + "'";
            if (conn.State != ConnectionState.Open) conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            KhoaMo(true);
            laynguonDG();
        }


        public bool ktTrungThem(string email)
        {
            sql = "SELECT * FROM TaiKhoan WHERE email = N'" + email + "'";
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

        public bool ktTrungSua(string email)
        {
            sql = "Select * from TaiKhoan where email = N'" + email + "' AND email <> N'" + macu + "'";
            da = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
