using QuanLyBanHangEntity;
using System;
using System.Data;
using System.Linq;

namespace QuanLyBanHangDAL
{
    public class SQL_NhanVien
    {
        // ----------------------------------------------------------------
        // ĐĂNG NHẬP — trả DataTable để tương thích form Login hiện tại
        // ----------------------------------------------------------------
        public DataTable DangNhap(string tenDN, string matKhau)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var list = db.NhanViens
                    .Where(n => n.TenDN == tenDN && n.MatKhau == matKhau)
                    .ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaNV");
                dt.Columns.Add("TenNV");
                dt.Columns.Add("DiaChi");
                dt.Columns.Add("DienThoai");
                dt.Columns.Add("HinhAnh");
                dt.Columns.Add("TenDN");
                dt.Columns.Add("MatKhau");
                dt.Columns.Add("TinhTrang");

                foreach (var n in list)
                    dt.Rows.Add(n.MaNV, n.TenNV, n.DiaChi, n.DienThoai,
                                n.HinhAnh, n.TenDN, n.MatKhau, n.TinhTrang);
                return dt;
            }
        }

        // ----------------------------------------------------------------
        // THÊM
        // ----------------------------------------------------------------
        public void ThemDuLieu(EC_NhanVien et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                db.NhanViens.Add(et);
                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // SỬA
        // ----------------------------------------------------------------
        public void SuaDuLieu(EC_NhanVien et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var nv = db.NhanViens.Find(et.MaNV);
                if (nv == null) throw new Exception("Không tìm thấy nhân viên: " + et.MaNV);

                nv.TenNV     = et.TenNV;
                nv.DiaChi    = et.DiaChi;
                nv.DienThoai = et.DienThoai;
                nv.HinhAnh   = et.HinhAnh;
                nv.TenDN     = et.TenDN;
                nv.MatKhau   = et.MatKhau;
                nv.TinhTrang = et.TinhTrang;

                db.SaveChanges();
            }
        }

        // ----------------------------------------------------------------
        // XÓA
        // ----------------------------------------------------------------
        public void XoaDuLieu(EC_NhanVien et)
        {
            using (var db = new QuanLyBanHangContext())
            {
                var nv = db.NhanViens.Find(et.MaNV);
                if (nv != null)
                {
                    db.NhanViens.Remove(nv);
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
                var query = db.NhanViens.AsQueryable();

                string dk = (DieuKien ?? "").Trim();
                if (!string.IsNullOrEmpty(dk) && dk.ToUpper().Contains("LIKE"))
                {
                    int start = dk.IndexOf("'%") + 2;
                    int end   = dk.LastIndexOf("%'");
                    if (start > 1 && end > start)
                    {
                        string keyword = dk.Substring(start, end - start);
                        query = query.Where(n => n.TenNV.Contains(keyword)
                                              || n.MaNV.Contains(keyword));
                    }
                }

                var list = query.OrderBy(n => n.MaNV).ToList();

                var dt = new DataTable();
                dt.Columns.Add("MaNV");
                dt.Columns.Add("TenNV");
                dt.Columns.Add("DiaChi");
                dt.Columns.Add("DienThoai");
                dt.Columns.Add("HinhAnh");
                dt.Columns.Add("TenDN");
                dt.Columns.Add("MatKhau");
                dt.Columns.Add("TinhTrang");

                foreach (var n in list)
                    dt.Rows.Add(n.MaNV, n.TenNV, n.DiaChi, n.DienThoai,
                                n.HinhAnh, n.TenDN, n.MatKhau, n.TinhTrang);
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
                return db.NhanViens.Any(n => n.MaNV == ma);
            }
        }

        // ----------------------------------------------------------------
        // MIGRATE CỘT HÌNH ẢNH — giữ lại để BUS layer không bị lỗi compile
        // EF đã quản lý schema nên hàm này chỉ return thông báo
        // ----------------------------------------------------------------
        public string MigrateCotHinhAnhNhanVien()
        {
            return "OK: EF quản lý schema. Không cần migrate thủ công.";
        }
    }
}
