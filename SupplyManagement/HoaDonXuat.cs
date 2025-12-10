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
    public partial class HoaDonXuat : UserControl
    {
        private readonly BindingList<CHITIETHDNHAP> _chiTietList = new BindingList<CHITIETHDNHAP>();
        private readonly TAIKHOAN _user;


        public HoaDonXuat(TAIKHOAN user)
        {
            InitializeComponent();

            // BỔ SUNG: Cần gán lại sự kiện Click cho các nút
            btnAddRow.Click += btnAddRow_Click;
            btnRemoveRow.Click += btnRemoveRow_Click;
            btnSave.Click += btnSave_Click;

            this.Load += HoaDonXuat_Load;
            _user = user;
            dgvChiTietXuat.CellEndEdit += dgvChiTietXuat_CellEndEdit;
            dgvChiTietXuat.DataError += dgvChiTietXuat_DataError;
        }

        private string GenerateMaHDNhap()
        {
            using (var context = new MiniStoreContext()) // Dùng context cục bộ
            {
                var maxId = context.HDNHAPs.Max(h => h.MAHDNHAP);
                int count = 1;
                if (!string.IsNullOrEmpty(maxId) && maxId.StartsWith("HDN") && int.TryParse(maxId.Substring(3), out int currentCount))
                {
                    count = currentCount + 1;
                }
                return $"HDN{count:D4}";
            }
        }

        private async void HoaDonXuat_Load(object sender, EventArgs e)
        {
            await LoadNhaCungCapAsync();
            await SetupGridAsync(); // Đổi thành async để load Sản phẩm từ DB
            txtMaHDXuat.Text = GenerateMaHDNhap();

            dgvChiTietXuat.DataSource = _chiTietList;
        }

        private async Task LoadNhaCungCapAsync()
        {
            using (var context = new MiniStoreContext()) // Dùng context cục bộ
            {
                cbNCC.DataSource = await context.NHACUNGCAPs.AsNoTracking().ToListAsync();
                cbNCC.DisplayMember = "TENNCC";
                cbNCC.ValueMember = "MANCC";
            }
        }

        private async Task SetupGridAsync() // Đổi thành async
        {
            dgvChiTietXuat.AutoGenerateColumns = false;
            dgvChiTietXuat.Columns.Clear();

            using (var context = new MiniStoreContext()) // Dùng context cục bộ
            {
                var sanPhamList = await context.SANPHAMs // Chuyển sang sử dụng await/async
                    .Select(s => new { s.MASP, s.TENSP })
                    .AsNoTracking()
                    .ToListAsync();

                var colSP = new DataGridViewComboBoxColumn
                {
                    HeaderText = "Mã Sản phẩm", // Hiển thị Mã sản phẩm
                    DataPropertyName = "MASP",
                    DataSource = sanPhamList,
                    DisplayMember = "MASP", // Hiển thị MASP trong ComboBox
                    ValueMember = "MASP",
                    Width = 150,
                    Name = "colMASP",
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
                };
                dgvChiTietXuat.Columns.Add(colSP);
            }


            dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên Sản phẩm",
                DataPropertyName = "TENSP",
                Width = 150,
                Name = "colTENSP"
            });

            dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Số lượng xuất",
                DataPropertyName = "SOLUONGTN",
                Width = 120,
                Name = "colSOLUONGTN"
            });

            dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn giá nhập",
                DataPropertyName = "DONGIANHAP",
                Width = 120,
                Name = "colDONGIANHAP"
            });

            dgvChiTietXuat.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ghi chú",
                DataPropertyName = "GHICHU",
                Width = 180,
                Name = "colGHICHU"
            });
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            // Logic thêm dòng mới đã đúng
            _chiTietList.Add(new CHITIETHDNHAP());
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvChiTietXuat.CurrentRow != null && dgvChiTietXuat.CurrentRow.DataBoundItem is CHITIETHDNHAP item)
            {
                // Logic xóa dòng đã đúng
                _chiTietList.Remove(item);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            dgvChiTietXuat.EndEdit();

            if (string.IsNullOrWhiteSpace(txtMaHDXuat.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu xuất.");
                return;
            }

            if (cbNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.");
                return;
            }

            // Dùng GetValueOrDefault() để xử lý trường hợp null (an toàn hơn)
            var validChiTietList = _chiTietList
                                    .Where(ct => !string.IsNullOrWhiteSpace(ct.MASP) && ct.SOLUONGTN > 0 && ct.DONGIANHAP >= 0)
                                    .ToList();

            if (validChiTietList.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào hợp lệ (chọn SP, SL > 0) để nhập.");
                return;
            }

            var hd = new HDNHAP
            {
                MAHDNHAP = txtMaHDXuat.Text.Trim(),
                NGAYLAP = DateTime.Now,
                MANCC = cbNCC.SelectedValue?.ToString() ?? string.Empty,
                USERNAME = "admin"
            };

            // TẠO CONTEXT MỚI CHO MỖI LẦN LƯU (Đã làm đúng)
            using (var context = new MiniStoreContext())
            {
                using (var tran = await context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        await context.HDNHAPs.AddAsync(hd);

                        foreach (var ct in validChiTietList)
                        {
                            ct.MAHDNHAP = hd.MAHDNHAP;
                            await context.CHITIETHDNHAPs.AddAsync(ct);
                        }

                        // LƯU Ý: Nếu CHITIETHDNHAP có trường tự động tăng (Identity),
                        // không cần AddAsync() mà chỉ cần gán MAHDNHAP và thêm vào Context.
                        // Hiện tại code đang gọi AddAsync(), EF sẽ tự gán các giá trị.

                        await context.SaveChangesAsync();
                        await tran.CommitAsync();

                        MessageBox.Show("✅ Lưu hóa đơn nhập thành công!");

                        _chiTietList.Clear();
                        txtMaHDXuat.Text = GenerateMaHDNhap();
                    }
                    catch (Exception ex)
                    {
                        await tran.RollbackAsync();
                        MessageBox.Show($"❌ Lỗi khi lưu: {ex.Message}");
                    }
                }
            }
        }

        private void dgvChiTietXuat_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            return;
            if (e.ColumnIndex == dgvChiTietXuat.Columns["colMASP"].Index && e.RowIndex >= 0)
            {
                var masp = dgvChiTietXuat.Rows[e.RowIndex].Cells["colMASP"].Value?.ToString();

                if (!string.IsNullOrEmpty(masp))
                {
                    using (var context = new MiniStoreContext()) // Dùng context cục bộ
                    {
                        var sp = context.SANPHAMs.AsNoTracking().FirstOrDefault(s => s.MASP == masp);

                        if (sp != null)
                        {
                            _chiTietList[e.RowIndex].MASP = masp;
                            dgvChiTietXuat.Rows[e.RowIndex].Cells["colTENSP"].Value = sp.TENSP;
                            // Bổ sung: Refresh để hiển thị TENSP ngay lập tức
                            dgvChiTietXuat.RefreshEdit();
                        }
                    }
                }
            }
        }

        private void dgvChiTietXuat_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Context == DataGridViewDataErrorContexts.Commit)
            {
                MessageBox.Show("Dữ liệu nhập vào không hợp lệ. Vui lòng kiểm tra lại Số lượng hoặc Đơn giá.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.ThrowException = false;
            }
        }
    }
}
