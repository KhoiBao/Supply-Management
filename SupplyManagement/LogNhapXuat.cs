using SupplyManagement.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace SupplyManagement
{
    public partial class LogNhapXuat : UserControl
    {
        private readonly Logic _logic = new Logic();

        public LogNhapXuat()
        {
            InitializeComponent();

            this.Load += LogNhapXuat_Load;
            
            btnFilter.Click += btnFilter_Click; 

            SetupGrids();
        }

        private async void LogNhapXuat_Load(object sender, EventArgs e)
        {
            // Thiết lập mặc định: 30 ngày gần nhất
            dtpToDate.Value = DateTime.Now;
            dtpFromDate.Value = DateTime.Now.AddDays(-30);

            await LoadLogsAsync();
        }

        private async void btnFilter_Click(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private async Task LoadLogsAsync()
        {
            DateTime? fromDate = dtpFromDate?.Value.Date;
            DateTime? toDate = dtpToDate?.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Lỗi Lọc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                var loadNhapTask = _logic.GetLogNhap(fromDate, toDate);
                var loadXuatTask = _logic.GetLogXuat(fromDate, toDate);

                await Task.WhenAll(loadNhapTask, loadXuatTask);

                // 1. Gán dữ liệu cho bảng Nhập (dgvNhap)
                dgvNhap.DataSource = loadNhapTask.Result
                    .Select(ct => new
                    {
                        NgayLap = ct.MAHDNHAPNavigation.NGAYLAP,
                        MaPhieu = ct.MAHDNHAP,
                        TenNCC = ct.MAHDNHAPNavigation.MANCCNavigation != null ? ct.MAHDNHAPNavigation.MANCCNavigation.TENNCC : "N/A",
                        MaSP = ct.MASP,
                        TenSP = ct.MASPNavigation.TENSP,
                        SLNhap = ct.SOLUONGTN,
                        DonGiaNhap = ct.DONGIANHAP,
                        GhiChu = ct.GHICHU
                    })
                    .ToList();

                // 2. Gán dữ liệu cho bảng Xuất (dgvXuat)
                dgvXuat.DataSource = loadXuatTask.Result
                    .Select(ct => new
                    {
                        NgayLap = ct.MAHDNavigation.NGAYLAP,
                        MaPhieu = ct.MAHD,
                        TenKH = ct.MAHDNavigation.NGUOIMUA != null ? ct.MAHDNavigation.NGUOIMUA.HOTEN : "Khách lẻ",
                        MaSP = ct.MASP,
                        TenSP = ct.MASPNavigation.TENSP,
                        SLXuat = ct.SOLUONG,
                        DonGiaXuat = ct.DONGIA
                    })
                    .ToList();

                // Cấu hình hiển thị DataGridView
                UpdateGridHeaders(dgvNhap, "Nhap");
                UpdateGridHeaders(dgvXuat, "Xuat");

                if (tabControl1 != null && tabControl1.TabPages.Count >= 2)
                {
                    tabControl1.TabPages[0].Text = $"Danh sách hóa đơn nhập (Tổng: {dgvNhap.RowCount})";
                    tabControl1.TabPages[1].Text = $"Danh sách hóa đơn xuất (Tổng: {dgvXuat.RowCount})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải Log: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void SetupGrids()
        {
            if (dgvNhap != null)
            {
                dgvNhap.AutoGenerateColumns = true;
                dgvNhap.ReadOnly = true;
                dgvNhap.AllowUserToAddRows = false;
            }
            if (dgvXuat != null)
            {
                dgvXuat.AutoGenerateColumns = true;
                dgvXuat.ReadOnly = true;
                dgvXuat.AllowUserToAddRows = false;
            }
        }

        private void UpdateGridHeaders(DataGridView dgv, string type)
        {
            if (dgv == null || dgv.Columns.Count == 0) return;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            if (type == "Nhap")
            {
                dgv.Columns["NgayLap"].HeaderText = "Ngày Nhập";
                dgv.Columns["MaPhieu"].HeaderText = "Mã HD Nhập";
                dgv.Columns["TenNCC"].HeaderText = "Nhà Cung Cấp";
                dgv.Columns["MaSP"].HeaderText = "Mã SP";
                dgv.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                dgv.Columns["SLNhap"].HeaderText = "Số Lượng Nhập";
                dgv.Columns["DonGiaNhap"].HeaderText = "Đơn Giá Nhập";
                dgv.Columns["GhiChu"].HeaderText = "Ghi Chú";

                dgv.Columns["SLNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
            }
            else if (type == "Xuat")
            {
                dgv.Columns["NgayLap"].HeaderText = "Ngày Bán";
                dgv.Columns["MaPhieu"].HeaderText = "Mã HD Bán";
                dgv.Columns["TenKH"].HeaderText = "Khách Hàng";
                dgv.Columns["MaSP"].HeaderText = "Mã SP";
                dgv.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                dgv.Columns["SLXuat"].HeaderText = "Số Lượng Bán";
                dgv.Columns["DonGiaXuat"].HeaderText = "Đơn Giá Bán";

                if (dgv.Columns.Contains("SLXuat"))
                {
                    dgv.Columns["SLXuat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgv.Columns.Contains("DonGiaXuat"))
                {
                    dgv.Columns["DonGiaXuat"].DefaultCellStyle.Format = "N0";
                }
            }
        }
    }
}