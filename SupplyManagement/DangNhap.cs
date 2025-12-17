
using SupplyManagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;


namespace SupplyManagement
{
    public partial class DangNhap : Form
    {
        private readonly MiniStoreContext _context = new MiniStoreContext();

        public DangNhap()
        {
            InitializeComponent();
            this.btnLogin.Click += btnLogin_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // Ẩn mật khẩu khi khởi động
            txtPassword.PasswordChar = '*';
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                // Hiện mật khẩu
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                // Ẩn mật khẩu lại
                txtPassword.PasswordChar = '●';
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Tìm tài khoản và load vai trò kèm theo

            var account = await _context.TAIKHOANs.Include(t => t.MAROLENavigation).FirstOrDefaultAsync(t => t.USERNAME == username && t.PASSWORD == password);

            if (account == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo");
                return;
            }

            else if (account.TRANGTHAI?.ToString() == "Khóa") // TRANGTHAI.TOSTRING() is the correct answer to see whether account is locked
            {
                MessageBox.Show("Tài khoản này đã bị khóa!");
                return;
            }

            // Nếu đăng nhập thành công
            MessageBox.Show($"Chào mừng {account.USERNAME} ({account.MAROLENavigation.MOTA})");

            // Truyền tài khoản sang Form chính
            Form1 main = new Form1(account);
            main.Show();
            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Phải chịu!");
        }
    }
}

