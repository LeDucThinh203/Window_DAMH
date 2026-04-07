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
        public int KiemTra(string mahd, string mahang)
        {
            return int.Parse(cn.GetValue("Select count(*) from ChiTietHoaDon where MaHD = '"+mahd+" And MaHang =N'"+mahang+"'"));
        }
        public void ThemDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO ChiTietHoaDon (MaHD, MaHang, SoLuongMua, DonGiaBan, ThanhTien) VALUES (N'" + et.MaHD + "','" + et.MaHang + "',N'" + et.SoLuong + "',N'" + et.DonGia + "',("+et.SoLuong+"*"+et.DonGia+"))");
        }
        public void SuaDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE ChiTietHoaDon SET SoLuongMua ='" + et.SoLuong + "', DonGiaBan ='" + et.DonGia + "', ThanhTien =(" + et.SoLuong + "*" + et.DonGia + ") where MaHD = '"+et.MaHD+"' And MaHang = '"+et.MaHang+"'");
        }
        public void XoaDuLieu(EC_ChiTietHoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE * from ChiTietHoaDon where MaHD = '" + et.MaHD + "' And MaHang = '" + et.MaHang + "'");
        }
        public DataTable layDuLieu(string DieuKien)
        {
            return cn.GetDataTable("Select * from ChiTietHoaDon " + DieuKien);
        }
        public DataTable LayThongHang(string DieuKien)
        {
            return cn.GetDataTable("Select MaHang,Tenhang from Hang "+DieuKien);
        }
    }
}
