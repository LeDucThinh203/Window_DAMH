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
    public partial class frmHoaDon : Form
    {
        public frmHoaDon() { InitializeComponent(); }
        Bus_HoaDon bus = new Bus_HoaDon();
        EC_HoaDon ec = new EC_HoaDon();
        bool themmoi;

        void KhoaDieuKhien()
        {
            txtMaHD.Enabled = txtNgayLap.Enabled = cbMaKH.Enabled = cbMaNV.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMaHD.Enabled = txtNgayLap.Enabled = cbMaKH.Enabled = cbMaNV.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
        }
        void SetNull() { txtMaHD.Text = ""; txtNgayLap.Text = DateTime.Now.ToString("MM/dd/yyyy"); cbMaKH.SelectedIndex = -1; cbMaNV.SelectedIndex = -1; }
        void HienThi(string where) { msds.DataSource = bus.TaoBang(where); }

        string maKHLuuKhiCellClick = "";
        void LoadCbMaKH()
        {
            try
            {
                DataTable dt = bus.LayThongKH("");
                if (dt == null) return;

                string maKhCu = maKHLuuKhiCellClick;

                if (!string.IsNullOrEmpty(maKhCu))
                {
                    bool daCo = false;
                    foreach (DataRow r in dt.Rows)
                    {
                        if (r["MaKH"] != null && r["MaKH"].ToString() == maKhCu) { daCo = true; break; }
                    }
                    if (!daCo)
                    {
                        try
                        {
                            DataRow them = dt.NewRow();
                            DataTable dtOld = bus.LayThongKH(" AND MaKH = N'" + maKhCu.Replace("'", "''") + "' ");
                            if (dtOld != null && dtOld.Rows.Count > 0)
                            {
                                them["MaKH"] = dtOld.Rows[0]["MaKH"];
                                them["TenKH"] = dtOld.Rows[0]["TenKH"];
                            }
                            else
                            {
                                them["MaKH"] = maKhCu;
                                them["TenKH"] = maKhCu;
                            }
                            dt.Rows.InsertAt(them, 0);
                            dt.AcceptChanges();
                        }
                        catch { }
                    }
                }

                cbMaKH.BeginUpdate();
                cbMaKH.DataSource = null;
                cbMaKH.Items.Clear();
                cbMaKH.DataSource = dt;
                cbMaKH.DisplayMember = "TenKH";
                cbMaKH.ValueMember = "MaKH";
                cbMaKH.SelectedIndex = -1;
                cbMaKH.EndUpdate();
            }
            catch { }
        }
        void LoadCbMaNV()
        {
            try
            {
                DataTable dt = bus.LayThongNV("");
                if (dt == null) return;
                cbMaNV.BeginUpdate();
                cbMaNV.DataSource = null;
                cbMaNV.Items.Clear();
                cbMaNV.DataSource = dt;
                cbMaNV.DisplayMember = "TenNV";
                cbMaNV.ValueMember = "MaNV";
                cbMaNV.SelectedIndex = -1;
                cbMaNV.EndUpdate();
            }
            catch { }
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            // ✅ LOAD CB TRƯỚC TIÊN
            LoadCbMaKH();
            LoadCbMaNV();

            UIStyle.ApplyCrudForm(this, "QUẢN LÝ HÓA ĐƠN", btnThem, btnLuu, btnSua, btnXoa, msds);

            // 🛡️ BACKUP: nếu style làm mất DS → reload
            try { if (cbMaKH.DataSource == null || cbMaKH.Items.Count == 0) LoadCbMaKH(); } catch { }
            try { if (cbMaNV.DataSource == null || cbMaNV.Items.Count == 0) LoadCbMaNV(); } catch { }

            KhoaDieuKhien();
            HienThi("");
        }
        private void btnThem_Click(object sender, EventArgs e) { MoDieuKhien(); SetNull(); themmoi = true; }
        private void btnSua_Click(object sender, EventArgs e) { MoDieuKhien(); txtMaHD.Enabled = false; themmoi = false; }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try { ec.MaHD = txtMaHD.Text; bus.XoaDuLieu(ec); MessageBox.Show("Đã xóa thành công"); KhoaDieuKhien(); SetNull(); HienThi(""); }
            catch (Exception ex) { MessageBox.Show("Lỗi Không Thể Xóa: " + ex.Message); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "" || cbMaKH.SelectedValue == null) { MessageBox.Show("Xin mời nhập đầy đủ thông tin (Mã HĐ, chọn Khách Hàng)"); return; }
            try
            {
                ec.MaHD = txtMaHD.Text;
                DateTime ngayLapParsed;
                ec.NgayLap = DateTime.TryParse(txtNgayLap.Text, out ngayLapParsed) ? ngayLapParsed : DateTime.Now;
                ec.MaKH = (cbMaKH.SelectedValue != null) ? cbMaKH.SelectedValue.ToString() : "";
                ec.MaNV = (cbMaNV.SelectedValue != null) ? cbMaNV.SelectedValue.ToString() : "";
                if (themmoi)
                {
                    if (bus.KiemTraMaTrung(ec.MaHD)) { MessageBox.Show("Lỗi: Mã Hóa Đơn '" + ec.MaHD + "' ĐÃ TỒN TẠI! Vui lòng chọn mã khác."); return; }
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
                txtMaHD.Text = msds.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNgayLap.Text = msds.Rows[e.RowIndex].Cells[1].Value.ToString();
                string maKH = (msds.Rows[e.RowIndex].Cells[2].Value != null) ? msds.Rows[e.RowIndex].Cells[2].Value.ToString() : "";
                maKHLuuKhiCellClick = maKH;
                if (!string.IsNullOrEmpty(maKH))
                {
                    try
                    {
                        bool coTrongCb = false;
                        try
                        {
                            if (cbMaKH.Items != null)
                            {
                                System.Collections.IEnumerator en = cbMaKH.Items.GetEnumerator();
                                while (en.MoveNext())
                                {
                                    object it = en.Current;
                                    System.Data.DataRowView rv = it as System.Data.DataRowView;
                                    if (rv != null && rv.Row != null && rv.Row["MaKH"] != null && rv.Row["MaKH"].ToString() == maKH) { coTrongCb = true; break; }
                                }
                            }
                        }
                        catch { }
                        if (!coTrongCb) { LoadCbMaKH(); }
                    }
                    catch { }
                    if (cbMaKH.Items.Count > 0)
                    {
                        cbMaKH.SelectedValue = maKH;
                        if (cbMaKH.SelectedIndex < 0 && cbMaKH.Items.Count > 0) cbMaKH.Text = maKH;
                    }
                }
                string maNV = (msds.Rows[e.RowIndex].Cells[3].Value != null) ? msds.Rows[e.RowIndex].Cells[3].Value.ToString() : "";
                if (!string.IsNullOrEmpty(maNV) && cbMaNV.Items.Count > 0)
                {
                    cbMaNV.SelectedValue = maNV;
                    if (cbMaNV.SelectedIndex < 0 && cbMaNV.Items.Count > 0) cbMaNV.Text = maNV;
                }
            }
            catch { }
        }
    }
}
