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
    public partial class News : Form
    {
        SqlConnection conn;
        SqlDataAdapter da;
        DataTable dt;
        DataGridViewCellMouseEventArgs vt;
        string sql = "";

        public News()
        {
            InitializeComponent();
        }

        private void News_Load(object sender, EventArgs e)
        {
            this.Location = new Point(97, 170);
            conn = function.ConnectDB();
            laynguonDG();
        }

        
        public void laynguonDG()
        {
            try
            {

                sql = "SELECT * FROM ThongBao";
                da = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvNews.DataSource = dt;
                //lblThongBao.Text = "Co " + dgvNews.RowCount + " doi tuong";
            }
            catch (Exception ex)
            {
                //lblError.Text = ex.Message;
            }
        }


        private void dgvNews_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
        }


        private void dgvNews_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
