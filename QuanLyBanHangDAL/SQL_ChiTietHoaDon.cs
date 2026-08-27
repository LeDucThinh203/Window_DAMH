using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QuanLyBanHangDAL
{
    public class SQL_ChiTietHoaDon
    {
        KetNoiDB cn = new KetNoiDB();

        string E(string s) { return (s ?? "").Replace("'", "''"); }

        public int KiemTra(string mahd, string mahang)
        {
            return int.Parse(cn.GetValue("Select count(*) from ChiTietHoaDon where MaHD = '"+ E(mahd)+"' And MaHang =N'"+ E(mahang)+"'"));
        }
        public void ThemDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO ChiTietHoaDon (MaHD, MaHang, SoLuongMua, DonGiaBan, ThanhTien) VALUES (N'" + E(et.MaHD) + "','" + E(et.MaHang) + "',N'" + E(et.SoLuong) + "',N'" + E(et.DonGia) + "',("+ E(et.SoLuong)+"*"+ E(et.DonGia)+"))");
        }
        public void SuaDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE ChiTietHoaDon SET SoLuongMua ='" + E(et.SoLuong) + "', DonGiaBan ='" + E(et.DonGia) + "', ThanhTien =(" + E(et.SoLuong) + "*" + E(et.DonGia) + ") where MaHD = '"+ E(et.MaHD)+"' And MaHang = '"+ E(et.MaHang)+"'");
        }
        public void XoaDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from ChiTietHoaDon where MaHD = '" + E(et.MaHD) + "' And MaHang = '" + E(et.MaHang) + "'");
        }
        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable(
                "SELECT c.MaHD, h.TenHang, c.SoLuongMua, c.DonGiaBan, c.ThanhTien, c.MaHang " +
                "FROM ChiTietHoaDon c " +
                "LEFT JOIN Hang h ON c.MaHang = h.MaHang " + DieuKien + " ORDER BY c.MaHD");
        }
        public DataTable LayThongHang(string DieuKien)
        {
            return cn.GetDataTable("Select MaHang, TenHang, DVT, DonGiaHang from Hang "+DieuKien +" ORDER BY MaHang");
        }
        public DataTable LayThongHD(string DieuKien)
        {
            return cn.GetDataTable("Select MaHD, NgayLap, CONVERT(VARCHAR(10), NgayLap, 103) AS NgayLap_FMT, '[' + MaHD + ']  ' + CONVERT(VARCHAR(10), NgayLap, 103) AS MaHD_HienThi from HoaDon " + DieuKien + " ORDER BY MaHD");
        }
        public decimal LaySoLuongCu(string MaHD, string MaHang)
        {
            try
            {
                string v = cn.GetValue("SELECT ISNULL(SoLuongMua,0) FROM ChiTietHoaDon WHERE MaHD = '" + E(MaHD) + "' And MaHang = N'" + E(MaHang) + "'");
                decimal kq;
                decimal.TryParse(v ?? "0", out kq);
                return kq;
            }
            catch { return 0; }
        }
    }
}
