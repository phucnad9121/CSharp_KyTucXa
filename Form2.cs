using QuanLyYKienSinhVien;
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

        private string currentUser;
        private string userType;
        public Form2(string _usertype,string username)
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            //MessageBox.Show($"UserType: {_usertype}");
            userType = _usertype;
            //this.userType = userType;

            this.currentUser = username;
            PhanQuyenNguoiDung();
        }

        private void PhanQuyenNguoiDung()
        {
            // Phân quyền cho Admin, Nhân viên, Sinh viên
            if (userType == "Admin")
            {
                // Admin có thể sử dụng tất cả các chức năng
                QuyenAdmin();
            }
            else if (userType == "NhanVien")
            {
                // Nhân viên không thể truy cập Danh mục Quản lý và Sinh viên
                QuyenNhanVien();
            }
            
        }

        private void QuyenAdmin()
        {
            // Mở tất cả các menu
            mnuManage.Visible = true;
            mnuStaff.Visible = true;
           
        }

        private void QuyenNhanVien()
        {
            // Disable Danh mục Quản lý và Sinh viên
            mnuManage.Visible = false;
            
        }

        

        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void phíToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuStatisticFeeRoom_Click(object sender, EventArgs e)
        {
            StatisticFeeRoom statisticFeeRoom = new StatisticFeeRoom();
            statisticFeeRoom.Show();
        }



        private void mnuNews_Click(object sender, EventArgs e)
        {
            News news = new News();
            news.Show();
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
            this.Close(); 
            Form1 fn = new Form1();
            fn.Show();
            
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

        

        private void mnuConfirm_Click(object sender, EventArgs e)
        {
            ConfirmSV confirmSV = new ConfirmSV();
            confirmSV.Show();
        }

        private void mnuQLRoom_Click_1(object sender, EventArgs e)
        {
            QLRoom qlroom = new QLRoom();   
            qlroom.Show();
        }

        private void mnuPhanPhong_Click(object sender, EventArgs e)
        {
            PhanPhong phanPhong = new PhanPhong();
            phanPhong.Show();
        }

        private void mnuNotification_Click(object sender, EventArgs e)
        {
            ThongBao thongBao = new ThongBao();
            thongBao.Show();
        }

        private void toolStripContainer5_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void mnuSignuproom_Click(object sender, EventArgs e)
        {
            ĐkyPhong signp = new ĐkyPhong();
            signp.Show();
        }

        private void mnuManage_Click(object sender, EventArgs e)
        {

        }

        private void mnuChangepass_Click(object sender, EventArgs e)
        {
            Change_Password changePassword = new Change_Password(currentUser);
            changePassword.ShowDialog();
            
        }

        private void mnuOpinion_Click(object sender, EventArgs e)
        {
            YKien YK = new YKien();
            YK.Show();

        }

        private void mnuDiagram_Click(object sender, EventArgs e)
        {
            SoDoPhong phong = new SoDoPhong();
            phong.Show();
        }

        private void mnuSupport_Click(object sender, EventArgs e)
        {
            //Support_Student ss = new Support_Student();
            //ss.Show();
        }

        private void mnuStatusroom_Click(object sender, EventArgs e)
        {
            TinhTrangPhong tinhTrangPhong = new TinhTrangPhong();
            tinhTrangPhong.Show();
        }

        private void mnuSupportStudent_Click_1(object sender, EventArgs e)
        {

            Support_Student ss = new Support_Student();
            ss.Show();
        }
    }
}
