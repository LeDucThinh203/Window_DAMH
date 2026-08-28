namespace DoAn
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblXinChao = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.btnChiTiet = new System.Windows.Forms.Button();
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnHang = new System.Windows.Forms.Button();
            this.btnKhachHang = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.pnlCTNV = new System.Windows.Forms.Panel();
            this.lblMoTaNV = new System.Windows.Forms.Label();
            this.lblTenNV = new System.Windows.Forms.Label();
            this.lblIconNV = new System.Windows.Forms.Label();
            this.pnlCTCTHD = new System.Windows.Forms.Panel();
            this.lblMoTaCTHD = new System.Windows.Forms.Label();
            this.lblTenCTHD = new System.Windows.Forms.Label();
            this.lblIconCTHD = new System.Windows.Forms.Label();
            this.pnlCTHD = new System.Windows.Forms.Panel();
            this.lblMoTaHD = new System.Windows.Forms.Label();
            this.lblTenHD = new System.Windows.Forms.Label();
            this.lblIconHD = new System.Windows.Forms.Label();
            this.pnlCTHang = new System.Windows.Forms.Panel();
            this.lblMoTaHang = new System.Windows.Forms.Label();
            this.lblTenHang = new System.Windows.Forms.Label();
            this.lblIconHang = new System.Windows.Forms.Label();
            this.pnlCTKH = new System.Windows.Forms.Panel();
            this.lblMoTaKH = new System.Windows.Forms.Label();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.lblIconKH = new System.Windows.Forms.Label();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.lblWelcomeSub = new System.Windows.Forms.Label();
            this.lblWelcomeMain = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlTop.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.grpChucNang.SuspendLayout();
            this.pnlCTNV.SuspendLayout();
            this.pnlCTCTHD.SuspendLayout();
            this.pnlCTHD.SuspendLayout();
            this.pnlCTHang.SuspendLayout();
            this.pnlCTKH.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(97)))), ((int)(((byte)(141)))));
            this.pnlTop.Controls.Add(this.lblLogo);
            this.pnlTop.Controls.Add(this.pbAvatar);
            this.pnlTop.Controls.Add(this.lblXinChao);
            this.pnlTop.Controls.Add(this.lblThoiGian);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1264, 90);
            this.pnlTop.TabIndex = 0;
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(30, 28);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(315, 32);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "HỆ THỐNG QUẢN LÝ BÁN HÀNG";
            //
            // lblXinChao
            //
            this.lblXinChao.BackColor = System.Drawing.Color.Transparent;
            this.lblXinChao.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblXinChao.ForeColor = System.Drawing.Color.White;
            this.lblXinChao.Location = new System.Drawing.Point(800, 20);
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(434, 25);
            this.lblXinChao.TabIndex = 1;
            this.lblXinChao.Text = "Xin chào!";
            this.lblXinChao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblThoiGian
            //
            this.lblThoiGian.BackColor = System.Drawing.Color.Transparent;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(206)))), ((int)(((byte)(232)))));
            this.lblThoiGian.Location = new System.Drawing.Point(800, 52);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(434, 20);
            this.lblThoiGian.TabIndex = 2;
            this.lblThoiGian.Text = "--";
            this.lblThoiGian.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pbAvatar
            //
            this.pbAvatar.BackColor = System.Drawing.Color.Transparent;
            this.pbAvatar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbAvatar.Location = new System.Drawing.Point(730, 13);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(64, 64);
            this.pbAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAvatar.TabIndex = 3;
            this.pbAvatar.TabStop = false;
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnNhanVien);
            this.pnlSidebar.Controls.Add(this.btnChiTiet);
            this.pnlSidebar.Controls.Add(this.btnHoaDon);
            this.pnlSidebar.Controls.Add(this.btnHang);
            this.pnlSidebar.Controls.Add(this.btnKhachHang);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnThoat);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 90);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(260, 601);
            this.pnlSidebar.TabIndex = 1;
            //
            // btnNhanVien
            //
            this.btnNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhanVien.FlatAppearance.BorderSize = 0;
            this.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnNhanVien.Location = new System.Drawing.Point(20, 295);
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.Size = new System.Drawing.Size(220, 55);
            this.btnNhanVien.TabIndex = 4;
            this.btnNhanVien.Text = "QUẢN LÝ NHÂN VIÊN";
            this.btnNhanVien.UseVisualStyleBackColor = false;
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            //
            // btnChiTiet
            //
            this.btnChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnChiTiet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChiTiet.FlatAppearance.BorderSize = 0;
            this.btnChiTiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChiTiet.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnChiTiet.ForeColor = System.Drawing.Color.White;
            this.btnChiTiet.Location = new System.Drawing.Point(20, 230);
            this.btnChiTiet.Name = "btnChiTiet";
            this.btnChiTiet.Size = new System.Drawing.Size(220, 55);
            this.btnChiTiet.TabIndex = 3;
            this.btnChiTiet.Text = "QUẢN LÝ CHI TIẾT HĐ";
            this.btnChiTiet.UseVisualStyleBackColor = false;
            this.btnChiTiet.Click += new System.EventHandler(this.btnChiTiet_Click);
            //
            // btnHoaDon
            //
            this.btnHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHoaDon.FlatAppearance.BorderSize = 0;
            this.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.Location = new System.Drawing.Point(20, 165);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Size = new System.Drawing.Size(220, 55);
            this.btnHoaDon.TabIndex = 2;
            this.btnHoaDon.Text = "QUẢN LÝ HÓA ĐƠN";
            this.btnHoaDon.UseVisualStyleBackColor = false;
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);
            //
            // btnHang
            //
            this.btnHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHang.FlatAppearance.BorderSize = 0;
            this.btnHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHang.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHang.ForeColor = System.Drawing.Color.White;
            this.btnHang.Location = new System.Drawing.Point(20, 100);
            this.btnHang.Name = "btnHang";
            this.btnHang.Size = new System.Drawing.Size(220, 55);
            this.btnHang.TabIndex = 1;
            this.btnHang.Text = "QUẢN LÝ HÀNG HÓA";
            this.btnHang.UseVisualStyleBackColor = false;
            this.btnHang.Click += new System.EventHandler(this.btnHang_Click);
            //
            // btnKhachHang
            //
            this.btnKhachHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhachHang.FlatAppearance.BorderSize = 0;
            this.btnKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnKhachHang.Location = new System.Drawing.Point(20, 35);
            this.btnKhachHang.Name = "btnKhachHang";
            this.btnKhachHang.Size = new System.Drawing.Size(220, 55);
            this.btnKhachHang.TabIndex = 0;
            this.btnKhachHang.Text = "QUẢN LÝ KHÁCH HÀNG";
            this.btnKhachHang.UseVisualStyleBackColor = false;
            this.btnKhachHang.Click += new System.EventHandler(this.btnKhachHang_Click);
            //
            // btnDangXuat
            //
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(20, 400);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(220, 55);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "ĐĂNG XUẤT TÀI KHOẢN";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            //
            // btnThoat
            //
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(20, 470);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(220, 55);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "THOÁT CHƯƠNG TRÌNH";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlContent.Controls.Add(this.grpChucNang);
            this.pnlContent.Controls.Add(this.pnlWelcome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(260, 90);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(25);
            this.pnlContent.Size = new System.Drawing.Size(1004, 601);
            this.pnlContent.TabIndex = 2;
            //
            // grpChucNang
            //
            this.grpChucNang.BackColor = System.Drawing.Color.White;
            this.grpChucNang.Controls.Add(this.pnlCTNV);
            this.grpChucNang.Controls.Add(this.pnlCTCTHD);
            this.grpChucNang.Controls.Add(this.pnlCTHD);
            this.grpChucNang.Controls.Add(this.pnlCTHang);
            this.grpChucNang.Controls.Add(this.pnlCTKH);
            this.grpChucNang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChucNang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpChucNang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(97)))), ((int)(((byte)(141)))));
            this.grpChucNang.Location = new System.Drawing.Point(25, 200);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Padding = new System.Windows.Forms.Padding(20);
            this.grpChucNang.Size = new System.Drawing.Size(954, 376);
            this.grpChucNang.TabIndex = 1;
            this.grpChucNang.TabStop = false;
            this.grpChucNang.Text = "DANH MỤC CHỨC NĂNG CHÍNH";
            //
            // pnlCTNV
            //
            this.pnlCTNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCTNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCTNV.Controls.Add(this.lblMoTaNV);
            this.pnlCTNV.Controls.Add(this.lblTenNV);
            this.pnlCTNV.Controls.Add(this.lblIconNV);
            this.pnlCTNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCTNV.Location = new System.Drawing.Point(260, 215);
            this.pnlCTNV.Name = "pnlCTNV";
            this.pnlCTNV.Size = new System.Drawing.Size(220, 140);
            this.pnlCTNV.TabIndex = 4;
            //
            // lblMoTaNV
            //
            this.lblMoTaNV.AutoSize = true;
            this.lblMoTaNV.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMoTaNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblMoTaNV.Location = new System.Drawing.Point(25, 108);
            this.lblMoTaNV.Name = "lblMoTaNV";
            this.lblMoTaNV.Size = new System.Drawing.Size(176, 15);
            this.lblMoTaNV.TabIndex = 2;
            this.lblMoTaNV.Text = "Quản lý tài khoản & thông tin nhân sự";
            //
            // lblTenNV
            //
            this.lblTenNV.AutoSize = true;
            this.lblTenNV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenNV.Location = new System.Drawing.Point(25, 75);
            this.lblTenNV.Name = "lblTenNV";
            this.lblTenNV.Size = new System.Drawing.Size(92, 19);
            this.lblTenNV.TabIndex = 1;
            this.lblTenNV.Text = "NHÂN VIÊN";
            //
            // lblIconNV
            //
            this.lblIconNV.AutoSize = true;
            this.lblIconNV.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIconNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblIconNV.Location = new System.Drawing.Point(20, 18);
            this.lblIconNV.Name = "lblIconNV";
            this.lblIconNV.Size = new System.Drawing.Size(59, 47);
            this.lblIconNV.TabIndex = 0;
            this.lblIconNV.Text = "👔";
            //
            // pnlCTCTHD
            //
            this.pnlCTCTHD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCTCTHD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCTCTHD.Controls.Add(this.lblMoTaCTHD);
            this.pnlCTCTHD.Controls.Add(this.lblTenCTHD);
            this.pnlCTCTHD.Controls.Add(this.lblIconCTHD);
            this.pnlCTCTHD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCTCTHD.Location = new System.Drawing.Point(20, 215);
            this.pnlCTCTHD.Name = "pnlCTCTHD";
            this.pnlCTCTHD.Size = new System.Drawing.Size(220, 140);
            this.pnlCTCTHD.TabIndex = 3;
            //
            // lblMoTaCTHD
            //
            this.lblMoTaCTHD.AutoSize = true;
            this.lblMoTaCTHD.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMoTaCTHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblMoTaCTHD.Location = new System.Drawing.Point(25, 108);
            this.lblMoTaCTHD.Name = "lblMoTaCTHD";
            this.lblMoTaCTHD.Size = new System.Drawing.Size(149, 15);
            this.lblMoTaCTHD.TabIndex = 2;
            this.lblMoTaCTHD.Text = "Chi tiết từng dòng mặt hàng trong HD";
            //
            // lblTenCTHD
            //
            this.lblTenCTHD.AutoSize = true;
            this.lblTenCTHD.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenCTHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenCTHD.Location = new System.Drawing.Point(25, 75);
            this.lblTenCTHD.Name = "lblTenCTHD";
            this.lblTenCTHD.Size = new System.Drawing.Size(122, 19);
            this.lblTenCTHD.TabIndex = 1;
            this.lblTenCTHD.Text = "CHI TIẾT HÓA ĐƠN";
            //
            // lblIconCTHD
            //
            this.lblIconCTHD.AutoSize = true;
            this.lblIconCTHD.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIconCTHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblIconCTHD.Location = new System.Drawing.Point(20, 18);
            this.lblIconCTHD.Name = "lblIconCTHD";
            this.lblIconCTHD.Size = new System.Drawing.Size(59, 47);
            this.lblIconCTHD.TabIndex = 0;
            this.lblIconCTHD.Text = "📊";
            //
            // pnlCTHD
            //
            this.pnlCTHD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCTHD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCTHD.Controls.Add(this.lblMoTaHD);
            this.pnlCTHD.Controls.Add(this.lblTenHD);
            this.pnlCTHD.Controls.Add(this.lblIconHD);
            this.pnlCTHD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCTHD.Location = new System.Drawing.Point(500, 55);
            this.pnlCTHD.Name = "pnlCTHD";
            this.pnlCTHD.Size = new System.Drawing.Size(220, 140);
            this.pnlCTHD.TabIndex = 2;
            //
            // lblMoTaHD
            //
            this.lblMoTaHD.AutoSize = true;
            this.lblMoTaHD.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMoTaHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblMoTaHD.Location = new System.Drawing.Point(25, 108);
            this.lblMoTaHD.Name = "lblMoTaHD";
            this.lblMoTaHD.Size = new System.Drawing.Size(155, 15);
            this.lblMoTaHD.TabIndex = 2;
            this.lblMoTaHD.Text = "Lập & quản lý hóa đơn bán hàng";
            //
            // lblTenHD
            //
            this.lblTenHD.AutoSize = true;
            this.lblTenHD.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenHD.Location = new System.Drawing.Point(25, 75);
            this.lblTenHD.Name = "lblTenHD";
            this.lblTenHD.Size = new System.Drawing.Size(79, 19);
            this.lblTenHD.TabIndex = 1;
            this.lblTenHD.Text = "HÓA ĐƠN";
            //
            // lblIconHD
            //
            this.lblIconHD.AutoSize = true;
            this.lblIconHD.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIconHD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblIconHD.Location = new System.Drawing.Point(20, 18);
            this.lblIconHD.Name = "lblIconHD";
            this.lblIconHD.Size = new System.Drawing.Size(59, 47);
            this.lblIconHD.TabIndex = 0;
            this.lblIconHD.Text = "📝";
            //
            // pnlCTHang
            //
            this.pnlCTHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCTHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCTHang.Controls.Add(this.lblMoTaHang);
            this.pnlCTHang.Controls.Add(this.lblTenHang);
            this.pnlCTHang.Controls.Add(this.lblIconHang);
            this.pnlCTHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCTHang.Location = new System.Drawing.Point(260, 55);
            this.pnlCTHang.Name = "pnlCTHang";
            this.pnlCTHang.Size = new System.Drawing.Size(220, 140);
            this.pnlCTHang.TabIndex = 1;
            //
            // lblMoTaHang
            //
            this.lblMoTaHang.AutoSize = true;
            this.lblMoTaHang.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMoTaHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblMoTaHang.Location = new System.Drawing.Point(25, 108);
            this.lblMoTaHang.Name = "lblMoTaHang";
            this.lblMoTaHang.Size = new System.Drawing.Size(168, 15);
            this.lblMoTaHang.TabIndex = 2;
            this.lblMoTaHang.Text = "Quản lý danh mục & tồn kho sản phẩm";
            //
            // lblTenHang
            //
            this.lblTenHang.AutoSize = true;
            this.lblTenHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenHang.Location = new System.Drawing.Point(25, 75);
            this.lblTenHang.Name = "lblTenHang";
            this.lblTenHang.Size = new System.Drawing.Size(86, 19);
            this.lblTenHang.TabIndex = 1;
            this.lblTenHang.Text = "HÀNG HÓA";
            //
            // lblIconHang
            //
            this.lblIconHang.AutoSize = true;
            this.lblIconHang.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIconHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblIconHang.Location = new System.Drawing.Point(20, 18);
            this.lblIconHang.Name = "lblIconHang";
            this.lblIconHang.Size = new System.Drawing.Size(59, 47);
            this.lblIconHang.TabIndex = 0;
            this.lblIconHang.Text = "📦";
            //
            // pnlCTKH
            //
            this.pnlCTKH.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCTKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCTKH.Controls.Add(this.lblMoTaKH);
            this.pnlCTKH.Controls.Add(this.lblTenKH);
            this.pnlCTKH.Controls.Add(this.lblIconKH);
            this.pnlCTKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCTKH.Location = new System.Drawing.Point(20, 55);
            this.pnlCTKH.Name = "pnlCTKH";
            this.pnlCTKH.Size = new System.Drawing.Size(220, 140);
            this.pnlCTKH.TabIndex = 0;
            //
            // lblMoTaKH
            //
            this.lblMoTaKH.AutoSize = true;
            this.lblMoTaKH.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMoTaKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblMoTaKH.Location = new System.Drawing.Point(25, 108);
            this.lblMoTaKH.Name = "lblMoTaKH";
            this.lblMoTaKH.Size = new System.Drawing.Size(156, 15);
            this.lblMoTaKH.TabIndex = 2;
            this.lblMoTaKH.Text = "Quản lý danh sách khách hàng (KH)";
            //
            // lblTenKH
            //
            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTenKH.Location = new System.Drawing.Point(25, 75);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Size = new System.Drawing.Size(99, 19);
            this.lblTenKH.TabIndex = 1;
            this.lblTenKH.Text = "KHÁCH HÀNG";
            //
            // lblIconKH
            //
            this.lblIconKH.AutoSize = true;
            this.lblIconKH.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblIconKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblIconKH.Location = new System.Drawing.Point(20, 18);
            this.lblIconKH.Name = "lblIconKH";
            this.lblIconKH.Size = new System.Drawing.Size(59, 47);
            this.lblIconKH.TabIndex = 0;
            this.lblIconKH.Text = "👥";
            //
            // pnlWelcome
            //
            this.pnlWelcome.BackColor = System.Drawing.Color.White;
            this.pnlWelcome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWelcome.Controls.Add(this.lblWelcomeSub);
            this.pnlWelcome.Controls.Add(this.lblWelcomeMain);
            this.pnlWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWelcome.Location = new System.Drawing.Point(25, 25);
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Size = new System.Drawing.Size(954, 160);
            this.pnlWelcome.TabIndex = 0;
            //
            // lblWelcomeSub
            //
            this.lblWelcomeSub.AutoSize = true;
            this.lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcomeSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblWelcomeSub.Location = new System.Drawing.Point(45, 90);
            this.lblWelcomeSub.Name = "lblWelcomeSub";
            this.lblWelcomeSub.Size = new System.Drawing.Size(650, 20);
            this.lblWelcomeSub.TabIndex = 1;
            this.lblWelcomeSub.Text = "Chọn chức năng ở thanh Sidebar bên trái hoặc chọn một thẻ bên dưới để bắt đầu quản lý.";
            //
            // lblWelcomeMain
            //
            this.lblWelcomeMain.AutoSize = true;
            this.lblWelcomeMain.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeMain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(97)))), ((int)(((byte)(141)))));
            this.lblWelcomeMain.Location = new System.Drawing.Point(42, 38);
            this.lblWelcomeMain.Name = "lblWelcomeMain";
            this.lblWelcomeMain.Size = new System.Drawing.Size(720, 37);
            this.lblWelcomeMain.TabIndex = 0;
            this.lblWelcomeMain.Text = "XIN CHÀO ĐẾN VỚI BỘ PHẬN QUẢN LÝ TRUNG TÂM";
            //
            // timer1
            //
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // frmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1264, 691);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.MinimumSize = new System.Drawing.Size(1366, 768);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Bán Hàng - Trang chủ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.grpChucNang.ResumeLayout(false);
            this.pnlCTNV.ResumeLayout(false);
            this.pnlCTNV.PerformLayout();
            this.pnlCTCTHD.ResumeLayout(false);
            this.pnlCTCTHD.PerformLayout();
            this.pnlCTHD.ResumeLayout(false);
            this.pnlCTHD.PerformLayout();
            this.pnlCTHang.ResumeLayout(false);
            this.pnlCTHang.PerformLayout();
            this.pnlCTKH.ResumeLayout(false);
            this.pnlCTKH.PerformLayout();
            this.pnlWelcome.ResumeLayout(false);
            this.pnlWelcome.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnChiTiet;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnHang;
        private System.Windows.Forms.Button btnKhachHang;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Label lblWelcomeMain;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel pnlCTKH;
        private System.Windows.Forms.Label lblMoTaKH;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.Label lblIconKH;
        private System.Windows.Forms.Panel pnlCTNV;
        private System.Windows.Forms.Label lblMoTaNV;
        private System.Windows.Forms.Label lblTenNV;
        private System.Windows.Forms.Label lblIconNV;
        private System.Windows.Forms.Panel pnlCTCTHD;
        private System.Windows.Forms.Label lblMoTaCTHD;
        private System.Windows.Forms.Label lblTenCTHD;
        private System.Windows.Forms.Label lblIconCTHD;
        private System.Windows.Forms.Panel pnlCTHD;
        private System.Windows.Forms.Label lblMoTaHD;
        private System.Windows.Forms.Label lblTenHD;
        private System.Windows.Forms.Label lblIconHD;
        private System.Windows.Forms.Panel pnlCTHang;
        private System.Windows.Forms.Label lblMoTaHang;
        private System.Windows.Forms.Label lblTenHang;
        private System.Windows.Forms.Label lblIconHang;
        private System.Windows.Forms.PictureBox pbAvatar;
    }
}
