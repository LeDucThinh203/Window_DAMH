using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangEntity
{
    public class EC_ChiTietHoaDon
    {
        private string _MaHD;
        private string _MaHang;
        private string _SoLuong;
        private string _DonGia;
        private string _ThanhTien;

        public string MaHD { get { return _MaHD; } set { _MaHD = value; } }
        public string MaHang { get { return _MaHang; } set { _MaHang = value; } }
        public string SoLuong { get { return _SoLuong; } set { _SoLuong = value; } }
        public string DonGia { get { return _DonGia; } set { _DonGia = value; } }
        public string ThanhTien { get { return _ThanhTien; } set { _ThanhTien = value; } }
    }
}
