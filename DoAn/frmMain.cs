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

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (!string.IsNullOrEmpty(TenNV_DangNhap))
                lblXinChao.Text = "Xin chào, " + TenNV_DangNhap + "!";
            else
                lblXinChao.Text = "Xin chào, Bạn!";
            lblThoiGian.Text = "Hôm nay: " + DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm:ss");

            // === PHÂN QUYỀN: CHỈ ADMIN MỚI ĐƯỢC XEM QUẢN LÝ NHÂN VIÊN ===
            if (!string.Equals(Quyen_DangNhap, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                // Ẩn nút Quản Lý Nhân Viên trên Sidebar
                if (btnNhanVien != null) btnNhanVien.Visible = false;
                // Ẩn thẻ chức năng NHÂN VIÊN trong Dashboard
                if (pnlCTNV != null) pnlCTNV.Visible = false;
            }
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
