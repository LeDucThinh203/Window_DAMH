using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangEntity
{
    public class EC_NhanVien
    {
        private string _MaNV;
        private string _TenNV;
        private string _DiaChi;
        private string _DienThoai;
        private string _HinhAnh;
        private string _TenDN;
        private string _MatKhau;
        private string _TinhTrang;

        public string MaNV { get { return _MaNV; } set { _MaNV = value; } }
        public string TenNV { get { return _TenNV; } set { _TenNV = value; } }
        public string DiaChi { get { return _DiaChi; } set { _DiaChi = value; } }
        public string DienThoai { get { return _DienThoai; } set { _DienThoai = value; } }
      
        public string TenDN { get { return _TenDN; } set { _TenDN = value; } }
        public string MatKhau { get { return _MatKhau; } set { _MatKhau = value; } }
        public string HinhAnh { get { return _HinhAnh; } set { _HinhAnh = value; } }
        public string TinhTrang { get { return _TinhTrang; } set { _TinhTrang = value; } }
    }
}
