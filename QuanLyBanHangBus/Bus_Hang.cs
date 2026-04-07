using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBanHangEntity;
using QuanLyBanHangDAL;
namespace QuanLyBanHangBus
{
    internal class Bus_Hang
    {
        SQL_Hang sql = new SQL_Hang();
        public void ThemDuLieu(EC_Hang et)
        {
            sql.ThemDuLieu(et);
        }
        public void ShemDuLieu(EC_Hang et)
        {
            sql.SuaDuLieu(et);
        }
        public void XoaDuLieu(EC_Hang et)
        {
            sql.XoaDuLieu(et);
        }
        public void TaoBang(string DieuKien)
        {
            sql.TaoBang(DieuKien);
        }
    }
}
