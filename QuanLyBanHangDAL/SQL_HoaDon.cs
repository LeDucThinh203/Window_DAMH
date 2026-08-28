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

        string E(string s) { return (s ?? "").Replace("'", "''"); }

        public void ThemDuLieu(EC_HoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV) VALUES ('"+ E(et.MaHD)+ "','"+ E(et.NgayLap)+ "','"+ E(et.MaKH)+ "','"+ E(et.MaNV)+"')");
        }
        public void SuaDuLieu(EC_HoaDon et)
        { 
            cn.ThucThiCauLenhSQL(@"UPDATE HoaDon SET NgayLap ='"+ E(et.NgayLap)+"', MaKH ='" + E(et.MaKH)+"', MaNV ='" + E(et.MaNV)+ "' where MaHD = '"+ E(et.MaHD)+"'");
        }
        public void XoaDuLieu(EC_HoaDon et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from HoaDon where MaHD = '"+ E(et.MaHD)+"'");
        }
        public DataTable TaoBang(String DieuKien)
        {
            return cn.GetDataTable("Select * from HoaDon "+DieuKien);
        }
        public DataTable LayThongKH(String DieuKien)
        {
            string whereTT = " (LOWER(ISNULL(TinhTrang,'')) IN (N'true',N'1',N'hoạt động',N'hoat dong') OR TinhTrang IS NULL OR LTRIM(RTRIM(ISNULL(TinhTrang,'')))='') ";
            string dkFull = "";
            if (string.IsNullOrEmpty(DieuKien))
                dkFull = " WHERE " + whereTT;
            else
            {
                string d = DieuKien.Trim();
                if (d.StartsWith("WHERE", StringComparison.OrdinalIgnoreCase))
                    dkFull = " " + d + " AND " + whereTT;
                else
                    dkFull = " WHERE " + whereTT + " AND (" + d + ") ";
            }
            return cn.GetDataTable("Select MaKH, TenKH from KhachHang " + dkFull);
        }
        public DataTable LayThongNV(String DieuKien)
        {
            return cn.GetDataTable("Select MaNV, TenNV from NhanVien " + DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            string s = cn.GetValue("SELECT COUNT(*) FROM HoaDon WHERE MaHD = '" + E(ma) + "'");
            return int.Parse(s) > 0;
        }
    }
}
