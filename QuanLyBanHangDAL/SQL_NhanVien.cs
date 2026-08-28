using QuanLyBanHangEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace QuanLyBanHangDAL
{
    public class SQL_NhanVien
    {
        KetNoiDB cn = new KetNoiDB();

        string E(string s) { return (s ?? "").Replace("'", "''"); }

        public string MigrateCotHinhAnhNhanVien()
        {
            try
            {
                string res = "";
                string type = "";
                try
                {
                    DataTable dt = cn.GetDataTable(@"SELECT DATA_TYPE, CHARACTER_MAXIMUM_LENGTH
                        FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_NAME = 'NhanVien' AND COLUMN_NAME = 'HinhAnh'");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        type = dt.Rows[0]["DATA_TYPE"] == null ? "" : dt.Rows[0]["DATA_TYPE"].ToString().Trim().ToLower();
                    }
                }
                catch (Exception ex) { return "Lỗi kiểm tra cấu trúc bảng NhanVien: " + ex.Message; }

                if (type == "varbinary" || type == "binary" || type == "image")
                {
                    // Thử ALTER TABLE trực tiếp trước
                    try
                    {
                        cn.ThucThiCauLenhSQL("ALTER TABLE NhanVien ALTER COLUMN HinhAnh NVARCHAR(500) NULL;");
                        res = "OK: Đã đổi cột NhanVien.HinhAnh từ " + type + " sang NVARCHAR(500).";
                        return res;
                    }
                    catch { }

                    // Nếu ALTER trực tiếp thất bại (do index/ràng buộc), dùng cách thêm cột mới
                    try
                    {
                        // Xóa cột tạm nếu còn sót từ lần trước
                        try { cn.ThucThiCauLenhSQL("ALTER TABLE NhanVien DROP COLUMN HinhAnh_new;"); } catch { }

                        // Thêm cột mới kiểu NVARCHAR
                        cn.ThucThiCauLenhSQL("ALTER TABLE NhanVien ADD HinhAnh_new NVARCHAR(500) NULL;");

                        // Xóa cột cũ kiểu binary
                        cn.ThucThiCauLenhSQL("ALTER TABLE NhanVien DROP COLUMN HinhAnh;");

                        // Đổi tên cột mới thành HinhAnh
                        cn.ThucThiCauLenhSQL("EXEC sp_rename 'NhanVien.HinhAnh_new', 'HinhAnh', 'COLUMN';");

                        res = "OK: Đã migrate cột NhanVien.HinhAnh từ " + type + " sang NVARCHAR(500) (phương án thay thế).";
                    }
                    catch (Exception ex2)
                    {
                        return "Lỗi ALTER TABLE NhanVien.HinhAnh: " + ex2.Message;
                    }
                }
                else if (type == "nvarchar" || type == "varchar" || type == "ntext" || type == "text")
                {
                    res = "OK: Cột HinhAnh đã là kiểu chuỗi (" + type + ").";
                }
                else if (type == "")
                {
                    try
                    {
                        cn.ThucThiCauLenhSQL("ALTER TABLE NhanVien ADD HinhAnh NVARCHAR(500) NULL;");
                        res = "OK: Đã thêm cột HinhAnh (NVARCHAR(500)) vào bảng NhanVien.";
                    }
                    catch (Exception ex) { return "Lỗi ADD COLUMN HinhAnh: " + ex.Message; }
                }
                else
                {
                    res = "Cảnh báo: Kiểu cột HinhAnh là '" + type + "' không xác định.";
                }
                return res;
            }
            catch (Exception ex) { return "Lỗi: " + ex.Message; }
        }

        public DataTable DangNhap(string tenDN, string matKhau)
        {
            return cn.GetDataTable("SELECT * FROM NhanVien WHERE TenDN = N'" + E(tenDN) + "' AND MatKhau = N'" + E(matKhau) + "'");
        }

        public void ThemDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"INSERT INTO NhanVien (MaNV, TenNV, DiaChi, DienThoai, HinhAnh, TenDN, MatKhau, TinhTrang) VALUES (N'" + E(et.MaNV) + "',N'" + E(et.TenNV) + "',N'" + E(et.DiaChi) + "',N'" + E(et.DienThoai) + "',N'" + E(et.HinhAnh) + "',N'" + E(et.TenDN) + "',N'" + E(et.MatKhau) + "',N'" + E(et.TinhTrang) + "')");
        }

        public void SuaDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"UPDATE NhanVien SET TenNV =N'" + E(et.TenNV) + "', DiaChi =N'" + E(et.DiaChi) + "', DienThoai =N'" + E(et.DienThoai) + "', HinhAnh =N'" + E(et.HinhAnh) + "', TenDN =N'" + E(et.TenDN) + "', MatKhau =N'" + E(et.MatKhau) + "', TinhTrang = N'" + E(et.TinhTrang) + "' Where MaNV=N'" + E(et.MaNV) + "'");
        }

        public void XoaDuLieu(EC_NhanVien et)
        {
            cn.ThucThiCauLenhSQL(@"DELETE from NhanVien Where MaNV=N'" + E(et.MaNV) + "'");
        }

        public DataTable TaoBang(string DieuKien)
        {
            return cn.GetDataTable("SELECT * FROM NhanVien " + DieuKien);
        }
        public bool KiemTraMaTrung(string ma)
        {
            string s = cn.GetValue("SELECT COUNT(*) FROM NhanVien WHERE MaNV = N'" + E(ma) + "'");
            return int.Parse(s) > 0;
        }
    }
}
