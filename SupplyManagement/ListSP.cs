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

        // Bổ sung: Biến lưu trữ toàn bộ danh sách sản phẩm (đã lọc theo loại SP, nhưng chưa lọc theo tìm kiếm)
        private List<V_TONKHO> _fullInventoryList;

        public ListSP()
        {
            InitializeComponent();
            this.Load += ListSP_Load;

            // Bổ sung: Gán sự kiện cho chức năng tìm kiếm
            // Vui lòng kiểm tra tên: txtTimKiem và btnTimKiem trong Designer
            btnTimKiem.Click += btnTimKiem_Click;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            btnViewListHSD.Click += btnViewListHSD_Click;
        }

        private async void ListSP_Load(object? sender, EventArgs e)
        {
            // Thiết lập ComboBox trước
            await LoadLoaiSanPhamAsync();

            // Load sản phẩm ban đầu (mặc định là "" = Tất cả)
            await LoadSP("");

            // Thực hiện đếm hết hạn/hết hàng (không thay đổi)
            await Counts();
        }

        // --- SỬA HÀM LoadSP: Lưu trữ dữ liệu và gọi DisplayData ---
        private async Task LoadSP(string maloai)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Gọi hàm từ Service để lấy dữ liệu (đã lọc theo loại SP)
                _fullInventoryList = await xuly.GetInventoryData(maloai);

                // Hiển thị dữ liệu lên DataGridView và cập nhật tổng số
                DisplayData(_fullInventoryList);

                // Bổ sung: Xóa nội dung tìm kiếm cũ khi chuyển loại SP
                if (txtTimKiem != null)
                {
                    txtTimKiem.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // --- CHỨC NĂNG TÌM KIẾM ---
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
                e.SuppressKeyPress = true; // Ngăn tiếng "bíp" khi nhấn Enter
            }
        }

        private void PerformSearch()
        {
            if (_fullInventoryList == null) return;

            string searchText = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                // Nếu thanh tìm kiếm trống, hiển thị lại toàn bộ danh sách hiện tại
                DisplayData(_fullInventoryList);
                return;
            }

            // Lọc dữ liệu ngay trên danh sách đã tải (_fullInventoryList)
            var filteredList = _fullInventoryList.Where(p =>
                (p.TENSP != null && p.TENSP.ToLower().Contains(searchText)) || // Tìm theo Tên SP
                (p.MASP != null && p.MASP.ToLower().Contains(searchText))      // Tìm theo Mã SP
            ).ToList();

            DisplayData(filteredList);
        }

        // --- HÀM Count & LoadLoaiSanPham (Không thay đổi) ---
        private async Task Counts() // Dùng lại procedure hết hạn / hết hàng
        {
            try
            {
                var (hetHanCount, hetHangCount) = await xuly.Counts();

                txtHetHan.Text = hetHanCount.ToString();
                txtHetHang.Text = hetHangCount.ToString();

                btnViewListHSD.Visible = hetHanCount > 0 || hetHangCount > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đếm sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadLoaiSanPhamAsync()
        {
            try
            {
                var loaiSPList = await xuly.GetLoaiSanPham();

                cboLoaiSP.DataSource = loaiSPList;
                cboLoaiSP.DisplayMember = "TENLOAI";
                cboLoaiSP.ValueMember = "MALOAI";

                // Anti-Nhập cho người dùng :))))
                cboLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
                cboLoaiSP.SelectedValue = -1;

                // Cơ chế chống lặp gây chồng
                cboLoaiSP.SelectedIndexChanged -= cboLoaiSP_SelectedIndexChanged;
                cboLoaiSP.SelectedIndexChanged += cboLoaiSP_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Loại Sản Phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void cboLoaiSP_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboLoaiSP.SelectedValue is string maLoai)
            {
                await LoadSP(maLoai);
            }
        }

        private void DisplayData(List<V_TONKHO> dataToDisplay)
        {
            dgvSP.DataSource = dataToDisplay;

            if (txtCountSP != null)
            {
                txtCountSP.Text = dataToDisplay.Count.ToString();
            }
        }

        private async void btnViewListHSD_Click(object sender, EventArgs e)
        {
            
        }
        

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {

        }
    }
}