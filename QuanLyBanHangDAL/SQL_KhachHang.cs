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
        // Hàm thêm dữ liệu
        public void ThemDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO KhachHang (MaKH, TenKH, MaLoaiKH, DiaChi, DienThoai, TinhTrang) " +
                "VALUES(N'"+et.MaKh+ "',N'"+et.TenKH+ "',N'"+et.MaLoai+ "',N'"+et.DiaChi+ "',N'"+et.DiaChi+ "',N'"+et.DienThoai+"'," +
                "N'"+et.TinhTrang+"')");

        }
        public void SuaDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE KhachHang SET TenKH =N'"+et.TenKH+ "', MaLoaiKH = N'"+et.MaLoai+ "', DiaChi =N'"+et.DiaChi+ "', DienThoai =N'"+et.DienThoai+ "', TinhTrang = N'"+et.TinhTrang+"' Where MaKH=N'" + et.MaKh+"'");

        }
        public void XoaDuLieu(EC_KhachHang et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE * from KhachHang Where MaKH=N'" + et.MaKh + "'");

        }
        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("SELECT * FROM KhachHang " + DieuKien);
        }
    }
}
