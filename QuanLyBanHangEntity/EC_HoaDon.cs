using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangEntity
{
    public class EC_HoaDon
    {
        private string _MaHD;
        private string _NgayLap;
        private string _MaKH;
        private string _MaNV;

        public string MaHD { get => _MaHD; set => _MaHD = value; }
        public string NgayLap { get => _NgayLap; set => _NgayLap = value; }
        public string MaKH { get => _MaKH; set => _MaKH = value; }
        public string MaNV { get => _MaNV; set => _MaNV = value; }
    }
}
