using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBanHangEntity;
using QuanLyBanHangDAL;
using System.Data;

namespace QuanLyBanHangBus
{
    public class Bus_ChiTietHoaDon
    {
        SQL_ChiTietHoaDon sql = new SQL_ChiTietHoaDon();

        public int KiemTra(string mahd, string mahang)
        {
            return sql.KiemTra(mahd, mahang);
        }
        public DataTable TaoBang(string DieuKien)
        {
            return sql.TaoBang(DieuKien);
        }
        public DataTable LayThongHang(string DieuKien)
        {
            return sql.LayThongHang(DieuKien);
        }
        public DataTable LayThongHD(string DieuKien)
        {
            return sql.LayThongHD(DieuKien);
        }
        public void ThemDuLieu(EC_ChiTietHoaDon et)
        {
            sql.ThemDuLieu(et);
        }
        public void SuaDuLieu(EC_ChiTietHoaDon et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_ChiTietHoaDon et)
        {
            sql.XoaDuLieu(et);
        }
        public decimal LaySoLuongCu(string MaHD, string MaHang)
        {
            return sql.LaySoLuongCu(MaHD, MaHang);
        }
    }
}
