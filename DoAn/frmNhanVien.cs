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
using QuanLyBanHangEntity;

namespace DoAn
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien() { InitializeComponent(); }
        Bus_NhanVien bus = new Bus_NhanVien();
        EC_NhanVien ec = new EC_NhanVien();
        bool themmoi;

        void KhoaDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = txtDC.Enabled = txtDt.Enabled = txtTenDN.Enabled = txtMK.Enabled = cbTinhTrang.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = txtDC.Enabled = txtDt.Enabled = txtTenDN.Enabled = txtMK.Enabled = cbTinhTrang.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
        }
        void SetNull() { txtMa.Text = ""; txtTen.Text = ""; txtDC.Text = ""; txtDt.Text = ""; txtTenDN.Text = ""; txtMK.Text = ""; cbTinhTrang.Text = "Hoạt động"; }
        void HienThi(string where) { msds.DataSource = bus.TaoBang(where); }

        private void frmNhanVien_Load(object sender, EventArgs e) { UIStyle.ApplyCrudForm(this, "QUẢN LÝ NHÂN VIÊN", btnThem, btnLuu, btnSua, btnXoa, msds); KhoaDieuKhien(); HienThi(""); }
        private void btnThem_Click(object sender, EventArgs e) { MoDieuKhien(); SetNull(); themmoi = true; }
        private void btnSua_Click(object sender, EventArgs e) { MoDieuKhien(); txtMa.Enabled = false; themmoi = false; }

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
                txtMa.Text = msds.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTen.Text = msds.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDC.Text = msds.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtDt.Text = msds.Rows[e.RowIndex].Cells[3].Value.ToString();
                if (msds.Columns.Count > 5)
                {
                    txtTenDN.Text = msds.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtMK.Text = msds.Rows[e.RowIndex].Cells[6].Value.ToString();
                }
                if (msds.Columns.Count > 7) cbTinhTrang.Text = msds.Rows[e.RowIndex].Cells[7].Value.ToString();
            }
            catch { }
        }
    }
}
