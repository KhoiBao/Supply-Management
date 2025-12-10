using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyManagement.Models
{
    public class SanPhamHsd
    {
        public string MASP { get; set; }
        public string TENSP { get; set; }
        public string MALOAI { get; set; }
        public string TENLOAI { get; set; }
        public DateTime? NSX { get; set; }
        public DateTime? HSD { get; set; }
        public int? HSD_NGAY { get; set; }
        public int? NgayConLai { get; set; }
    }


}
