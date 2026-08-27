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
    public class Bus_Hang
    {
        SQL_Hang sql = new SQL_Hang();

        public void ThemDuLieu(EC_Hang et)
        {
            sql.ThemDuLieu(et);
        }
        public void SuaDuLieu(EC_Hang et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_Hang et)
        {
            sql.XoaDuLieu(et);
        }
        public DataTable TaoBang(string DieuKien)
        {
            return sql.TaoBang(DieuKien);
        }
        public DataTable LayDanhSachDVT()
        {
            return sql.LayDanhSachDVT();
        }
        public DataTable LayDanhSachNhaSX()
        {
            return sql.LayDanhSachNhaSX();
        }
        public bool KiemTraMaTrung(string ma)
        {
            return sql.KiemTraMaTrung(ma);
        }
        public decimal LaySoLuongCon(string MaHang)
        {
            return sql.LaySoLuongCon(MaHang);
        }
        public void CapNhatSoLuongCon(string MaHang, decimal SoLuongThayDoi)
        {
            sql.CapNhatSoLuongCon(MaHang, SoLuongThayDoi);
        }
    }
}
