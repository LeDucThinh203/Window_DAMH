using QuanLyBanHangEntity;
using System;
using System.Data;
using System.Linq;

namespace QuanLyBanHangDAL
{
    public class SQL_Hang
    {
        // ----------------------------------------------------------------
        // THÊM
        // ----------------------------------------------------------------
        public void ThemDuLieu(EC_Hang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                db.Hangs.Add(et);
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // SỬA
        // ----------------------------------------------------------------
        public void SuaDuLieu(EC_Hang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hang = db.Hangs.Find(et.MaHang);
                if (hang == null) throw new Exception("Không tìm thấy hàng: " + et.MaHang);

                hang.TenHang    = et.TenHang;
                hang.DVT        = et.DVT;
                hang.DonGiaHang = et.DonGiaHang;
                hang.NhaSX      = et.NhaSX;
                hang.MoTa       = et.MoTa;
                hang.SoLuongCon = et.SoLuongCon;
                hang.HinhAnh    = et.HinhAnh;

                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // XÓA
        // ----------------------------------------------------------------
        public void XoaDuLieu(EC_Hang et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hang = db.Hangs.Find(et.MaHang);
                if (hang != null)
                {
                    db.Hangs.Remove(hang);
                    db.SaveChanges();
                }
            }
        }

        // ----------------------------------------------------------------
        // TẠO BẢNG — trả về DataTable để tương thích với UI DataGridView
        // DieuKien ví dụ: "" | "WHERE TenHang LIKE N'%ao%'"
        // ----------------------------------------------------------------
        public DataTable TaoBang(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                // LINQ query, lọc phía client vì điều kiện động
                var query = db.Hangs.AsQueryable();

                // Áp dụng điều kiện tìm kiếm đơn giản nếu có (tìm theo tên)
                string dk = (DieuKien ?? "").Trim();
                if (!string.IsNullOrEmpty(dk) && dk.ToUpper().Contains("LIKE"))
                {
                    // Lấy chuỗi tìm kiếm từ điều kiện dạng "WHERE TenHang LIKE N'%xyz%'"
                    int start = dk.IndexOf("'%") + 2;
                    int end   = dk.LastIndexOf("%'");
                    if (start > 1 && end > start)
                    {
                        string keyword = dk.Substring(start, end - start);
                        query = query.Where(h => h.TenHang.Contains(keyword)
                                              || h.MaHang.Contains(keyword)
                                              || h.NhaSX.Contains(keyword));
                    }
                }

                var list = query
                    .OrderBy(h => h.MaHang)
                    .ToList();

                // Chuyển sang DataTable để DataGridView binding như cũ
                var dt = new DataTable();
                dt.Columns.Add("MaHang");
                dt.Columns.Add("TenHang");
                dt.Columns.Add("DVT");
                dt.Columns.Add("DonGiaHang");
                dt.Columns.Add("NhaSX");
                dt.Columns.Add("MoTa");
                dt.Columns.Add("SoLuongCon");
                dt.Columns.Add("HinhAnh");

                foreach (var h in list)
                    dt.Rows.Add(h.MaHang, h.TenHang, h.DVT,
                                h.DonGiaHang, h.NhaSX, h.MoTa,
                                h.SoLuongCon, h.HinhAnh);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH DVT (distinct)
        // ----------------------------------------------------------------
        public DataTable LayDanhSachDVT()
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.Hangs
                    .Where(h => h.DVT != null && h.DVT != "")
                    .Select(h => h.DVT)
                    .Distinct()
                    .OrderBy(dvt => dvt)
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("DVT");
                foreach (var dvt in list)
                    dt.Rows.Add(dvt);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH NHÀ SẢN XUẤT (distinct)
        // ----------------------------------------------------------------
        public DataTable LayDanhSachNhaSX()
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.Hangs
                    .Where(h => h.NhaSX != null && h.NhaSX != "")
                    .Select(h => h.NhaSX)
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("NhaSX");
                foreach (var n in list)
                    dt.Rows.Add(n);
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
                return db.Hangs.Any(h => h.MaHang == ma);
            }
        }

        // ----------------------------------------------------------------
        // LẤY SỐ LƯỢNG CÒN
        // ----------------------------------------------------------------
        public decimal LaySoLuongCon(string MaHang)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hang = db.Hangs.Find(MaHang);
                return hang?.SoLuongCon ?? 0;
            }
        }

        // ----------------------------------------------------------------
        // CẬP NHẬT SỐ LƯỢNG CÒN (+/-)
        // ----------------------------------------------------------------
        public void CapNhatSoLuongCon(string MaHang, decimal SoLuongThayDoi)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hang = db.Hangs.Find(MaHang);
                if (hang == null) throw new Exception("Không tìm thấy hàng: " + MaHang);

                hang.SoLuongCon = (hang.SoLuongCon ?? 0) + (int)SoLuongThayDoi;
                db.SaveChanges();
            }
        }
    }
}
