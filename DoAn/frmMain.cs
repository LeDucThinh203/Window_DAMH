using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        public string TenNV_DangNhap = "";
        public string Quyen_DangNhap = "NhanVien";  // mặc định là Nhân Viên
        public string HinhAnh_DangNhap = "";        // đường dẫn ảnh nhân viên đăng nhập

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (!string.IsNullOrEmpty(TenNV_DangNhap))
                lblXinChao.Text = "Xin chào, " + TenNV_DangNhap + "!";
            else
                lblXinChao.Text = "Xin chào, Bạn!";
            lblThoiGian.Text = "Hôm nay: " + DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm:ss");

            // === HIỂN THỊ AVATAR ===
            try
            {
                Image imgAvatar = null;
                if (!string.IsNullOrEmpty(HinhAnh_DangNhap))
                {
                    string fullPath = HinhAnh_DangNhap.Trim();
                    if (!System.IO.Path.IsPathRooted(fullPath))
                        fullPath = System.IO.Path.Combine(Application.StartupPath, fullPath);
                    if (System.IO.File.Exists(fullPath))
                        imgAvatar = Image.FromFile(fullPath);
                }
                if (imgAvatar != null)
                {
                    pbAvatar.Image = imgAvatar;
                    pbAvatar.Visible = true;
                }
                else
                {
                    // Hiện placeholder chữ cái đầu tên
                    pbAvatar.Image = TaoAvatarChuCai(TenNV_DangNhap);
                    pbAvatar.Visible = true;
                }
            }
            catch
            {
                pbAvatar.Image = TaoAvatarChuCai(TenNV_DangNhap);
                pbAvatar.Visible = true;
            }

            // === PHÂN QUYỀN: CHỈ ADMIN MỚI ĐƯỢC XEM QUẢN LÝ NHÂN VIÊN ===
            if (!string.Equals(Quyen_DangNhap, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (btnNhanVien != null) btnNhanVien.Visible = false;
                if (pnlCTNV != null) pnlCTNV.Visible = false;
            }
        }

        // Tạo ảnh placeholder hình vuông với chữ cái đầu tên nhân viên
        private Image TaoAvatarChuCai(string tenNV)
        {
            int size = 64;
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Nền xanh đậm
                g.Clear(Color.FromArgb(41, 128, 185));
                // Chữ cái đầu
                string chu = "?";
                if (!string.IsNullOrEmpty(tenNV))
                {
                    // Lấy chữ cái đầu của từ đầu tiên và từ cuối cùng
                    string[] parts = tenNV.Trim().Split(new char[]{' '}, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                        chu = (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
                    else if (parts.Length == 1)
                        chu = parts[0][0].ToString().ToUpper();
                }
                using (Font f = new Font("Segoe UI", 20F, FontStyle.Bold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(chu, f, Brushes.White, new RectangleF(0, 0, size, size), sf);
                }
            }
            return bmp;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = "Hôm nay: " + DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm:ss");
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.ShowDialog(this);
        }

        private void btnHang_Click(object sender, EventArgs e)
        {
            frmHang f = new frmHang();
            f.ShowDialog(this);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            f.ShowDialog(this);
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            frmChiTietHoaDon f = new frmChiTietHoaDon();
            f.ShowDialog(this);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            // Chỉ ADMIN mới click được (nút đã ẩn với NV, nhưng đây là defense)
            if (!string.Equals(Quyen_DangNhap, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Bạn không có quyền truy cập Quản lý Nhân Viên!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmNhanVien f = new frmNhanVien();
            f.ShowDialog(this);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Bạn có chắc chắn muốn đăng xuất và thoát chương trình không?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Bạn có chắc chắn muốn đăng xuất không?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                frmLogin f = new frmLogin();
                f.ShowDialog(this);
                this.Close();
            }
        }
    }
}
