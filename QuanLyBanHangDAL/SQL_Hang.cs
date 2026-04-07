using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
namespace QuanLyBanHangDAL
{
    public class SQL_Hang
    {
        KetNoiDB cn = new KetNoiDB();
     
        public void ThemDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO Hang (MaHang, TenHang, DVT, DonGiaHang, NhaSX, MoTa, SoLuongCon, HinhAnh) VALUES (N'" +et.MaHang+ "',N'" +et.TenHang + "',N'" +et.DVT+ "',N'" +et.DonGiaHang+ "',N'" +et.NhaSX+ "'),N'" +et.MoTa+ "',N'" +et.SLCon+ "','" +et.HinhAnh+ "'");
        }
        public void SuaDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE Hang SET TenHang =N'" +et.TenHang+ "', DVT =N'" +et.DVT+ "', DonGiaHang ='" +et.DonGiaHang+ "', NhaSX =N'" +et.NhaSX+ "', MoTa =N'" +et.MoTa+ "', SoLuongCon ='" +et.SLCon+ "', HinhAnh ='" +et.HinhAnh+ "' where Mahang = N'" +et.MaHang+ "'");
        }
        public void XoaDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE * from Hang where MaHang =N'" +et.MaHang+"'");
        }
        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("Select * from Hang "+DieuKien);
        }
    }
}
