using SupplyManagement.Models;
using System;
using System.Windows.Forms;

namespace SupplyManagement
{
    public partial class Form1 : Form
    {
        private readonly TAIKHOAN _user; // thêm dòng này

        // constructor mặc định cho Visual Designer
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load1(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        // constructor nhận user sau khi đăng nhập
        public Form1(TAIKHOAN user) : this()
        {
            _user = user;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            lblWelcome.Text = $"Xin chào, {_user.USERNAME} ({_user.MAROLENavigation.MOTA})";

            ApplyPermission();

            LoadUserControl(new ListSP());
        }

        //  Hàm chung để load UserControl
        private void LoadUserControl(UserControl control)
        {
            ContentPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            ContentPanel.Controls.Add(control);
        }

        private void btnSP_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new ListSP());
        }

        private void btnTaoHoaDon_Click(object sender, EventArgs e)
        {
            var uc = new HoaDonNhap(_user);
            LoadUserControl(uc);
        }

        private void ApplyPermission()
        {
            switch (_user.MAROLE)
            {
                case "ADMIN":
                    // full quyền
                    break;

                case "NHANVIEN":

                    break;

                case "QUANLY":

                    break;
            }
        }

        private void btnLogNhap_Click(object sender, EventArgs e)
        {
            LoadUserControl(new LogNhapXuat());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new HoaDonXuat(_user));
        }
    }
}
