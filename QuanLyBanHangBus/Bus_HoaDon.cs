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
    public class Bus_HoaDon
    {
        SQL_HoaDon sql = new SQL_HoaDon();

        public void ThemDuLieu(EC_HoaDon et)
        {
            sql.ThemDuLieu(et);
        }
        public void SuaDuLieu(EC_HoaDon et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_HoaDon et)
        {
            sql.XoaDuLieu(et);
        }
        public DataTable TaoBang(string DieuKien)
        {
            return sql.TaoBang(DieuKien);
        }
        public DataTable LayThongKH(string DieuKien)
        {
            return sql.LayThongKH(DieuKien);
        }
        public DataTable LayThongNV(string DieuKien)
        {
            return sql.LayThongNV(DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            return sql.KiemTraMaTrung(ma);
        }
    }
}
