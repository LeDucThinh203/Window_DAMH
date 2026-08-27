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

        string E(string s) { return (s ?? "").Replace("'", "''"); }
     
        public void ThemDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO Hang (MaHang, TenHang, DVT, DonGiaHang, NhaSX, MoTa, SoLuongCon, HinhAnh) VALUES (N'" + E(et.MaHang) + "',N'" + E(et.TenHang) + "',N'" + E(et.DVT) + "',N'" + E(et.DonGiaHang) + "',N'" + E(et.NhaSX) + "',N'" + E(et.MoTa) + "',N'" + E(et.SLCon) + "','" + E(et.HinhAnh) + "')");
        }
        public void SuaDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE Hang SET TenHang =N'" + E(et.TenHang) + "', DVT =N'" + E(et.DVT) + "', DonGiaHang ='" + E(et.DonGiaHang) + "', NhaSX =N'" + E(et.NhaSX) + "', MoTa =N'" + E(et.MoTa) + "', SoLuongCon ='" + E(et.SLCon) + "', HinhAnh ='" + E(et.HinhAnh) + "' where Mahang = N'" + E(et.MaHang) + "'");
        }
        public void XoaDuLieu(EC_Hang et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from Hang where MaHang =N'" + E(et.MaHang) + "'");
        }
        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("Select * from Hang " + DieuKien);
        }
        public DataTable LayDanhSachDVT()
        {
            return cn.GetDataTable("SELECT DISTINCT DVT FROM Hang WHERE ISNULL(DVT, N'') <> N'' ORDER BY DVT");
        }
        public DataTable LayDanhSachNhaSX()
        {
            return cn.GetDataTable("SELECT DISTINCT NhaSX FROM Hang WHERE ISNULL(NhaSX, N'') <> N'' ORDER BY NhaSX");
        }
        public bool KiemTraMaTrung(string ma)
        {
            string s = cn.GetValue("SELECT COUNT(*) FROM Hang WHERE MaHang = N'" + E(ma) + "'");
            return int.Parse(s) > 0;
        }
        public decimal LaySoLuongCon(string MaHang)
        {
            try
            {
                string v = cn.GetValue("SELECT ISNULL(SoLuongCon,0) FROM Hang WHERE MaHang = N'" + E(MaHang) + "'");
                decimal kq;
                decimal.TryParse(v ?? "0", out kq);
                return kq;
            }
            catch { return 0; }
        }
        public void CapNhatSoLuongCon(string MaHang, decimal SoLuongThayDoi)
        {
            // SoLuongThayDoi  > 0 : cộng SL vào kho (trả hàng / xóa Chi Tiết)
            // SoLuongThayDoi  < 0 : trừ SL khỏi kho (xuất bán / thêm Chi Tiết / tăng SL Sửa)
            string thaydoi = SoLuongThayDoi.ToString(System.Globalization.CultureInfo.InvariantCulture);
            cn.ThucThiCauLenhSQL(@"UPDATE Hang SET SoLuongCon = ISNULL(SoLuongCon,0) + (" + thaydoi + @") WHERE MaHang = N'" + E(MaHang) + "'");
        }
    }
}
