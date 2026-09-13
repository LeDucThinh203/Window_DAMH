using QuanLyBanHangEntity;
using System;
using System.Data;
using System.Linq;

namespace QuanLyBanHangDAL
{
    public class SQL_KhachHang
    {
        // ----------------------------------------------------------------
        // THÊM
        // ----------------------------------------------------------------
        public void ThemDuLieu(EC_KhachHang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                db.KhachHangs.Add(et);
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // SỬA
        // ----------------------------------------------------------------
        public void SuaDuLieu(EC_KhachHang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var kh = db.KhachHangs.Find(et.MaKh);
                if (kh == null) throw new Exception("Không tìm thấy khách hàng: " + et.MaKh);

                kh.TenKH     = et.TenKH;
                kh.MaLoai    = et.MaLoai;
                kh.DiaChi    = et.DiaChi;
                kh.DienThoai = et.DienThoai;
                kh.TinhTrang = et.TinhTrang;

                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // XÓA
        // ----------------------------------------------------------------
        public void XoaDuLieu(EC_KhachHang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var kh = db.KhachHangs.Find(et.MaKh);
                if (kh != null)
                {
                    db.KhachHangs.Remove(kh);
                    db.SaveChanges();
                }
            }
        }

        // ----------------------------------------------------------------
        // TẠO BẢNG
        // ----------------------------------------------------------------
        public DataTable TaoBang(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var query = db.KhachHangs.AsQueryable();

                // Hỗ trợ tìm kiếm theo tên/mã
                string dk = (DieuKien ?? "").Trim();
                if (!string.IsNullOrEmpty(dk) && dk.ToUpper().Contains("LIKE"))
                {
                    int start = dk.IndexOf("'%") + 2;
                    int end   = dk.LastIndexOf("%'");
                    if (start > 1 && end > start)
                    {
                        string keyword = dk.Substring(start, end - start);
                        query = query.Where(k => k.TenKH.Contains(keyword)
                                              || k.MaKh.Contains(keyword));
                    }
                }

                var list = query.OrderBy(k => k.MaKh).ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaKH");
                dt.Columns.Add("TenKH");
                dt.Columns.Add("MaLoaiKH");
                dt.Columns.Add("DiaChi");
                dt.Columns.Add("DienThoai");
                dt.Columns.Add("TinhTrang");

                foreach (var k in list)
                    dt.Rows.Add(k.MaKh, k.TenKH, k.MaLoai,
                                k.DiaChi, k.DienThoai, k.TinhTrang);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // KIỂM TRA MÃ TRÙNG
        // ----------------------------------------------------------------
        public bool KiemTraMaTrung(string ma)
        {
            using (var db = new QuanLyBanHangContext())
            {
                return db.KhachHangs.Any(k => k.MaKh == ma);
            }
        }
    }
}
