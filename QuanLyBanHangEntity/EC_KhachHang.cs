using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangEntity
{
    public class EC_KhachHang
    {
        private string _MaKh;
        private string _TenKH;
        private string _MaLoai;
        private string _DiaChi;
        private string _DienThoai;
        private string _TinhTrang;

        public string MaKh { get => _MaKh; set => _MaKh = value; }
        public string TenKH { get => _TenKH; set => _TenKH = value; }
        public string MaLoai { get => _MaLoai; set => _MaLoai = value; }
        public string DiaChi { get => _DiaChi; set => _DiaChi = value; }
        public string DienThoai { get => _DienThoai; set => _DienThoai = value; }
        public string TinhTrang { get => _TinhTrang; set => _TinhTrang = value; }
    }
}
