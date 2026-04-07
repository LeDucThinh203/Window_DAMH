using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHangDAL
{
    public class SQL_HoaDon
    {
        KetNoiDB cn = new KetNoiDB();
        public void ThemDuLieu(EC_HoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV) VALUES ('"+et.MaHD+ "','"+et.NgayLap+ "','"+et.MaKH+ "','"+et.MaNV+"')");
        }
        public void SuaDuLieu(EC_HoaDon et)
        { 
            cn.ThucThiCauLenhSQL(@"UPDATE HoaDon SET NgayLap ='"+et.NgayLap+"', MaKH ='" + et.MaKH+"', MaNV ='" + et.MaNV+ "' where MaHD = '"+et.MaHD+"'");
        }
        public void XoaDulieu(EC_HoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from HoaDon where MaHD = '"+et.MaHD+"'");
        }
        public  DataTable LayDuLieu(String DieuKien)
        {
            return cn.GetDataTable("Select * from HoaDon"+DieuKien);
        }
        public DataTable LayThongKH(String DieuKien)
        {
            return cn.GetDataTable("Select MaKH, TenKH from KhachHang " + DieuKien);
        }
        public DataTable LayThongNV(String DieuKien)
        {
            return cn.GetDataTable("Select MaNV, TenNV from NhanVien " + DieuKien);
        }
    }
}
