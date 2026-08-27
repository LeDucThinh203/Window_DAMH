using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBanHangEntity;
using System.Data;
namespace QuanLyBanHangDAL
{
    public class SQL_KhachHang
    {
        KetNoiDB cn = new KetNoiDB();

        string E(string s) { return (s ?? "").Replace("'", "''"); }

        // Hàm thêm dữ liệu
        public void ThemDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO KhachHang (MaKH, TenKH, MaLoaiKH, DiaChi, DienThoai, TinhTrang) " +
                "VALUES(N'"+ E(et.MaKh)+ "',N'"+ E(et.TenKH)+ "',N'"+ E(et.MaLoai)+ "',N'"+ E(et.DiaChi)+ "',N'"+ E(et.DienThoai)+"'," +
                "N'"+ E(et.TinhTrang)+"')");

        }
        public void SuaDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE KhachHang SET TenKH =N'"+ E(et.TenKH)+ "', MaLoaiKH = N'"+ E(et.MaLoai)+ "', DiaChi =N'"+ E(et.DiaChi)+ "', DienThoai =N'"+ E(et.DienThoai)+ "', TinhTrang = N'"+ E(et.TinhTrang)+"' Where MaKH=N'" + E(et.MaKh)+"'");

        }
        public void XoaDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from KhachHang Where MaKH=N'" + E(et.MaKh) + "'");

        }
        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("SELECT * FROM KhachHang " + DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            string s = cn.GetValue("SELECT COUNT(*) FROM KhachHang WHERE MaKH = N'" + E(ma) + "'");
            return int.Parse(s) > 0;
        }
    }
}
