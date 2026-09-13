using QuanLyBanHangEntity;
using System;
using System.Data;
using System.Linq;

namespace QuanLyBanHangDAL
{
    public class SQL_HoaDon
    {
        // ----------------------------------------------------------------
        // THÊM
        // ----------------------------------------------------------------
        public void ThemDuLieu(EC_HoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                // Parse NgayLap nếu BUS truyền vào dạng string qua property cũ
                if (et.NgayLap == null)
                    et.NgayLap = DateTime.Now;

                db.HoaDons.Add(et);
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // SỬA
        // ----------------------------------------------------------------
        public void SuaDuLieu(EC_HoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hd = db.HoaDons.Find(et.MaHD);
                if (hd == null) throw new Exception("Không tìm thấy hóa đơn: " + et.MaHD);

                hd.NgayLap = et.NgayLap;
                hd.MaKH    = et.MaKH;
                hd.MaNV    = et.MaNV;

                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // XÓA
        // ----------------------------------------------------------------
        public void XoaDuLieu(EC_HoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var hd = db.HoaDons.Find(et.MaHD);
                if (hd != null)
                {
                    db.HoaDons.Remove(hd);
                    db.SaveChanges();
                }
            }
        }

        // ----------------------------------------------------------------
        // TẠO BẢNG hóa đơn
        // ----------------------------------------------------------------
        public DataTable TaoBang(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var query = db.HoaDons.AsQueryable();

                // Lọc theo mã hóa đơn nếu điều kiện có WHERE MaHD = '...'
                string dk = (DieuKien ?? "").Trim();
                if (!string.IsNullOrEmpty(dk) && dk.ToUpper().Contains("WHERE"))
                {
                    // Ví dụ: "WHERE MaHD = 'HD001'" — lấy giá trị trong dấu nháy đơn
                    int q1 = dk.IndexOf("'");
                    int q2 = dk.LastIndexOf("'");
                    if (q1 >= 0 && q2 > q1)
                    {
                        string val = dk.Substring(q1 + 1, q2 - q1 - 1);
                        if (dk.ToUpper().Contains("MAHD"))
                            query = query.Where(h => h.MaHD == val);
                    }
                }

                var list = query.OrderBy(h => h.MaHD).ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaHD");
                dt.Columns.Add("NgayLap");
                dt.Columns.Add("MaKH");
                dt.Columns.Add("MaNV");

                foreach (var h in list)
                    dt.Rows.Add(h.MaHD,
                                h.NgayLap.HasValue ? h.NgayLap.Value.ToString("dd/MM/yyyy") : "",
                                h.MaKH, h.MaNV);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH KHÁCH HÀNG đang hoạt động cho ComboBox
        // ----------------------------------------------------------------
        public DataTable LayThongKH(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                // Lọc khách hàng đang hoạt động (TinhTrang không phải false/0/ngừng)
                var list = db.KhachHangs
                    .Where(k => k.TinhTrang == null
                             || k.TinhTrang == ""
                             || k.TinhTrang.ToLower() == "hoạt động"
                             || k.TinhTrang.ToLower() == "hoat dong"
                             || k.TinhTrang == "1"
                             || k.TinhTrang.ToLower() == "true")
                    .OrderBy(k => k.MaKh)
                    .Select(k => new { k.MaKh, k.TenKH })
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaKH");
                dt.Columns.Add("TenKH");

                foreach (var k in list)
                    dt.Rows.Add(k.MaKh, k.TenKH);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH NHÂN VIÊN cho ComboBox
        // ----------------------------------------------------------------
        public DataTable LayThongNV(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.NhanViens
                    .OrderBy(n => n.MaNV)
                    .Select(n => new { n.MaNV, n.TenNV })
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaNV");
                dt.Columns.Add("TenNV");

                foreach (var n in list)
                    dt.Rows.Add(n.MaNV, n.TenNV);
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
                return db.HoaDons.Any(h => h.MaHD == ma);
            }
        }
    }
}
