using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QuanLyBanHangDAL
{
    public class SQL_NhanVien
    {
        KetNoiDB cn = new KetNoiDB();

        string E(string s) { return (s ?? "").Replace("'", "''"); }

        public DataTable DangNhap(string tenDN, string matKhau)
        {
            return cn.GetDataTable("SELECT * FROM NhanVien WHERE TenDN = N'" + E(tenDN) + "' AND MatKhau = N'" + E(matKhau) + "'");
        }

        public void ThemDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO NhanVien (MaNV, TenNV, DiaChi, DienThoai, TenDN, MatKhau, TinhTrang) VALUES (N'" + E(et.MaNV) + "',N'" + E(et.TenNV) + "',N'" + E(et.DiaChi) + "',N'" + E(et.DienThoai) + "',N'" + E(et.TenDN) + "',N'" + E(et.MatKhau) + "',N'" + E(et.TinhTrang) + "')");
        }

        public void SuaDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE NhanVien SET TenNV =N'" + E(et.TenNV) + "', DiaChi =N'" + E(et.DiaChi) + "', DienThoai =N'" + E(et.DienThoai) + "', TenDN =N'" + E(et.TenDN) + "', MatKhau =N'" + E(et.MatKhau) + "', TinhTrang = N'" + E(et.TinhTrang) + "' Where MaNV=N'" + E(et.MaNV) + "'");
        }

        public void XoaDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from NhanVien Where MaNV=N'" + E(et.MaNV) + "'");
        }

        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("SELECT * FROM NhanVien " + DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            string s = cn.GetValue("SELECT COUNT(*) FROM NhanVien WHERE MaNV = N'" + E(ma) + "'");
            return int.Parse(s) > 0;
        }
    }
}
