using Microsoft.EntityFrameworkCore;
using SupplyManagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupplyManagement
{
    public partial class HoaDonNhap : UserControl
    {
        Logic xuly = new Logic();
        private readonly BindingList<CHITIETHDNHAP> _chiTietList = new BindingList<CHITIETHDNHAP>();
        private readonly TAIKHOAN _user;
        private Dictionary<string, string> _tempTenSP = new Dictionary<string, string>();

        public HoaDonNhap(TAIKHOAN user)
        {
            InitializeComponent();
            _user = user;

            // Đăng ký các sự kiện
            this.Load += HoaDonNhap_Load;

            // Sự kiện nút bấm
            btnAddRow.Click += btnAddRow_Click;
            btnRemoveRow.Click += btnRemoveRow_Click;
            btnSave.Click += btnSave_Click;

            // Sự kiện tra cứu theo NCC
            cbNCC.SelectedIndexChanged += cbNCC_SelectedIndexChanged;

            // Sự kiện tính toán và tra cứu
            textBox1.Leave += TextBox1_Leave;
            textBox1.KeyDown += TextBox1_KeyDown;
            textBox3.TextChanged += CalculateThanhTien;
            textBox6.TextChanged += CalculateThanhTien;

            // Định dạng chỉ cho nhập số
            textBox3.KeyPress += InputNumberOnly;
            textBox6.KeyPress += InputNumberOnly;
        }

        private void ClearInputFields()
        {
            textBox1.Clear(); // Mã SP
            textBox2.Clear(); // Tên SP
            textBox3.Clear(); // Số lượng
            textBox6.Clear(); // Đơn giá
            textBox4.Clear(); // Thành tiền (Tự tính)
            textBox5.Clear(); // Ghi chú
            textBox1.Focus(); // Đặt con trỏ về Mã SP
        }

        private async void HoaDonNhap_Load(object sender, EventArgs e)
        {
            LoadNhaCungCap();
            SetupGrid();

            // Tự động sinh Mã HDN
            txtMaHDNhap.Text = GenerateMaHDNhap();
            txtMaHDNhap.ReadOnly = true;

            textBox4.ReadOnly = true; // Thành tiền tự tính
            textBox2.ReadOnly = false; // Cho phép sửa Tên SP (trường hợp SP mới)

            dgvChiTiet.DataSource = _chiTietList;
            await LoadLoaiSanPhamAsync();

        }

        #region Sinh Mã Tự Động (HDN)
        // Giữ nguyên logic này cho MAHDNHAP
        private string GenerateMaHDNhap()
        {
            return GenerateNextCode("HDN", "MAHDNHAP");
        }
        

        private string GenerateNextCode(string prefix, string columnName)
        {
            using (var context = new MiniStoreContext())
            {
                IQueryable<string> query;

                if (columnName == "MAHDNHAP")
                {
                    query = context.HDNHAPs.Select(h => h.MAHDNHAP);
                }
                else
                {
                    return $"{prefix}1";
                }

                var allCodes = query.ToList();

                int maxNumber = 0;

                foreach (var code in allCodes)
                {
                    if (code.StartsWith(prefix) && code.Length > prefix.Length)
                    {
                        string numberPart = code.Substring(prefix.Length);

                        if (int.TryParse(numberPart, out int currentNumber))
                        {
                            if (currentNumber > maxNumber)
                            {
                                maxNumber = currentNumber;
                            }
                        }
                    }
                }

                int nextNumber = maxNumber + 1;
                return $"{prefix}{nextNumber}";
            }
        }
        #endregion

        #region Load Data và Setup UI

        private async void LoadNhaCungCap()
        {
            try
            {
                using (var context = new MiniStoreContext())
                {
                    var listNCC = await context.NHACUNGCAPs.AsNoTracking().ToListAsync();
                    cbNCC.DataSource = listNCC;
                    cbNCC.DisplayMember = "TENNCC";
                    cbNCC.ValueMember = "MANCC";
                    cbNCC.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhà cung cấp: " + ex.Message);
            }
        }

        private async void LoadGoiYSanPham(string maNCC = null)
        {
            try
            {
                using (var context = new MiniStoreContext())
                {
                    IQueryable<string> query = context.SANPHAMs.Select(s => s.MASP);

                    if (!string.IsNullOrEmpty(maNCC))
                    {
                        query = context.SANPHAMs
                                       .Where(s => s.MANCC == maNCC)
                                       .Select(s => s.MASP);
                    }

                    var listMaSP = await query.ToListAsync();

                    AutoCompleteStringCollection source = new AutoCompleteStringCollection();
                    source.AddRange(listMaSP.ToArray());

                    textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    textBox1.AutoCompleteCustomSource = source;
                }
            }
            catch { /* Bỏ qua lỗi tải gợi ý */ }
        }

        private void SetupGrid()
        {
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.Columns.Clear();

            // Định nghĩa các cột
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = "MASP", Width = 100, Name = "colMASP", ReadOnly = true });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Sản Phẩm", Name = "colTenSP", Width = 200, ReadOnly = true });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số lượng", DataPropertyName = "SOLUONGTN", Width = 100 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", DataPropertyName = "DONGIANHAP", Width = 120, DefaultCellStyle = { Format = "N0" } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", Name = "colThanhTien", Width = 150, DefaultCellStyle = { Format = "N0", Font = new Font(dgvChiTiet.Font, FontStyle.Bold) } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ghi chú", DataPropertyName = "GHICHU", Width = 200 });

            dgvChiTiet.CellFormatting += DgvChiTiet_CellFormatting;
        }

        private void DgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _chiTietList.Count) return;

            var item = _chiTietList[e.RowIndex];

            // 1. Hiển thị Thành Tiền
            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "colThanhTien")
            {
                e.Value = ((decimal)item.SOLUONGTN * item.DONGIANHAP).ToString("N0");
                e.FormattingApplied = true;
            }

            // 2. Hiển thị Tên Sản Phẩm từ Dictionary
            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "colTenSP")
            {
                if (_tempTenSP.ContainsKey(item.MASP))
                {
                    e.Value = _tempTenSP[item.MASP];
                }
                else
                {
                    e.Value = "(Chưa xác định)";
                }
                e.FormattingApplied = true;
            }
        }
        #endregion

        #region Xử lý Logic Form Nhập (Events)

        private void cbNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNCC.SelectedValue != null)
            {
                string maNCC = cbNCC.SelectedValue.ToString();
                LoadGoiYSanPham(maNCC); // Tải lại gợi ý theo NCC mới

                ClearInputFields();
            }
            else
            {
                textBox1.AutoCompleteCustomSource.Clear();
                ClearInputFields();
            }
        }

        private void TextBox1_Leave(object sender, EventArgs e)
        {
            LoadTenSanPham(textBox1.Text.Trim());
        }

        private void TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadTenSanPham(textBox1.Text.Trim());
                textBox3.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void LoadTenSanPham(string maSP)
        {
            if (string.IsNullOrEmpty(maSP)) return;

            string maNCC = cbNCC.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(maNCC))
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp trước.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                return;
            }

            using (var context = new MiniStoreContext())
            {
                var sp = context.SANPHAMs.AsNoTracking().FirstOrDefault(s => s.MASP == maSP && s.MANCC == maNCC);
                if (sp != null)
                {
                    textBox2.Text = sp.TENSP;
                }
                else
                {
                    // Nếu không tìm thấy, cho phép người dùng nhập tên mới (giả định là SP mới)
                    textBox2.Clear();
                    textBox2.Focus();
                }
            }
        }

        private void CalculateThanhTien(object sender, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out int sl) && int.TryParse(textBox6.Text, out int dg))
            {
                decimal thanhTien = (decimal)sl * dg;
                textBox4.Text = thanhTien.ToString("N0");
            }
            else
            {
                textBox4.Text = "0";
            }
        }

        private void InputNumberOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion

        #region Các nút chức năng (Add, Remove, Save)

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            // 1. Validate NCC
            if (cbNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp trước khi thêm sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNCC.Focus();
                return;
            }

            // 2. Validate chi tiết
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên sản phẩm.");
                textBox1.Focus();
                return;
            }
            // ... (Validate số lượng, đơn giá giữ nguyên) ...
            if (!int.TryParse(textBox3.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập phải là số nguyên dương.");
                textBox3.Focus();
                return;
            }
            if (!int.TryParse(textBox6.Text, out int donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá nhập không hợp lệ.");
                textBox6.Focus();
                return;
            }


            string maSP = textBox1.Text.Trim();
            string tenSP = textBox2.Text.Trim();

            // 3. Kiểm tra trùng và cộng dồn (Giữ nguyên)
            var existingItem = _chiTietList.FirstOrDefault(x => x.MASP == maSP);
            if (existingItem != null)
            {
                DialogResult dr = MessageBox.Show($"Sản phẩm '{tenSP}' (Mã: {maSP}) đã có trong danh sách. Cộng dồn số lượng?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    existingItem.SOLUONGTN += soLuong;
                    existingItem.DONGIANHAP = donGia;
                    _tempTenSP[maSP] = tenSP;

                    dgvChiTiet.Refresh();
                    ClearInputFields();
                }
                return;
            }

            // 4. Tạo mới và thêm vào List (Giữ nguyên)
            var chiTiet = new CHITIETHDNHAP
            {
                MAHDNHAP = null!,
                MASP = maSP,
                SOLUONGTN = soLuong,
                DONGIANHAP = donGia,
                GHICHU = textBox5.Text.Trim()
            };

            if (!_tempTenSP.ContainsKey(maSP))
            {
                _tempTenSP.Add(maSP, tenSP);
            }
            else
            {
                _tempTenSP[maSP] = tenSP;
            }

            _chiTietList.Add(chiTiet);
            ClearInputFields();
            textBox1.Focus();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow != null && dgvChiTiet.CurrentRow.DataBoundItem is CHITIETHDNHAP item)
            {
                _chiTietList.Remove(item);
                if (_tempTenSP.ContainsKey(item.MASP))
                {
                    _tempTenSP.Remove(item.MASP);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Validate
            if (string.IsNullOrWhiteSpace(txtMaHDNhap.Text)) { MessageBox.Show("Lỗi Mã HĐ. Vui lòng kiểm tra lại Mã HĐ Nhập."); return; }
            if (cbNCC.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Nhà cung cấp."); return; }
            if (_chiTietList.Count == 0) { MessageBox.Show("Danh sách chi tiết hóa đơn trống. Vui lòng thêm sản phẩm."); return; }

            // Dữ liệu chung
            string maHDNhap = txtMaHDNhap.Text;
            string maNCC = cbNCC.SelectedValue?.ToString() ?? throw new InvalidOperationException("Mã Nhà Cung Cấp không hợp lệ.");
            string userName = _user.USERNAME;
            DateTime ngayLap = dateTimePicker1.Value.Date;

            using (var context = new MiniStoreContext())
            {
                using (var transaction = await context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        decimal tongTienHang = 0;

                        // ** BƯỚC 1: Xử lý Sản phẩm mới (Nếu có) **
                        foreach (var item in _chiTietList)
                        {
                            tongTienHang += (decimal)item.SOLUONGTN * item.DONGIANHAP;

                            bool exists = await context.SANPHAMs.AnyAsync(s => s.MASP == item.MASP);
                            if (!exists)
                            {
                                var newProduct = new SANPHAM
                                {
                                    MASP = item.MASP,
                                    TENSP = _tempTenSP[item.MASP],
                                    GIABAN = (decimal)item.DONGIANHAP * 1.1M,
                                    DVT = "Cái",
                                    NSX = DateOnly.FromDateTime(ngayLap),
                                    SOLUONG = 0,
                                    MALOAI = "L000",
                                    MANCC = maNCC
                                };
                                await context.SANPHAMs.AddAsync(newProduct);
                            }
                        }
                        await context.SaveChangesAsync();


                        // ** BƯỚC 2: Lưu Header Hóa Đơn Nhập **
                        var hdNhap = new HDNHAP
                        {
                            MAHDNHAP = maHDNhap,
                            NGAYLAP = ngayLap,
                            MANCC = maNCC,
                            USERNAME = userName,
                            GHICHU = "Nhập hàng từ form"
                        };
                        await context.HDNHAPs.AddAsync(hdNhap);
                        await context.SaveChangesAsync();
                        context.ChangeTracker.Clear();

                        // ** BƯỚC 3: Lưu Chi Tiết Hóa Đơn Nhập **
                        foreach (var item in _chiTietList)
                        {
                            item.MAHDNHAP = hdNhap.MAHDNHAP;
                            item.THANHTIENN = item.SOLUONGTN * item.DONGIANHAP;
                            await context.CHITIETHDNHAPs.AddAsync(item);
                        }
                        await context.SaveChangesAsync();

                        
                        // ** BƯỚC 5: Cập nhật tồn kho đã bị xóa theo yêu cầu (DB xử lý) **

                        // Commit transaction
                        await transaction.CommitAsync();

                        MessageBox.Show($"Lưu phiếu nhập thành công! {maHDNhap}","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);


                        // Cập nhật Mã Công Nợ mới lên Form và Reset
                        _chiTietList.Clear();
                        _tempTenSP.Clear();
                        txtMaHDNhap.Text = GenerateMaHDNhap();
                        ClearInputFields();
                        cbNCC.SelectedIndex = -1;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        MessageBox.Show($"Lỗi khi lưu: {ex.Message}\nChi tiết: {ex.InnerException?.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void cboLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiSP.SelectedValue != null)
            {
                string maLoai = cboLoaiSP.SelectedValue.ToString();
                using (var context = new MiniStoreContext())
                {
                    var sanPhams = context.SANPHAMs
                                          .Where(s => s.MALOAI == maLoai)
                                          .Select(s => s.MASP)
                                          .ToList();

                    AutoCompleteStringCollection source = new AutoCompleteStringCollection();
                    source.AddRange(sanPhams.ToArray());

                    textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    textBox1.AutoCompleteCustomSource = source;
                }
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
        #endregion

        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}