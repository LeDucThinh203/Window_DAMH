using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanHangBus;
using QuanLyBanHangEntity;

namespace DoAn
{
    public partial class frmHang : Form
    {
        public frmHang() { InitializeComponent(); }
        Bus_Hang bus = new Bus_Hang();
        EC_Hang ec = new EC_Hang();
        bool themmoi;

        string S(object o) { return o == null ? "" : o.ToString(); }

        string ImagesDir()
        {
            try
            {
                string d = Path.Combine(Application.StartupPath, "images");
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                return d;
            }
            catch { return Application.StartupPath; }
        }

        string SafeFileName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            name = name.Replace(" ", "_");
            return name;
        }

        Image LoadImageSafe(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    return Image.FromStream(fs);
                }
            }
            catch { return null; }
        }

        string FindImagePath(string tenAnh)
        {
            try
            {
                string dir = ImagesDir();
                tenAnh = S(tenAnh).Trim();
                if (string.IsNullOrEmpty(tenAnh)) return "";
                if (Path.IsPathRooted(tenAnh) && File.Exists(tenAnh)) return tenAnh;
                string p1 = Path.Combine(dir, tenAnh);
                if (File.Exists(p1)) return p1;
                string[] exts = new string[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff" };
                string nameNoExt = Path.GetFileNameWithoutExtension(tenAnh);
                if (!string.IsNullOrEmpty(nameNoExt))
                {
                    foreach (string ext in exts)
                    {
                        string px = Path.Combine(dir, nameNoExt + ext);
                        if (File.Exists(px)) return px;
                    }
                }
                return "";
            }
            catch { return ""; }
        }

        void HienAnhLenPictureBox()
        {
            try
            {
                if (picHinhAnh == null) return;
                string tenAnh = S(txtHinhAnh.Text).Trim();
                if (string.IsNullOrEmpty(tenAnh))
                {
                    if (picHinhAnh.Image != null) { try { picHinhAnh.Image.Dispose(); } catch { } picHinhAnh.Image = null; }
                    try
                    {
                        picHinhAnh.BackColor = Color.FromArgb(248, 249, 250);
                        if (picHinhAnh.Controls.Count == 0)
                        {
                            Label lb = new Label();
                            lb.Text = "Chưa có ảnh\r\n(Thêm file vào thư mục images)";
                            lb.Name = "__ph_noimage__";
                            lb.ForeColor = Color.FromArgb(108, 117, 125);
                            lb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                            lb.AutoSize = false;
                            lb.Dock = DockStyle.Fill;
                            lb.TextAlign = ContentAlignment.MiddleCenter;
                            lb.BackColor = Color.FromArgb(248, 249, 250);
                            picHinhAnh.Controls.Add(lb);
                        }
                    }
                    catch { }
                    return;
                }
                foreach (Control c in picHinhAnh.Controls) { try { c.Dispose(); } catch { } }
                try { picHinhAnh.Controls.Clear(); } catch { }
                string path = FindImagePath(tenAnh);
                if (string.IsNullOrEmpty(path))
                {
                    if (picHinhAnh.Image != null) { try { picHinhAnh.Image.Dispose(); } catch { } picHinhAnh.Image = null; }
                    try
                    {
                        picHinhAnh.BackColor = Color.FromArgb(255, 243, 205);
                        Label lb = new Label();
                        lb.Text = "Không tìm thấy file:\r\n" + tenAnh;
                        lb.Name = "__ph_missing__";
                        lb.ForeColor = Color.FromArgb(139, 69, 19);
                        lb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        lb.AutoSize = false;
                        lb.Dock = DockStyle.Fill;
                        lb.TextAlign = ContentAlignment.MiddleCenter;
                        lb.BackColor = Color.FromArgb(255, 243, 205);
                        picHinhAnh.Controls.Add(lb);
                    }
                    catch { }
                    return;
                }
                Image img = LoadImageSafe(path);
                if (img == null)
                {
                    try
                    {
                        if (picHinhAnh.Image != null) { picHinhAnh.Image.Dispose(); picHinhAnh.Image = null; }
                        picHinhAnh.BackColor = Color.FromArgb(248, 215, 218);
                        Label lb = new Label();
                        lb.Text = "Lỗi đọc ảnh";
                        lb.Name = "__ph_err__";
                        lb.ForeColor = Color.FromArgb(114, 28, 36);
                        lb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        lb.AutoSize = false; lb.Dock = DockStyle.Fill; lb.TextAlign = ContentAlignment.MiddleCenter;
                        lb.BackColor = Color.FromArgb(248, 215, 218);
                        picHinhAnh.Controls.Add(lb);
                    }
                    catch { }
                    return;
                }
                if (picHinhAnh.Image != null) { try { picHinhAnh.Image.Dispose(); } catch { } picHinhAnh.Image = null; }
                try { foreach (Control c in picHinhAnh.Controls) { try { c.Dispose(); } catch { } } picHinhAnh.Controls.Clear(); } catch { }
                picHinhAnh.BackColor = Color.White;
                picHinhAnh.Image = img;
            }
            catch { }
        }

        void KhoaDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = cbDVT.Enabled = txtDonGia.Enabled = cbNhaSX.Enabled = txtMoTa.Enabled = txtSLCon.Enabled = txtHinhAnh.Enabled = false;
            btnChonAnh.Enabled = false; btnXoaAnh.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = cbDVT.Enabled = txtDonGia.Enabled = cbNhaSX.Enabled = txtMoTa.Enabled = txtSLCon.Enabled = txtHinhAnh.Enabled = true;
            btnChonAnh.Enabled = true; btnXoaAnh.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
        }
        void SetNull()
        {
            txtMa.Text = ""; txtTen.Text = ""; cbDVT.SelectedIndex = -1; txtDonGia.Text = ""; cbNhaSX.SelectedIndex = -1; txtMoTa.Text = ""; txtSLCon.Text = ""; txtHinhAnh.Text = "";
            HienAnhLenPictureBox();
        }
        void HienThi(string where) { msds.DataSource = bus.TaoBang(where); }

        void LoadCbDVT()
        {
            try
            {
                DataTable dt = bus.LayDanhSachDVT();
                if (dt == null) return;
                cbDVT.BeginUpdate();
                cbDVT.DataSource = null;
                cbDVT.Items.Clear();
                cbDVT.DataSource = dt;
                cbDVT.DisplayMember = "DVT";
                cbDVT.ValueMember = "DVT";
                cbDVT.SelectedIndex = -1;
                cbDVT.EndUpdate();
            }
            catch { }
        }
        void LoadCbNhaSX()
        {
            try
            {
                DataTable dt = bus.LayDanhSachNhaSX();
                if (dt == null) return;
                cbNhaSX.BeginUpdate();
                cbNhaSX.DataSource = null;
                cbNhaSX.Items.Clear();
                cbNhaSX.DataSource = dt;
                cbNhaSX.DisplayMember = "NhaSX";
                cbNhaSX.ValueMember = "NhaSX";
                cbNhaSX.SelectedIndex = -1;
                cbNhaSX.EndUpdate();
            }
            catch { }
        }

        private void frmHang_Load(object sender, EventArgs e)
        {
            LoadCbDVT();
            LoadCbNhaSX();

            try { if (!Directory.Exists(ImagesDir())) Directory.CreateDirectory(ImagesDir()); } catch { }
            try { txtHinhAnh.TextChanged += new EventHandler(delegate (object o, EventArgs ea) { HienAnhLenPictureBox(); }); } catch { }

            UIStyle.ApplyCrudForm(this, "QUẢN LÝ HÀNG HÓA", btnThem, btnLuu, btnSua, btnXoa, msds);

            try { if (cbDVT.DataSource == null || cbDVT.Items.Count == 0) LoadCbDVT(); } catch { }
            try { if (cbNhaSX.DataSource == null || cbNhaSX.Items.Count == 0) LoadCbNhaSX(); } catch { }

            this.Activated += new EventHandler(delegate (object o, EventArgs ea)
            {
                try
                {
                    if (!this.IsDisposed && this.Visible)
                    {
                        int rowIndexCu = -1;
                        string maHangCu = S(txtMa.Text);
                        if (msds.CurrentRow != null) rowIndexCu = msds.CurrentRow.Index;
                        HienThi("");
                        if (!string.IsNullOrEmpty(maHangCu))
                        {
                            foreach (DataGridViewRow r in msds.Rows)
                            {
                                if (r.Cells.Count > 0 && S(r.Cells[0].Value) == maHangCu)
                                {
                                    try { msds.CurrentCell = r.Cells[0]; msds_CellClick(null, new DataGridViewCellEventArgs(0, r.Index)); } catch { }
                                    break;
                                }
                            }
                        }
                        HienAnhLenPictureBox();
                    }
                }
                catch { }
            });

            KhoaDieuKhien();
            HienThi("");
            HienAnhLenPictureBox();
        }
        private void btnThem_Click(object sender, EventArgs e) { MoDieuKhien(); SetNull(); themmoi = true; try { txtMa.Focus(); } catch { } }
        private void btnSua_Click(object sender, EventArgs e) { MoDieuKhien(); txtMa.Enabled = false; themmoi = false; try { txtTen.Focus(); } catch { } }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try { ec.MaHang = txtMa.Text; bus.XoaDuLieu(ec); MessageBox.Show("Đã xóa thành công"); KhoaDieuKhien(); SetNull(); HienThi(""); }
            catch (Exception ex) { MessageBox.Show("Lỗi Không Thể Xóa: " + ex.Message); }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Chọn ảnh cho Hàng Hóa";
                    ofd.Filter = "File ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Tất cả file (*.*)|*.*";
                    ofd.Multiselect = false;
                    ofd.CheckFileExists = true;
                    if (ofd.ShowDialog(this) != DialogResult.OK) return;
                    string src = ofd.FileName;
                    string ext = Path.GetExtension(src) ?? "";
                    string tenGoc = Path.GetFileNameWithoutExtension(src) ?? "anh";
                    string ma = S(txtMa.Text).Trim();
                    string tenMoi;
                    if (!string.IsNullOrEmpty(ma))
                    {
                        tenMoi = SafeFileName(ma) + "_" + SafeFileName(tenGoc) + (ext.ToLower());
                    }
                    else
                    {
                        tenMoi = SafeFileName(tenGoc) + "_" + DateTime.Now.ToString("HHmmss") + (ext.ToLower());
                    }
                    string dst = Path.Combine(ImagesDir(), tenMoi);
                    int dup = 1;
                    while (File.Exists(dst) && !string.Equals(src, dst, StringComparison.OrdinalIgnoreCase))
                    {
                        string baseN = Path.GetFileNameWithoutExtension(tenMoi);
                        dst = Path.Combine(ImagesDir(), baseN + "_" + dup + ext);
                        dup++;
                    }
                    if (!string.Equals(src, dst, StringComparison.OrdinalIgnoreCase))
                    {
                        try { if (File.Exists(dst)) File.Delete(dst); } catch { }
                        File.Copy(src, dst, true);
                    }
                    txtHinhAnh.Text = Path.GetFileName(dst);
                    HienAnhLenPictureBox();
                }
            }
            catch (Exception ex) { MessageBox.Show(this, "Lỗi chọn ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            try
            {
                string tenAnh = S(txtHinhAnh.Text).Trim();
                if (string.IsNullOrEmpty(tenAnh))
                {
                    if (picHinhAnh.Image != null) { try { picHinhAnh.Image.Dispose(); } catch { } picHinhAnh.Image = null; }
                    HienAnhLenPictureBox();
                    return;
                }
                if (MessageBox.Show(this,
                    "Bỏ liên kết ảnh '" + tenAnh + "' ?\n\n(Lưu ý: File ảnh trong thư mục images KHÔNG bị xóa, chỉ xóa tên trong ô Hình Ảnh)",
                    "Xác Nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;
                txtHinhAnh.Text = "";
                HienAnhLenPictureBox();
            }
            catch { }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "" || txtTen.Text == "") { MessageBox.Show("Xin mời nhập đầy đủ thông tin"); return; }
            try
            {
                ec.MaHang = txtMa.Text; ec.TenHang = txtTen.Text;
                ec.DVT = (cbDVT.SelectedValue != null) ? cbDVT.SelectedValue.ToString() : ((cbDVT.Text != null) ? cbDVT.Text : "");
                decimal donGiaParsed;
                ec.DonGiaHang = decimal.TryParse(txtDonGia.Text, out donGiaParsed) ? donGiaParsed : 0;
                ec.NhaSX = (cbNhaSX.SelectedValue != null) ? cbNhaSX.SelectedValue.ToString() : ((cbNhaSX.Text != null) ? cbNhaSX.Text : "");
                ec.MoTa = txtMoTa.Text; ec.SLCon = txtSLCon.Text; ec.HinhAnh = txtHinhAnh.Text;
                if (themmoi)
                {
                    if (bus.KiemTraMaTrung(ec.MaHang)) { MessageBox.Show("Lỗi: Mã Hàng '" + ec.MaHang + "' ĐÃ TỒN TẠI trong CSDL! Vui lòng chọn mã khác."); return; }
                    bus.ThemDuLieu(ec); MessageBox.Show("Đã thêm mới thành công");
                }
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
                txtMa.Text = S(msds.Rows[e.RowIndex].Cells[0].Value);
                txtTen.Text = S(msds.Rows[e.RowIndex].Cells[1].Value);
                string dvt = S(msds.Rows[e.RowIndex].Cells[2].Value);
                if (!string.IsNullOrEmpty(dvt))
                {
                    cbDVT.SelectedValue = dvt;
                    if (cbDVT.SelectedIndex < 0) cbDVT.Text = dvt;
                }
                else cbDVT.SelectedIndex = -1;
                txtDonGia.Text = S(msds.Rows[e.RowIndex].Cells[3].Value);
                string nhasx = S(msds.Rows[e.RowIndex].Cells[4].Value);
                if (!string.IsNullOrEmpty(nhasx))
                {
                    cbNhaSX.SelectedValue = nhasx;
                    if (cbNhaSX.SelectedIndex < 0) cbNhaSX.Text = nhasx;
                }
                else cbNhaSX.SelectedIndex = -1;
                txtMoTa.Text = S(msds.Rows[e.RowIndex].Cells[5].Value);
                txtSLCon.Text = S(msds.Rows[e.RowIndex].Cells[6].Value);
                if (msds.Columns.Count > 7) txtHinhAnh.Text = S(msds.Rows[e.RowIndex].Cells[7].Value);
                HienAnhLenPictureBox();
            }
            catch { }
        }
    }
}
