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

                // === FALLBACK 1: HARDCODE TÀI KHOẢN ADMIN (đảm bảo dù user chưa run SQL insert cũng đăng nhập được) ===
                if (string.Equals(tenDN_nhap, "admin", StringComparison.OrdinalIgnoreCase) && mk_nhap == "123456")
                {
                    quyen = "Admin";
                    tenNV = "Quản Trị Viên Hệ Thống";
                }
                else
                {
                    // === FALLBACK 2: ĐĂNG NHẬP TỪ CSDL ===
                    DataTable dt = busNV.DangNhap(tenDN_nhap, mk_nhap);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        tenNV = dt.Rows[0]["TenNV"].ToString();
                        string tenDN_db = dt.Rows[0]["TenDN"].ToString();
                        if (string.Equals(tenDN_db, "admin", StringComparison.OrdinalIgnoreCase))
                            quyen = "Admin";
                        else
                            quyen = "NhanVien";
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhau.Focus();
                        txtMatKhau.SelectAll();
                        return;
                    }
                }

                MessageBox.Show("Đăng nhập thành công! Xin chào " + tenNV + " (" + quyen + ")", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmMain f = new frmMain();
                f.TenNV_DangNhap = tenNV;
                f.Quyen_DangNhap = quyen;   // truyền quyền qua MainForm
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
