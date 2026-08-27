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
    public partial class frmChiTietHoaDon : Form
    {
        public frmChiTietHoaDon() { InitializeComponent(); }
        Bus_ChiTietHoaDon bus = new Bus_ChiTietHoaDon();
        EC_ChiTietHoaDon ec = new EC_ChiTietHoaDon();
        Bus_Hang busHang = new Bus_Hang();
        bool themmoi;
        decimal soLuongCu = 0;
        Dictionary<string, string> mapTenHang = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int lastCellFormatHeaderTick = 0;

        // ==== HELPERS ====
        string S(object o) { return o == null ? "" : o.ToString(); }
        decimal D(object o) { decimal kq; if (o == null) return 0; decimal.TryParse(o.ToString(), out kq); return kq; }
        string Fmoney(decimal v) { try { if (v == 0) return ""; return v.ToString("#,##0"); } catch { return v.ToString(); } }
        object GetCellByName(DataGridViewRow row, string colName)
        {
            try
            {
                if (row == null || msds == null || msds.Columns == null || msds.Columns.Count == 0) return null;
                foreach (DataGridViewColumn c in msds.Columns)
                {
                    if (c != null && !string.IsNullOrEmpty(c.DataPropertyName) &&
                        string.Equals(c.DataPropertyName, colName, StringComparison.OrdinalIgnoreCase))
                    {
                        return row.Cells[c.Index].Value;
                    }
                }
                DataGridViewColumn c2 = msds.Columns[colName];
                if (c2 != null) return row.Cells[c2.Index].Value;
                return null;
            }
            catch { return null; }
        }

        // =============================================
        // CORE YÊU CẦU USER: REAL-TIME TÍNH THÀNH TIỀN
        // Tính lại mỗi khi Số Lượng / Đơn Giá thay đổi
        // =============================================
        void TinhThanhTienRealtime()
        {
            try
            {
                decimal sl = 0, dg = 0;
                decimal.TryParse(txtSoLuong.Text.Trim(), out sl);
                decimal.TryParse(txtDonGia.Text.Trim(), out dg);
                decimal tt = sl * dg;
                try
                {
                    if (txtThanhTien != null)
                    {
                        txtThanhTien.ReadOnly = false; // unlock tạm thời để gán giá trị tính toán
                        txtThanhTien.Text = Fmoney(tt);
                        txtThanhTien.ReadOnly = true;  // lock lại ngăn user gõ tay
                        txtThanhTien.BackColor = Color.FromArgb(248, 249, 250);
                    }
                }
                catch { }
            }
            catch { }
        }

        // ==== Bonus: Chọn Mã Hàng → TỰ FILL ĐƠN GIÁ (từ bảng Hàng DonGiaHang) ====
        void TuFillDonGiaKhiChonMaHang()
        {
            try
            {
                if (!themmoi) return; // chỉ tự fill đơn giá khi đang THÊM MỚI (không làm overwrite khi sửa)
                if (cbMaHang.SelectedValue == null || S(cbMaHang.SelectedValue) == "") return;
                string maHang = S(cbMaHang.SelectedValue).Replace("'", "''");
                DataTable dtHang = bus.LayThongHang(" WHERE MaHang = N'" + maHang + "' ");
                if (dtHang != null && dtHang.Rows.Count > 0)
                {
                    DataRow r = dtHang.Rows[0];
                    if (r["DonGiaHang"] != null && S(r["DonGiaHang"]) != "")
                    {
                        decimal donGia = D(r["DonGiaHang"]);
                        if (donGia > 0) txtDonGia.Text = Fmoney(donGia);
                        TinhThanhTienRealtime();
                    }
                }
            }
            catch { }
        }

        // ==== GÁN EVENTHANDLER REALTIME (runtime attach, không cần sửa Designer) ====
        void GanSuKienRealtime()
        {
            try
            {
                // Khi user gõ / thay đổi Số Lượng → tính lại Thành Tiền
                this.txtSoLuong.TextChanged += new EventHandler(delegate (object o, EventArgs e1) { TinhThanhTienRealtime(); });
                // Khi user gõ / thay đổi Đơn Giá → tính lại Thành Tiền
                this.txtDonGia.TextChanged += new EventHandler(delegate (object o, EventArgs e1) { TinhThanhTienRealtime(); });
                // Khi user chọn Mã Hàng từ dropdown → tự fill đơn giá + tính thành tiền
                this.cbMaHang.SelectedIndexChanged += new EventHandler(delegate (object o, EventArgs e1) { TuFillDonGiaKhiChonMaHang(); });
            }
            catch { }
        }

        void KhoaDieuKhien()
        {
            cbMaHD.Enabled = cbMaHang.Enabled = txtSoLuong.Enabled = txtDonGia.Enabled = txtThanhTien.Enabled = false;
            btnThem.Enabled = true; btnLuu.Enabled = false; btnSua.Enabled = true; btnXoa.Enabled = true;
            try { txtThanhTien.ReadOnly = true; txtThanhTien.BackColor = Color.FromArgb(248, 249, 250); } catch { }
        }
        void MoDieuKhien()
        {
            cbMaHD.Enabled = cbMaHang.Enabled = txtSoLuong.Enabled = txtDonGia.Enabled = txtThanhTien.Enabled = true;
            btnThem.Enabled = false; btnLuu.Enabled = true; btnSua.Enabled = false; btnXoa.Enabled = false;
            try { txtThanhTien.ReadOnly = true; txtThanhTien.BackColor = Color.FromArgb(248, 249, 250); } catch { }
        }
        void SetNull(bool xoaCaMaHD = true)
        {
            if (xoaCaMaHD) { try { cbMaHD.SelectedIndex = -1; } catch { } }
            try { cbMaHang.SelectedIndex = -1; } catch { }
            txtSoLuong.Text = ""; txtDonGia.Text = "";
            try { txtThanhTien.ReadOnly = false; txtThanhTien.Text = ""; txtThanhTien.ReadOnly = true; txtThanhTien.BackColor = Color.FromArgb(248, 249, 250); } catch { }
        }
        void HienThi(string where) { try { msds.DataSource = bus.TaoBang(where); } catch { } }

        void FillMapTenHang()
        {
            try
            {
                mapTenHang.Clear();
                DataTable dtAllHang = bus.LayThongHang("");
                if (dtAllHang != null)
                {
                    foreach (DataRow r in dtAllHang.Rows)
                    {
                        string ma = S(r["MaHang"]);
                        string ten = S(r["TenHang"]);
                        if (!string.IsNullOrEmpty(ma) && !mapTenHang.ContainsKey(ma))
                            mapTenHang[ma] = string.IsNullOrEmpty(ten) ? ma : ten;
                    }
                }
            }
            catch { }
        }

        void LoadCbMaHD()
        {
            try
            {
                DataTable dt = bus.LayThongHD("");
                if (dt == null) return;
                cbMaHD.BeginUpdate();
                cbMaHD.DataSource = null;
                cbMaHD.Items.Clear();
                cbMaHD.DataSource = dt;
                cbMaHD.DisplayMember = "MaHD_HienThi";
                cbMaHD.ValueMember = "MaHD";
                cbMaHD.SelectedIndex = -1;
                cbMaHD.EndUpdate();
            }
            catch { }
        }
        void LoadCbMaHang()
        {
            try
            {
                DataTable dt = bus.LayThongHang("");
                if (dt == null) return;
                cbMaHang.BeginUpdate();
                cbMaHang.DataSource = null;
                cbMaHang.Items.Clear();
                cbMaHang.DataSource = dt;
                cbMaHang.DisplayMember = "TenHang";
                cbMaHang.ValueMember = "MaHang";
                cbMaHang.SelectedIndex = -1;
                cbMaHang.EndUpdate();
            }
            catch { }
        }

        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            GanSuKienRealtime();

            LoadCbMaHD();
            LoadCbMaHang();
            FillMapTenHang();

            UIStyle.ApplyCrudForm(this, "QUẢN LÝ CHI TIẾT HÓA ĐƠN", btnThem, btnLuu, btnSua, btnXoa, msds);

            try { if (cbMaHD.DataSource == null || cbMaHD.Items.Count == 0) LoadCbMaHD(); } catch { }
            try { if (cbMaHang.DataSource == null || cbMaHang.Items.Count == 0) LoadCbMaHang(); } catch { }
            try { if (mapTenHang.Count == 0) FillMapTenHang(); } catch { }

            KhoaDieuKhien();
            HienThi("");
        }

        private void msds_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                int tickNow = Environment.TickCount;
                if (tickNow - lastCellFormatHeaderTick > 1000)
                {
                    lastCellFormatHeaderTick = tickNow;
                    try
                    {
                        if (msds.Columns.Count > 0 && msds.Columns[0] != null && msds.Columns[0].HeaderText != "Mã HĐ") msds.Columns[0].HeaderText = "Mã HĐ";
                        if (msds.Columns.Count > 1 && msds.Columns[1] != null && msds.Columns[1].HeaderText != "Tên Hàng Hóa") msds.Columns[1].HeaderText = "Tên Hàng Hóa";
                        if (msds.Columns.Count > 2 && msds.Columns[2] != null && msds.Columns[2].HeaderText != "Số Lượng Mua")
                        {
                            msds.Columns[2].HeaderText = "Số Lượng Mua";
                            msds.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            msds.Columns[2].DefaultCellStyle.Format = "#,##0";
                        }
                        if (msds.Columns.Count > 3 && msds.Columns[3] != null && msds.Columns[3].HeaderText != "Đơn Giá Bán")
                        {
                            msds.Columns[3].HeaderText = "Đơn Giá Bán";
                            msds.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            msds.Columns[3].DefaultCellStyle.Format = "#,##0";
                        }
                        if (msds.Columns.Count > 4 && msds.Columns[4] != null && msds.Columns[4].HeaderText != "Thành Tiền")
                        {
                            msds.Columns[4].HeaderText = "Thành Tiền";
                            msds.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            msds.Columns[4].DefaultCellStyle.Format = "#,##0";
                        }
                    }
                    catch { }
                }

                if (e.ColumnIndex == 1 && e.RowIndex >= 0 && msds.Columns[e.ColumnIndex].HeaderText == "Tên Hàng Hóa")
                {
                    string maHang = S(e.Value);
                    if (!string.IsNullOrEmpty(maHang))
                    {
                        string ten;
                        if (mapTenHang.TryGetValue(maHang, out ten) && !string.IsNullOrEmpty(ten))
                        {
                            e.Value = ten;
                            e.FormattingApplied = true;
                        }
                    }
                }
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MoDieuKhien();
            bool coMaHDRoi = cbMaHD.SelectedValue != null && S(cbMaHD.SelectedValue) != "";
            SetNull(xoaCaMaHD: !coMaHDRoi);
            themmoi = true;
            try { if (!coMaHDRoi) cbMaHD.Focus(); else cbMaHang.Focus(); } catch { }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cbMaHD.SelectedValue == null || cbMaHang.SelectedValue == null) { MessageBox.Show("Vui lòng chọn 1 dòng Chi Tiết HĐ để sửa"); return; }
            MoDieuKhien();
            cbMaHD.Enabled = false;
            cbMaHang.Enabled = false;
            themmoi = false;
            try { soLuongCu = bus.LaySoLuongCu(cbMaHD.SelectedValue.ToString(), cbMaHang.SelectedValue.ToString()); } catch { soLuongCu = 0; }
            TinhThanhTienRealtime();
            try { txtSoLuong.Focus(); txtSoLuong.SelectAll(); } catch { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbMaHD.SelectedValue == null || cbMaHang.SelectedValue == null) { MessageBox.Show("Vui lòng chọn 1 dòng Chi Tiết Hóa Đơn để xóa"); return; }
                string maHD = cbMaHD.SelectedValue.ToString();
                string maHang = cbMaHang.SelectedValue.ToString();
                decimal slCu = bus.LaySoLuongCu(maHD, maHang);
                ec.MaHD = maHD; ec.MaHang = maHang;
                if (MessageBox.Show(this, "Xác nhận xóa Chi tiết: [" + S(cbMaHD.Text) + " - " + S(cbMaHang.Text) + "] ?\nSố lượng (" + Fmoney(slCu) + ") sẽ được trả về kho.", "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bus.XoaDuLieu(ec);
                    if (slCu > 0) busHang.CapNhatSoLuongCon(maHang, slCu);
                    MessageBox.Show(this, "Đã xóa thành công\nĐã hoàn lại " + Fmoney(slCu) + " vào kho hàng: " + maHang, "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KhoaDieuKhien(); SetNull(); HienThi("");
                }
            }
            catch (Exception ex) { MessageBox.Show(this, "Lỗi Không Thể Xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbMaHD.SelectedValue == null || cbMaHang.SelectedValue == null) { MessageBox.Show(this, "Xin mời chọn Hóa Đơn và Hàng", "Thiếu Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal sl = 0, dg = 0;
            if (!decimal.TryParse(txtSoLuong.Text.Trim(), out sl) || sl <= 0) { MessageBox.Show(this, "Số Lượng phải là số lớn hơn 0!", "Thiếu Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning); try { txtSoLuong.Focus(); txtSoLuong.SelectAll(); } catch { } return; }
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out dg) || dg <= 0) { MessageBox.Show(this, "Đơn Giá phải là số lớn hơn 0!", "Thiếu Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning); try { txtDonGia.Focus(); txtDonGia.SelectAll(); } catch { } return; }
            decimal tt = sl * dg;
            string maHang = cbMaHang.SelectedValue.ToString();
            string maHD = cbMaHD.SelectedValue.ToString();
            string tenHang = S(cbMaHang.Text).Trim();

            try
            {
                if (themmoi)
                {
                    decimal slCon = busHang.LaySoLuongCon(maHang);
                    if (sl > slCon) { MessageBox.Show(this, "Tồn kho không đủ!\nMặt hàng [" + maHang + " - " + tenHang + "] chỉ còn " + Fmoney(slCon) + " trong kho.\nYêu cầu xuất: " + Fmoney(sl), "Hết Hàng", MessageBoxButtons.OK, MessageBoxIcon.Stop); try { txtSoLuong.Focus(); txtSoLuong.SelectAll(); } catch { } return; }
                    if (bus.KiemTra(maHD, maHang) > 0)
                    {
                        MessageBox.Show(this,
                            "TRÙNG CHI TIẾT TRONG CÙNG HÓA ĐƠN!\n" +
                            "Mã Hóa Đơn: " + maHD + "\n" +
                            "Mã Hàng    : " + maHang + " (" + tenHang + ")\n\n" +
                            "Mặt hàng NÀY ĐÃ CÓ trong hóa đơn trên rồi. Bạn muốn:\n" +
                            "  • Chọn MÃ HÀNG KHÁC để thêm sản phẩm mới vào hóa đơn, HOẶC\n" +
                            "  • Bấm SỬA để cập nhật số lượng cho chi tiết đã tồn tại.",
                            "Trùng Chi Tiết (Cùng Mã HĐ + Cùng Mã Hàng)",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ec.MaHD = maHD; ec.MaHang = maHang; ec.SoLuong = sl.ToString(); ec.DonGia = dg.ToString(); ec.ThanhTien = tt.ToString();
                    bus.ThemDuLieu(ec);
                    busHang.CapNhatSoLuongCon(maHang, -sl);
                    decimal slMoi = slCon - sl;
                    MessageBox.Show(this, "Đã thêm mới thành công\nThành tiền: " + Fmoney(tt) + "\nĐã trừ " + Fmoney(sl) + " khỏi kho [" + maHang + " - " + tenHang + "] (Còn lại: " + Fmoney(slMoi) + ")\n\n💡 Mã HĐ '" + maHD + "' được giữ lại — chọn mã hàng khác để thêm tiếp!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    decimal chenhLech = sl - soLuongCu;
                    if (chenhLech > 0)
                    {
                        decimal slCon = busHang.LaySoLuongCon(maHang);
                        if (chenhLech > slCon) { MessageBox.Show(this, "Tồn kho không đủ để tăng số lượng!\nMặt hàng [" + maHang + " - " + tenHang + "] chỉ còn " + Fmoney(slCon) + " trong kho.\nCần thêm: " + Fmoney(chenhLech), "Hết Hàng", MessageBoxButtons.OK, MessageBoxIcon.Stop); try { txtSoLuong.Focus(); txtSoLuong.SelectAll(); } catch { } return; }
                    }
                    ec.MaHD = maHD; ec.MaHang = maHang; ec.SoLuong = sl.ToString(); ec.DonGia = dg.ToString(); ec.ThanhTien = tt.ToString();
                    bus.SuaDuLieu(ec);
                    if (chenhLech != 0) busHang.CapNhatSoLuongCon(maHang, -chenhLech);
                    string msgChenh = "";
                    if (chenhLech > 0) msgChenh = "\nTăng SL mua: +" + Fmoney(chenhLech) + " → Trừ kho.";
                    else if (chenhLech < 0) msgChenh = "\nGiảm SL mua: " + Fmoney(chenhLech) + " → Hoàn " + Fmoney(-chenhLech) + " vào kho.";
                    else msgChenh = "\nSố lượng không thay đổi.";
                    MessageBox.Show(this, "Đã sửa thành công\nThành tiền mới: " + Fmoney(tt) + msgChenh, "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show(this, "Lỗi: " + ex.Message, "Lỗi Lưu", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (themmoi) SetNull(xoaCaMaHD: false); else SetNull(xoaCaMaHD: true);
            KhoaDieuKhien(); HienThi(""); soLuongCu = 0;
        }

        private void msds_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            KhoaDieuKhien();
            try
            {
                DataGridViewRow row = msds.Rows[e.RowIndex];

                string maHD = S(GetCellByName(row, "MaHD"));
                if (!string.IsNullOrEmpty(maHD) && cbMaHD.Items.Count > 0)
                {
                    cbMaHD.SelectedValue = maHD;
                    if (cbMaHD.SelectedIndex < 0) cbMaHD.Text = maHD;
                }
                string maHang = S(GetCellByName(row, "MaHang"));
                if (string.IsNullOrEmpty(maHang)) maHang = S(GetCellByName(row, "TenHang"));
                if (!string.IsNullOrEmpty(maHang) && cbMaHang.Items.Count > 0)
                {
                    cbMaHang.SelectedValue = maHang;
                    if (cbMaHang.SelectedIndex < 0) cbMaHang.Text = maHang;
                }
                decimal sl = D(GetCellByName(row, "SoLuongMua"));
                txtSoLuong.Text = Fmoney(sl);
                if (!string.IsNullOrEmpty(maHD) && !string.IsNullOrEmpty(maHang))
                {
                    try { soLuongCu = sl; } catch { soLuongCu = 0; }
                }
                txtDonGia.Text = Fmoney(D(GetCellByName(row, "DonGiaBan")));
                decimal ttCu = D(GetCellByName(row, "ThanhTien"));
                try { txtThanhTien.ReadOnly = false; txtThanhTien.Text = Fmoney(ttCu); txtThanhTien.ReadOnly = true; txtThanhTien.BackColor = Color.FromArgb(248, 249, 250); } catch { }
            }
            catch { }
        }
    }
}
