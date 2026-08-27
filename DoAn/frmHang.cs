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
    public partial class frmHang : Form
    {
        public frmHang() { InitializeComponent(); }
        Bus_Hang bus = new Bus_Hang();
        EC_Hang ec = new EC_Hang();
        bool themmoi;

        string S(object o) { return o == null ? "" : o.ToString(); }

        void KhoaDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = cbDVT.Enabled = txtDonGia.Enabled = cbNhaSX.Enabled = txtMoTa.Enabled = txtSLCon.Enabled = txtHinhAnh.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMa.Enabled = txtTen.Enabled = cbDVT.Enabled = txtDonGia.Enabled = cbNhaSX.Enabled = txtMoTa.Enabled = txtSLCon.Enabled = txtHinhAnh.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
        }
        void SetNull()
        {
            txtMa.Text = ""; txtTen.Text = ""; cbDVT.SelectedIndex = -1; txtDonGia.Text = ""; cbNhaSX.SelectedIndex = -1; txtMoTa.Text = ""; txtSLCon.Text = ""; txtHinhAnh.Text = "";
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
                    }
                }
                catch { }
            });

            KhoaDieuKhien();
            HienThi("");
        }
        private void btnThem_Click(object sender, EventArgs e) { MoDieuKhien(); SetNull(); themmoi = true; }
        private void btnSua_Click(object sender, EventArgs e) { MoDieuKhien(); txtMa.Enabled = false; themmoi = false; }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try { ec.MaHang = txtMa.Text; bus.XoaDuLieu(ec); MessageBox.Show("Đã xóa thành công"); KhoaDieuKhien(); SetNull(); HienThi(""); }
            catch (Exception ex) { MessageBox.Show("Lỗi Không Thể Xóa: " + ex.Message); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "" || txtTen.Text == "") { MessageBox.Show("Xin mời nhập đầy đủ thông tin"); return; }
            try
            {
                ec.MaHang = txtMa.Text; ec.TenHang = txtTen.Text;
                ec.DVT = (cbDVT.SelectedValue != null) ? cbDVT.SelectedValue.ToString() : ((cbDVT.Text != null) ? cbDVT.Text : "");
                ec.DonGiaHang = txtDonGia.Text;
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
            }
            catch { }
        }
    }
}
