using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QuanLyBanHangBus;
using QuanLyBanHangEntity;

namespace DoAn
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
            // Đăng ký DataError sớm nhất có thể — trước mọi thao tác bind data
            msds.DataError += msds_DataError;
        }
        Bus_NhanVien bus = new Bus_NhanVien();
        EC_NhanVien ec = new EC_NhanVien();
        bool themmoi;
        DataTable dtGoc = null; // Lưu DataTable gốc (có cột HinhAnh) để dùng khi click row

        string ChuyenTinhTrangSangText(string tt)
        {
            if (tt == null || tt.Trim() == "") return "Hoạt động";
            string s = tt.Trim().ToLower();
            if (s == "true" || s == "1" || s == "hoạt động" || s == "hoat dong") return "Hoạt động";
            if (s == "false" || s == "0" || s == "ngưng hoạt động" || s == "ngung hoat dong") return "Ngưng hoạt động";
            return tt;
        }

        int LayIndexCot(string tenCot)
        {
            try
            {
                if (msds == null || msds.Columns == null) return -1;
                for (int i = 0; i < msds.Columns.Count; i++)
                {
                    DataGridViewColumn c = msds.Columns[i];
                    string dp = c.DataPropertyName == null ? "" : c.DataPropertyName.Trim();
                    string nm = c.Name == null ? "" : c.Name.Trim();
                    if (dp.Equals(tenCot, StringComparison.OrdinalIgnoreCase)) return i;
                    if (nm.Equals(tenCot, StringComparison.OrdinalIgnoreCase)) return i;
                }
            }
            catch { }
            return -1;
        }

        string LayThuMucImages()
        {
            try
            {
                string p = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(p)) Directory.CreateDirectory(p);
                return p;
            }
            catch { return Application.StartupPath; }
        }

        Image LoadImageSafe(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return null;
                string p = path.Trim();
                if (p.Length > 2 && p.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return null;
                if (p.Contains("Byte[]") || p.Contains("System.Byte")) return null;
                string full = p;
                if (!Path.IsPathRooted(full)) full = Path.Combine(Application.StartupPath, full);
                if (!File.Exists(full)) return null;
                using (Bitmap bmp = new Bitmap(full))
                {
                    return new Bitmap(bmp);
                }
            }
            catch { return null; }
        }

        Bitmap PlaceholderKhongCoAnh(int w, int h, string noiDung)
        {
            Bitmap bmp = new Bitmap(w, h);
            try
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.WhiteSmoke);
                    using (Pen pen = new Pen(Color.LightGray, 1F)) { g.DrawRectangle(pen, 0, 0, w - 1, h - 1); }
                    using (Font f = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold))
                    {
                        StringFormat sf = new StringFormat();
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString(noiDung, f, Brushes.DarkGray, new RectangleF(2, 2, w - 4, h - 4), sf);
                    }
                }
            }
            catch { }
            return bmp;
        }

        void HienAnhPreview(string path)
        {
            try
            {
                Image img = LoadImageSafe(path);
                if (img != null) { pbAnhDaiDien.Image = img; return; }
                pbAnhDaiDien.Image = PlaceholderKhongCoAnh(pbAnhDaiDien.Width, pbAnhDaiDien.Height, "(không có ảnh)");
            }
            catch { try { pbAnhDaiDien.Image = PlaceholderKhongCoAnh(pbAnhDaiDien.Width, pbAnhDaiDien.Height, "Lỗi"); } catch { } }
        }

        void KhoaDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = txtDC.Enabled = txtDt.Enabled = txtTenDN.Enabled = txtMK.Enabled = cbTinhTrang.Enabled = btnChonAnh.Enabled = btnXoaAnh.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = txtDC.Enabled = txtDt.Enabled = txtTenDN.Enabled = txtMK.Enabled = cbTinhTrang.Enabled = btnChonAnh.Enabled = btnXoaAnh.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
        }
        void SetNull()
        {
            txtMa.Text = ""; txtTen.Text = ""; txtDC.Text = ""; txtDt.Text = ""; txtTenDN.Text = ""; txtMK.Text = "";
            cbTinhTrang.Text = "Hoạt động";
            txtHinhAnh.Text = "";
            HienAnhPreview("");
        }

        void HienThi(string where)
        {
            // Đảm bảo DataError handler luôn active
            msds.DataError -= msds_DataError;
            msds.DataError += msds_DataError;

            // Lấy data gốc để dùng khi click row
            dtGoc = bus.TaoBang(where);

            // Bản sao để hiển thị trong grid
            DataTable dtHienThi = dtGoc != null ? dtGoc.Copy() : new DataTable();

            // Xóa cột HinhAnh — không hiển thị trong grid
            if (dtHienThi.Columns.Contains("HinhAnh"))
                dtHienThi.Columns.Remove("HinhAnh");

            // Chuyển TinhTrang sang text nếu cần
            if (dtHienThi.Columns.Contains("TinhTrang"))
            {
                foreach (DataRow r in dtHienThi.Rows)
                    if (r["TinhTrang"] != DBNull.Value)
                        r["TinhTrang"] = ChuyenTinhTrangSangText(r["TinhTrang"].ToString());
            }

            // Xóa DataSource và tất cả columns cũ trước khi bind mới
            // Điều này đảm bảo không còn DataGridViewImageColumn cũ từ lần bind trước
            msds.DataSource = null;
            msds.Columns.Clear();

            // Bind data mới
            msds.DataSource = dtHienThi;
        }

        void msds_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Ngăn mọi lỗi format của DataGridView hiện popup
            e.ThrowException = false;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            // Auto-migration CSDL (đổi HinhAnh từ VARBINARY sang NVARCHAR nếu cần)
            try
            {
                string kqMig = bus.MigrateCotHinhAnhNhanVien();
                if (kqMig != null && kqMig.StartsWith("Lỗi", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Cảnh báo CSDL:\n" + kqMig, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }

            cbTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cbTinhTrang.Items.Count == 0)
            {
                cbTinhTrang.Items.Add("Hoạt động");
                cbTinhTrang.Items.Add("Ngưng hoạt động");
            }

            UIStyle.ApplyCrudForm(this, "QUẢN LÝ NHÂN VIÊN", btnThem, btnLuu, btnSua, btnXoa, msds);
            KhoaDieuKhien();
            HienThi("");
        }

        private void btnThem_Click(object sender, EventArgs e) { MoDieuKhien(); SetNull(); themmoi = true; }
        private void btnSua_Click(object sender, EventArgs e) { MoDieuKhien(); txtMa.Enabled = false; themmoi = false; }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            txtHinhAnh.Text = "";
            HienAnhPreview("");
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Chọn ảnh đại diện cho nhân viên";
                    ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*";
                    ofd.FilterIndex = 1;
                    if (ofd.ShowDialog(this) == DialogResult.OK)
                    {
                        string fileChon = ofd.FileName;
                        if (!File.Exists(fileChon)) return;

                        string thuMucLuu = LayThuMucImages();
                        string tenFileMoi = "";
                        try
                        {
                            string maNV = txtMa.Text.Trim();
                            string ext = Path.GetExtension(fileChon);
                            if (string.IsNullOrEmpty(maNV)) maNV = "NV_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                            tenFileMoi = maNV + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext;
                        }
                        catch
                        {
                            tenFileMoi = Path.GetFileName(fileChon);
                        }
                        string duongDanMoi = Path.Combine(thuMucLuu, tenFileMoi);
                        try
                        {
                            if (File.Exists(duongDanMoi))
                            {
                                try { File.Delete(duongDanMoi); }
                                catch { tenFileMoi = Guid.NewGuid().ToString("N").Substring(0, 10) + "_" + tenFileMoi; duongDanMoi = Path.Combine(thuMucLuu, tenFileMoi); }
                            }
                            File.Copy(fileChon, duongDanMoi, true);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi sao chép ảnh: " + ex.Message);
                            return;
                        }

                        string luuRelative = Path.Combine("Images", tenFileMoi);
                        txtHinhAnh.Text = luuRelative;
                        HienAnhPreview(luuRelative);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try { ec.MaNV = txtMa.Text; bus.XoaDuLieu(ec); MessageBox.Show("Đã xóa thành công"); KhoaDieuKhien(); SetNull(); HienThi(""); }
            catch (Exception ex) { MessageBox.Show("Lỗi Không Thể Xóa: " + ex.Message); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "" || txtTen.Text == "" || txtTenDN.Text == "") { MessageBox.Show("Xin mời nhập đầy đủ thông tin"); return; }
            try
            {
                ec.MaNV = txtMa.Text;
                if (themmoi)
                {
                    if (bus.KiemTraMaTrung(ec.MaNV)) { MessageBox.Show("Lỗi: Mã Nhân Viên '" + ec.MaNV + "' ĐÃ TỒN TẠI! Vui lòng chọn mã khác."); return; }
                }
                ec.TenNV = txtTen.Text; ec.DiaChi = txtDC.Text; ec.DienThoai = txtDt.Text;
                ec.TenDN = txtTenDN.Text; ec.MatKhau = txtMK.Text; ec.TinhTrang = cbTinhTrang.Text;
                ec.HinhAnh = txtHinhAnh.Text == null ? "" : txtHinhAnh.Text.Trim();
                if (themmoi) { bus.ThemDuLieu(ec); MessageBox.Show("Đã thêm mới thành công"); }
                else { bus.SuaDuLieu(ec); MessageBox.Show("Đã sửa thành công"); }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); return; }
            SetNull(); KhoaDieuKhien(); HienThi("");
        }

        private void msds_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            KhoaDieuKhien();
            try
            {
                if (e.RowIndex < 0) return;

                // Lấy MaNV từ grid để tìm row tương ứng trong dtGoc
                string maNV = "";
                int idxMa = LayIndexCot("MaNV");
                if (idxMa >= 0)
                    maNV = msds.Rows[e.RowIndex].Cells[idxMa].Value == null ? "" : msds.Rows[e.RowIndex].Cells[idxMa].Value.ToString();

                // Lấy dữ liệu từ dtGoc (có đầy đủ cột kể cả HinhAnh)
                DataRow row = null;
                if (dtGoc != null && dtGoc.Columns.Contains("MaNV"))
                {
                    var found = dtGoc.Select("MaNV = '" + maNV.Replace("'", "''") + "'");
                    if (found.Length > 0) row = found[0];
                }
                // Fallback: lấy theo index nếu không tìm được theo MaNV
                if (row == null && dtGoc != null && e.RowIndex < dtGoc.Rows.Count)
                    row = dtGoc.Rows[e.RowIndex];

                if (row == null) return;

                txtMa.Text    = row.Table.Columns.Contains("MaNV")      ? (row["MaNV"] == DBNull.Value      ? "" : row["MaNV"].ToString())      : "";
                txtTen.Text   = row.Table.Columns.Contains("TenNV")     ? (row["TenNV"] == DBNull.Value     ? "" : row["TenNV"].ToString())     : "";
                txtDC.Text    = row.Table.Columns.Contains("DiaChi")    ? (row["DiaChi"] == DBNull.Value    ? "" : row["DiaChi"].ToString())    : "";
                txtDt.Text    = row.Table.Columns.Contains("DienThoai") ? (row["DienThoai"] == DBNull.Value ? "" : row["DienThoai"].ToString()) : "";
                txtTenDN.Text = row.Table.Columns.Contains("TenDN")     ? (row["TenDN"] == DBNull.Value     ? "" : row["TenDN"].ToString())     : "";
                txtMK.Text    = row.Table.Columns.Contains("MatKhau")   ? (row["MatKhau"] == DBNull.Value   ? "" : row["MatKhau"].ToString())   : "";

                string ha = row.Table.Columns.Contains("HinhAnh") ? (row["HinhAnh"] == DBNull.Value ? "" : row["HinhAnh"].ToString()) : "";
                txtHinhAnh.Text = ha;
                HienAnhPreview(ha);

                string tt = row.Table.Columns.Contains("TinhTrang") ? (row["TinhTrang"] == DBNull.Value ? "" : row["TinhTrang"].ToString()) : "";
                cbTinhTrang.Text = ChuyenTinhTrangSangText(tt);
            }
            catch { }
        }
    }
}
