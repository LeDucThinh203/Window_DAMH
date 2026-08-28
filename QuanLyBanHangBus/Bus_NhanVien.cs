using QuanLyBanHangDAL;
using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangBus
{
    public class Bus_NhanVien
    {
        SQL_NhanVien sql = new SQL_NhanVien();

        public string MigrateCotHinhAnhNhanVien() { return sql.MigrateCotHinhAnhNhanVien(); }

        public DataTable DangNhap(string tenDN, string matKhau)
        {
            return sql.DangNhap(tenDN, matKhau);
        }

        public void ThemDuLieu(EC_NhanVien et)
        {
            sql.ThemDuLieu(et);
        }

        public void SuaDuLieu(EC_NhanVien et)
        {
            sql.SuaDuLieu(et);
        }

        public void XoaDuLieu(EC_NhanVien et)
        {
            sql.XoaDuLieu(et);
        }

        public DataTable TaoBang(string DieuKien)
        {
            return sql.TaoBang(DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            return sql.KiemTraMaTrung(ma);
        }
    }
}
