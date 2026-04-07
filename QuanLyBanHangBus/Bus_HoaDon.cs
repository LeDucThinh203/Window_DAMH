using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBanHangEntity;
using QuanLyBanHangDAL;
namespace QuanLyBanHangBus
{
    internal class Bus_HoaDon
    {
        SQL_HoaDon sql = new SQL_HoaDon();
        public void ThemDuLieu(EC_HoaDon et)
        {
            sql.ThemDuLieu(et);
        }
        public void ShemDuLieu(EC_HoaDon et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_HoaDon et)
        {
            sql.XoaDulieu(et);
        }
        public void LayThongKH(string DieuKien)
        {
            sql.LayThongKH(DieuKien);
        }
        public void LayThongNV(string DieuKien)
        {
            sql.LayThongNV(DieuKien);
        }
    }
}
