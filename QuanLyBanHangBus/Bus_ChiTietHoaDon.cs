using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBanHangEntity;
using QuanLyBanHangDAL;
using System.Data;
namespace QuanLyBanHangBus
{
    public class Bus_ChiTietHoaDon
    {
        KetNoiDB cn = new KetNoiDB();
        SQL_ChiTietHoaDon sql = new SQL_ChiTietHoaDon();

        public void ThemDuLieu(EC_ChiTietHoaDon et)
        {
            sql.ThemDuLieu(et);
        }
        public void ShemDuLieu(EC_ChiTietHoaDon et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_ChiTietHoaDon et)
        {
            sql.XoaDuLieu(et);
        }
      
        public DataTable LayThongHang(string DieuKien)
        {
            return cn.GetDataTable("Select MaHang,TenHang from Hang "+DieuKien);
        }
    }
}
