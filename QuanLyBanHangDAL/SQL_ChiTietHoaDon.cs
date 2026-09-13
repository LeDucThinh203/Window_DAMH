using QuanLyBanHangEntity;
using System;
using System.Data;
using System.Linq;

namespace QuanLyBanHangDAL
{
    public class SQL_ChiTietHoaDon
    {
        // ----------------------------------------------------------------
        // KIỂM TRA dòng chi tiết đã tồn tại chưa (trả về count)
        // ----------------------------------------------------------------
        public int KiemTra(string mahd, string mahang)
        {
            using (var db = new QuanLyBanHangContext())
            {
                return db.ChiTietHoaDons
                    .Count(c => c.MaHD == mahd && c.MaHang == mahang);
            }
        }

        // ----------------------------------------------------------------
        // THÊM
        // ----------------------------------------------------------------
        public void ThemDuLieu(EC_ChiTietHoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                // Tính ThanhTien từ SoLuong * DonGia
                et.ThanhTien = (et.SoLuong ?? 0) * (et.DonGia ?? 0);

                db.ChiTietHoaDons.Add(et);
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // SỬA
        // ----------------------------------------------------------------
        public void SuaDuLieu(EC_ChiTietHoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var ct = db.ChiTietHoaDons
                    .FirstOrDefault(c => c.MaHD == et.MaHD && c.MaHang == et.MaHang);
                if (ct == null) throw new Exception(
                    $"Không tìm thấy chi tiết hóa đơn: {et.MaHD} - {et.MaHang}");

                ct.SoLuong   = et.SoLuong;
                ct.DonGia    = et.DonGia;
                ct.ThanhTien = (et.SoLuong ?? 0) * (et.DonGia ?? 0);

                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // XÓA
        // ----------------------------------------------------------------
        public void XoaDuLieu(EC_ChiTietHoaDon et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var ct = db.ChiTietHoaDons
                    .FirstOrDefault(c => c.MaHD == et.MaHD && c.MaHang == et.MaHang);
                if (ct != null)
                {
                    db.ChiTietHoaDons.Remove(ct);
                    db.SaveChanges();
                }
            }
        }

        // ----------------------------------------------------------------
        // TẠO BẢNG — JOIN Hang để lấy TenHang (dùng LINQ Include/join)
        // DieuKien ví dụ: "WHERE c.MaHD = 'HD001'"
        // ----------------------------------------------------------------
        public DataTable TaoBang(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                // LINQ join ChiTietHoaDon với Hang
                var query = from c in db.ChiTietHoaDons
                            join h in db.Hangs on c.MaHang equals h.MaHang into hj
                            from h in hj.DefaultIfEmpty()
                            select new
                            {
                                c.MaHD,
                                TenHang  = h != null ? h.TenHang : "",
                                c.SoLuong,
                                c.DonGia,
                                c.ThanhTien,
                                c.MaHang
                            };

                // Lọc theo MaHD nếu có điều kiện
                string dk = (DieuKien ?? "").Trim();
                if (!string.IsNullOrEmpty(dk) && dk.ToUpper().Contains("MAHD"))
                {
                    int q1 = dk.IndexOf("'");
                    int q2 = dk.LastIndexOf("'");
                    if (q1 >= 0 && q2 > q1)
                    {
                        string maHD = dk.Substring(q1 + 1, q2 - q1 - 1);
                        query = query.Where(c => c.MaHD == maHD);
                    }
                }

                var list = query.OrderBy(c => c.MaHD).ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaHD");
                dt.Columns.Add("TenHang");
                dt.Columns.Add("SoLuongMua");
                dt.Columns.Add("DonGiaBan");
                dt.Columns.Add("ThanhTien");
                dt.Columns.Add("MaHang");

                foreach (var c in list)
                    dt.Rows.Add(c.MaHD, c.TenHang, c.SoLuong,
                                c.DonGia, c.ThanhTien, c.MaHang);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH HÀNG cho ComboBox
        // ----------------------------------------------------------------
        public DataTable LayThongHang(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.Hangs
                    .OrderBy(h => h.MaHang)
                    .Select(h => new { h.MaHang, h.TenHang, h.DVT, h.DonGiaHang })
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaHang");
                dt.Columns.Add("TenHang");
                dt.Columns.Add("DVT");
                dt.Columns.Add("DonGiaHang");

                foreach (var h in list)
                    dt.Rows.Add(h.MaHang, h.TenHang, h.DVT, h.DonGiaHang);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY DANH SÁCH HÓA ĐƠN cho ComboBox (kèm format hiển thị)
        // ----------------------------------------------------------------
        public DataTable LayThongHD(string DieuKien)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.HoaDons
                    .OrderBy(h => h.MaHD)
                    .ToList()   // ToList trước để dùng ToString trong client
                    .Select(h => new
                    {
                        h.MaHD,
                        NgayLap     = h.NgayLap.HasValue ? h.NgayLap.Value.ToString("dd/MM/yyyy") : "",
                        MaHD_HienThi = "[" + h.MaHD + "]  " +
                                       (h.NgayLap.HasValue ? h.NgayLap.Value.ToString("dd/MM/yyyy") : "")
                    })
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaHD");
                dt.Columns.Add("NgayLap");
                dt.Columns.Add("NgayLap_FMT");
                dt.Columns.Add("MaHD_HienThi");

                foreach (var h in list)
                    dt.Rows.Add(h.MaHD, h.NgayLap, h.NgayLap, h.MaHD_HienThi);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // LẤY SỐ LƯỢNG CŨ (dùng khi sửa để tính lại tồn kho)
        // ----------------------------------------------------------------
        public decimal LaySoLuongCu(string MaHD, string MaHang)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var ct = db.ChiTietHoaDons
                    .FirstOrDefault(c => c.MaHD == MaHD && c.MaHang == MaHang);
                return ct?.SoLuong ?? 0;
            }
        }
    }
}
