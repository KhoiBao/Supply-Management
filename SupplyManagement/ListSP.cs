using Microsoft.EntityFrameworkCore;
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

namespace SupplyManagement
{
    public partial class ListSP : UserControl
    {
        Logic xuly = new Logic();
        public ListSP()
        {
            InitializeComponent();
            this.Load += ListSP_Load;
        }

        private async void ListSP_Load(object? sender, EventArgs e)
        {
            await LoadSP("");
            await Counts();
            await LoadLoaiSanPhamAsync();
        }
        private async Task LoadSP(string maloai)
        {
            // Gọi hàm từ Service
            var tonKho = await xuly.GetInventoryData(maloai);

            // Cập nhật UI
            dgvSP.DataSource = tonKho;
        }
        private async Task Counts() // Dùng lại procedure hết hạn / hết hàng
        {
            // Gọi hàm từ Service để lấy kết quả
            var (hetHanCount, hetHangCount) = await xuly.Counts();

            // --- Cập nhật UI ---
            txtHetHan.Text = hetHanCount.ToString();
            txtHetHang.Text = hetHangCount.ToString();

            // Logic hiển thị nút
            button1.Visible = hetHanCount > 0 || hetHangCount > 0;
        }

        private async Task LoadLoaiSanPhamAsync()
        {
            try
            {
                var loaiSPList = await xuly.GetLoaiSanPham();

                // Gán danh sách cho ComboBox
                cboLoaiSP.DataSource = loaiSPList;
                cboLoaiSP.DisplayMember = "TENLOAI";

                // SỬA LỖI: Dùng tên thuộc tính và kiểu dữ liệu string
                cboLoaiSP.ValueMember = "MALOAI";

                // Chọn mục "Tất cả" (MALOAI = "")
                cboLoaiSP.SelectedValue = "";

                cboLoaiSP.SelectedIndexChanged += cboLoaiSP_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Loại Sản Phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Sửa 2: Xử lý sự kiện thay đổi ComboBox (Lấy giá trị string) ---
        private async void cboLoaiSP_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Lấy giá trị chuỗi (MALOAI) từ SelectedValue
            if (cboLoaiSP.SelectedValue is string maLoai)
            {
                // Gọi hàm lọc
                await LoadSP(maLoai);
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
