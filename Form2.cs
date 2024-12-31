using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom6_QuanLyKyTucXa
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void phíToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void báoCáoTìnhTrạngPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void mnuComment_Click(object sender, EventArgs e)
        {
            Form1 fn = new Form1();
            fn.Show();
            this.Close();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void hỗTrợSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuQlAccount_Click_1(object sender, EventArgs e)
        {
            
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            Form1 fn = new Form1();
            fn.Show();
            this.Close();
        }

        private void mnuQLAccount_Click(object sender, EventArgs e)
        {
            QLAccount qla = new QLAccount();
            //qla.MdiParent = this;
            qla.Show();
        }

        private void mnuManagestudent_Click(object sender, EventArgs e)
        {
            QLStudent qLStudent = new QLStudent();
            qLStudent.Show();
        }

        private void mnuManagestaff_Click(object sender, EventArgs e)
        {
            QLStaff qlStaff = new QLStaff();
            

            //qlStaff.FormClosed += (s, args) => this.Show();

            //// Ẩn MainForm
            //this.Hide();

            // Hiển thị form quản lý nhân viên
            qlStaff.Show();
        }

        private void mnuPayfeestaff_Click(object sender, EventArgs e)
        {
            Payfeestaff payfeestaff = new Payfeestaff();    
            payfeestaff.Show();
        }

        private void mnuSignup_Click(object sender, EventArgs e)
        {
            ĐkyPhong signp = new ĐkyPhong();
            signp.Show();
        }

        private void mnuConfirm_Click(object sender, EventArgs e)
        {
            ConfirmSV confirmSV = new ConfirmSV();
            confirmSV.Show();
        }
    }
}
