using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanHangBus;

namespace DoAn
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        Bus_NhanVien busNV = new Bus_NhanVien();

        bool NhanVienBiKhoa(string tinhTrang)
        {
            if (tinhTrang == null) return false;
            string s = tinhTrang.Trim().ToLower();
            return (s == "false" || s == "0" || s == "ngưng hoạt động" || s == "ngung hoat dong");
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Xin nhập đầy đủ Tên Đăng Nhập và Mật Khẩu", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tenDN_nhap = txtTenDN.Text.Trim();
                string mk_nhap = txtMatKhau.Text;
                string quyen = "NhanVien";
                string tenNV = "";
                string hinhAnh = "";
                bool dangNhapAdminHardcoded = false;

                // === FALLBACK 1: HARDCODE TÀI KHOẢN ADMIN (đảm bảo dù user chưa run SQL insert cũng đăng nhập được) ===
                if (string.Equals(tenDN_nhap, "admin", StringComparison.OrdinalIgnoreCase) && mk_nhap == "123456")
                {
                    quyen = "Admin";
                    tenNV = "Quản Trị Viên Hệ Thống";
                    dangNhapAdminHardcoded = true;
                }
                else
                {
                    // === FALLBACK 2: ĐĂNG NHẬP TỪ CSDL ===
                    DataTable dt = busNV.DangNhap(tenDN_nhap, mk_nhap);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        tenNV = dt.Rows[0]["TenNV"].ToString();
                        string tenDN_db = dt.Rows[0]["TenDN"].ToString();
                        // Lấy đường dẫn ảnh
                        hinhAnh = dt.Columns.Contains("HinhAnh") && dt.Rows[0]["HinhAnh"] != DBNull.Value
                            ? dt.Rows[0]["HinhAnh"].ToString() : "";
                        if (string.Equals(tenDN_db, "admin", StringComparison.OrdinalIgnoreCase))
                        {
                            quyen = "Admin";
                        }
                        else
                        {
                            quyen = "NhanVien";
                            // === CHỈ KIỂM TRA TÌNH TRẠNG KHÓA VỚI NHÂN VIÊN THƯỜNG (admin DB vẫn cho qua để tránh khóa nhầm) ===
                            string tinhTrang = "";
                            try
                            {
                                if (dt.Columns.Contains("TinhTrang") && dt.Rows[0]["TinhTrang"] != null)
                                    tinhTrang = dt.Rows[0]["TinhTrang"].ToString();
                            }
                            catch { }
                            if (NhanVienBiKhoa(tinhTrang))
                            {
                                MessageBox.Show("Tài khoản đã bị khóa, vui lòng liên hệ quản trị viên", "Tài khoản bị khóa", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                txtMatKhau.Focus();
                                txtMatKhau.SelectAll();
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhau.Focus();
                        txtMatKhau.SelectAll();
                        return;
                    }
                }
                // === LAST LINE DEFENSE: nếu tài khoản có dạng admin thì luôn cho qua dù gì (tránh trường hợp khóa nhầm admin từ DB) ===
                if (!dangNhapAdminHardcoded && quyen == "Admin")
                {
                    // admin login từ DB, luôn bỏ qua khóa
                }

                MessageBox.Show("Đăng nhập thành công! Xin chào " + tenNV + " (" + quyen + ")", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmMain f = new frmMain();
                f.TenNV_DangNhap = tenNV;
                f.Quyen_DangNhap = quyen;
                f.HinhAnh_DangNhap = hinhAnh;
                this.Hide();
                f.ShowDialog(this);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtTenDN.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMatKhau.Checked)
                txtMatKhau.PasswordChar = '\0';
            else
                txtMatKhau.PasswordChar = '*';
        }
    }
}
