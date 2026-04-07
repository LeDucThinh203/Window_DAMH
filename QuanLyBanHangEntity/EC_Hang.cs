using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangEntity
{
    public class EC_Hang
    {
        private string _MaHang;
        private string _TenHang;
        private string _DVT;
        private string _DonGiaHang;
        private string _NhaSX;
        private string _MoTa;
        private string _SLCon;
        private string _HinhAnh;

        public string MaHang { get => _MaHang; set => _MaHang = value; }
        public string TenHang { get => _TenHang; set => _TenHang = value; }
        public string DVT { get => _DVT; set => _DVT = value; }
        public string DonGiaHang { get => _DonGiaHang; set => _DonGiaHang = value; }
        public string NhaSX { get => _NhaSX; set => _NhaSX = value; }
        public string MoTa { get => _MoTa; set => _MoTa = value; }
        public string SLCon { get => _SLCon; set => _SLCon = value; }
        public string HinhAnh { get => _HinhAnh; set => _HinhAnh = value; }
    }
}
