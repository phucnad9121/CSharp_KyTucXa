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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtAccount.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tài khoản", "Thông báo");
                txtAccount.Focus();
                return;
            }
            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mật khẩu", "Thông báo");
                txtPassword.Focus();
                return;
            }

            if (txtAccount.Text == "admin" && txtPassword.Text == "123")
            {
                MessageBox.Show("Đăng nhập thành công", "Thông báo");
                this.Hide();
                Form2 f = new Form2();
                f.ShowDialog();
                this.Close();

            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác", "Thông báo");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn có chắc chắn muốn thoát không ?", "Xác nhận", MessageBoxButtons.YesNo);
            if (thoat == DialogResult.Yes)
            {
                Close();
            }
            if (thoat == DialogResult.No)
                MessageBox.Show("Mời bạn tiếp tục đăng nhập", "Thông báo");
        }

        private void chkSave_CheckedChanged(object sender, EventArgs e)
        {

        }
    }


}
