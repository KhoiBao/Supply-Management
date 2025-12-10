using Microsoft.EntityFrameworkCore;
using SupplyManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyManagement
{
    public class Logic
    {
        public async Task<(int hetHanCount, int hetHangCount)> Counts()
        {
            using (var context = new MiniStoreContext())
            {
                // --- 1. Đếm số lượng Sắp/Đã Hết Hạn (Hết Hạn Sử Dụng) ---
                int days = 30;
                var products = await context.Database.SqlQueryRaw<SanPhamHsd>("EXEC usp_SanPhamSapHetHan @NgayHetHan = {0}", days).ToListAsync();

                int hetHanCount = products.Count;

                // --- 2. Đếm số lượng Hết Hàng (Low Stock/Out of Stock) ---
                const int lowStockGoal = 5;

                int hetHangCount = await context.V_TONKHOs.Where(p => p.SOLUONGTON.HasValue && p.SOLUONGTON.Value <= lowStockGoal).CountAsync();

                return (hetHanCount, hetHangCount);
            }
        }
        public async Task<List<LOAISANPHAM>> GetLoaiSanPham()
        {
            using (var context = new MiniStoreContext())
            {
                var loaiSanPhamList = await context.LOAISANPHAMs.ToListAsync();

                // SỬA: MALOAI là string, không phải int. Dùng null hoặc chuỗi rỗng cho "Tất cả".
                var allItem = new LOAISANPHAM { MALOAI = "", TENLOAI = "--- Tất cả Loại Hàng ---" };
                loaiSanPhamList.Insert(0, allItem);

                return loaiSanPhamList;
            }
        }

        // --- Sửa 2: Tải và Lọc Dữ liệu Tồn kho ---
        // Tham số lọc bây giờ là string
        public async Task<List<V_TONKHO>> GetInventoryData(string maLoai)
        {
            using (var context = new MiniStoreContext())
            {
                IQueryable<V_TONKHO> query = context.V_TONKHOs;

                // Lọc theo Mã Loại nếu maLoai KHÔNG phải là chuỗi rỗng ("Tất cả")
                if (!string.IsNullOrEmpty(maLoai))
                {
                    // Giả sử View V_TONKHO cũng có cột MALOAI kiểu string
                    query = query.Where(v => v.MALOAI == maLoai);
                }

                return await query.ToListAsync();
            }
        }
        public async Task<List<CHITIETHDNHAP>> GetLogNhap(DateTime? fromDate, DateTime? toDate)
        {
            using (var context = new MiniStoreContext())
            {
                IQueryable<CHITIETHDNHAP> query = context.CHITIETHDNHAPs
                    .Include(ct => ct.MAHDNHAPNavigation) // Load thông tin HD Nhập (NGAYLAP)
                    .Include(ct => ct.MASPNavigation)      // Load thông tin Sản phẩm (TENSP)
                    .AsNoTracking();

                if (fromDate.HasValue)
                {
                    // So sánh >= Ngày bắt đầu (chỉ lấy phần ngày)
                    query = query.Where(ct => ct.MAHDNHAPNavigation.NGAYLAP.Date >= fromDate.Value.Date);
                }

                if (toDate.HasValue)
                {
                    // Lấy trọn vẹn ngày cuối cùng bằng cách so sánh < Ngày tiếp theo
                    var endOfDay = toDate.Value.Date.AddDays(1);
                    query = query.Where(ct => ct.MAHDNHAPNavigation.NGAYLAP < endOfDay);
                }

                return await query
                    .OrderByDescending(ct => ct.MAHDNHAPNavigation.NGAYLAP)
                    .ToListAsync();
            }
        }
        public async Task<List<CHITIETHDBAN>> GetLogXuat(DateTime? fromDate, DateTime? toDate)
        {
            using (var context = new MiniStoreContext())
            {
                IQueryable<CHITIETHDBAN> query = context.CHITIETHDBANs
                    .Include(ct => ct.MAHDNavigation)
                    .Include(ct => ct.MAHDNavigation.NGUOIMUA) // <<< THÊM DÒNG NÀY
                    .Include(ct => ct.MASPNavigation)
                    .AsNoTracking();

                if (fromDate.HasValue)
                {
                    query = query.Where(ct => ct.MAHDNavigation.NGAYLAP.Date >= fromDate.Value.Date);
                }

                if (toDate.HasValue)
                {
                    var endOfDay = toDate.Value.Date.AddDays(1);
                    query = query.Where(ct => ct.MAHDNavigation.NGAYLAP < endOfDay);
                }

                return await query
                    .OrderByDescending(ct => ct.MAHDNavigation.NGAYLAP)
                    .ToListAsync();
            }
        }
    }
}

