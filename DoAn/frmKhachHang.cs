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
using QuanLyBanHangDAL;

namespace DoAn
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        Bus_KhachHang bus = new Bus_KhachHang();
        EC_KhachHang ec = new EC_KhachHang();
        bool themmoi;
        void KhoaDieuKhien()
        {
            txtMa.Enabled = false;
            txtTen.Enabled = false;
            txtDC.Enabled = false;
            txtDt.Enabled = false;
            cbLoai.Enabled = false;
            cbTinhTrang.Enabled = false;

            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        void MoDieuKhien()
        {
            txtMa.Enabled = true;
            txtTen.Enabled = true;
            txtDC.Enabled = true;
            txtDt.Enabled = true;
            cbLoai.Enabled = true;
            cbTinhTrang.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        void SetNull()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtDC.Text = "";
            txtDt.Text = "";
            cbLoai.Text = "Khách Lẻ";
            cbTinhTrang.Text = "Hoạt động";
        }
        void HienThi(string where)
        {
            msds.DataSource = bus.TaoBang(where);
        }
        string ChuyenTinhTrangSangText(string tt)
        {
            if (tt == null || tt.Trim() == "") return "Hoạt động";
            string s = tt.Trim().ToLower();
            if (s == "true" || s == "1" || s == "hoạt động" || s == "hoat dong") return "Hoạt động";
            if (s == "false" || s == "0" || s == "ngưng hoạt động" || s == "ngung hoat dong") return "Ngưng hoạt động";
            return tt;
        }
        string ChuyenTextThanhTinhTrang(string text)
        {
            if (text == "Hoạt động") return "Hoạt động";
            if (text == "Ngưng hoạt động") return "Ngưng hoạt động";
            return text;
        }
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            cbTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cbTinhTrang.Items.Count == 0)
            {
                cbTinhTrang.Items.Add("Hoạt động");
                cbTinhTrang.Items.Add("Ngưng hoạt động");
            }
            UIStyle.ApplyCrudForm(this, "QUẢN LÝ KHÁCH HÀNG", btnThem, btnLuu, btnSua, btnXoa, msds);
            KhoaDieuKhien();
            HienThi("");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MoDieuKhien();
            SetNull();
            themmoi = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            MoDieuKhien();
            txtMa.Enabled=false;
            themmoi = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                ec.MaKh = txtMa.Text;
                bus.XoaDuLieu(ec);
                MessageBox.Show("Đã xóa thành công");
                KhoaDieuKhien();
                SetNull();
                HienThi("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Không Thể Xóa: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if(txtMa.Text == "" ||  txtTen.Text =="")
            {
                MessageBox.Show("Xin mời nhập đầy đủ thông tin");
                return;
            }
            if (themmoi == true)
            {
                try
                {
                    ec.MaKh = txtMa.Text;
                    if (bus.KiemTraMaTrung(ec.MaKh)) { MessageBox.Show("Lỗi: Mã Khách Hàng '" + ec.MaKh + "' ĐÃ TỒN TẠI! Vui lòng chọn mã khác."); return; }
                    ec.TenKH = txtTen.Text;
                    ec.DiaChi = txtDC.Text;
                    ec.DienThoai = txtDt.Text;
                    ec.MaLoai = cbLoai.Text;
                    ec.TinhTrang = cbTinhTrang.Text;
                    bus.ThemDuLieu(ec);
                    MessageBox.Show("Đã thêm mới thành công");
                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                    return;
                }
            }
            else
            {
                try
                {
                    ec.MaKh = txtMa.Text;
                    ec.TenKH = txtTen.Text;
                    ec.DiaChi = txtDC.Text;
                    ec.DienThoai = txtDt.Text;
                    ec.MaLoai = cbLoai.Text;
                    ec.TinhTrang = cbTinhTrang.Text;
                    bus.SuaDuLieu(ec);
                    MessageBox.Show("Đã sửa thành công");
                  
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                    return;
                }
            }
            SetNull();
            KhoaDieuKhien();
            HienThi("");
        }

        private void msds_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            KhoaDieuKhien();
            try
            {
               
                txtMa.Text = msds.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTen.Text = msds.Rows[e.RowIndex].Cells[1].Value.ToString();
                cbLoai.Text = msds.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtDC.Text = msds.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtDt.Text = msds.Rows[e.RowIndex].Cells[4].Value.ToString();
                string tt = msds.Rows[e.RowIndex].Cells[5].Value == null ? "" : msds.Rows[e.RowIndex].Cells[5].Value.ToString();
                cbTinhTrang.Text = ChuyenTinhTrangSangText(tt);
            }
            catch { 

            }
        }
        private void msds_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 5 && e.Value != null)
                {
                    e.Value = ChuyenTinhTrangSangText(e.Value.ToString());
                    e.FormattingApplied = true;
                }
            }
            catch { }
        }
    }
}
