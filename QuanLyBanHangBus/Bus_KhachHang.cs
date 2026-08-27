using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyBanHangBus;
using QuanLyBanHangEntity;
using QuanLyBanHangDAL;
namespace QuanLyBanHangBus

{
    public class Bus_KhachHang
    {
     
        SQL_KhachHang sql = new SQL_KhachHang();
        public void ThemDuLieu(EC_KhachHang et)
        {
            sql.ThemDuLieu(et);
        }
         public void SuaDuLieu(EC_KhachHang et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_KhachHang et)
        {
            sql.XoaDuLieu(et);
        }
        public DataTable TaoBang(string DieuKien)
        {
            return sql.TaoBang(DieuKien); 
        }
        public bool KiemTraMaTrung(string ma)
        {
            return sql.KiemTraMaTrung(ma);
        }

    }

}
