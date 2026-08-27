namespace DoAn
{
    partial class frmChiTietHoaDon
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtThanhTien = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbMaHang = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbMaHD = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.msds = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.msds)).BeginInit();
            this.SuspendLayout();

            this.panel1.Controls.Add(this.txtThanhTien); this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtDonGia); this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtSoLuong); this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cbMaHang); this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbMaHD); this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top; this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1"; this.panel1.Size = new System.Drawing.Size(1050, 120); this.panel1.TabIndex = 0;

            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label1.Location = new System.Drawing.Point(30, 30); this.label1.Name = "label1"; this.label1.Size = new System.Drawing.Size(100, 20); this.label1.TabIndex = 0; this.label1.Text = "Mã HĐ:";
            this.cbMaHD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbMaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbMaHD.Location = new System.Drawing.Point(150, 27); this.cbMaHD.Name = "cbMaHD"; this.cbMaHD.Size = new System.Drawing.Size(340, 26); this.cbMaHD.TabIndex = 0;

            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label2.Location = new System.Drawing.Point(520, 30); this.label2.Name = "label2"; this.label2.Size = new System.Drawing.Size(100, 20); this.label2.TabIndex = 2; this.label2.Text = "Mã Hàng:";
            this.cbMaHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbMaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbMaHang.Location = new System.Drawing.Point(620, 27); this.cbMaHang.Name = "cbMaHang"; this.cbMaHang.Size = new System.Drawing.Size(340, 26); this.cbMaHang.TabIndex = 1;

            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label3.Location = new System.Drawing.Point(30, 75); this.label3.Name = "label3"; this.label3.Size = new System.Drawing.Size(100, 20); this.label3.TabIndex = 4; this.label3.Text = "Số Lượng:";
            this.txtSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtSoLuong.Location = new System.Drawing.Point(150, 72); this.txtSoLuong.Name = "txtSoLuong"; this.txtSoLuong.Size = new System.Drawing.Size(200, 24); this.txtSoLuong.TabIndex = 2; this.txtSoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label4.Location = new System.Drawing.Point(380, 75); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(100, 20); this.label4.TabIndex = 6; this.label4.Text = "Đơn Giá:";
            this.txtDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtDonGia.Location = new System.Drawing.Point(490, 72); this.txtDonGia.Name = "txtDonGia"; this.txtDonGia.Size = new System.Drawing.Size(200, 24); this.txtDonGia.TabIndex = 3; this.txtDonGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.label5.AutoSize = true; this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label5.Location = new System.Drawing.Point(720, 75); this.label5.Name = "label5"; this.label5.Size = new System.Drawing.Size(110, 20); this.label5.TabIndex = 8; this.label5.Text = "Thành Tiền:";
            this.txtThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.txtThanhTien.Location = new System.Drawing.Point(830, 72); this.txtThanhTien.Name = "txtThanhTien"; this.txtThanhTien.Size = new System.Drawing.Size(200, 24); this.txtThanhTien.TabIndex = 4; this.txtThanhTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right; this.txtThanhTien.ReadOnly = true; this.txtThanhTien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));

            this.panel2.Controls.Add(this.btnXoa); this.panel2.Controls.Add(this.btnSua); this.panel2.Controls.Add(this.btnLuu); this.panel2.Controls.Add(this.btnThem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top; this.panel2.Location = new System.Drawing.Point(0, 120); this.panel2.Name = "panel2"; this.panel2.Size = new System.Drawing.Size(1050, 65); this.panel2.TabIndex = 1;

            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnThem.Location = new System.Drawing.Point(25, 15); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(120, 38); this.btnThem.TabIndex = 0; this.btnThem.Text = "Thêm Mới"; this.btnThem.UseVisualStyleBackColor = true; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnLuu.Location = new System.Drawing.Point(160, 15); this.btnLuu.Name = "btnLuu"; this.btnLuu.Size = new System.Drawing.Size(120, 38); this.btnLuu.TabIndex = 1; this.btnLuu.Text = "Lưu"; this.btnLuu.UseVisualStyleBackColor = true; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnSua.Location = new System.Drawing.Point(295, 15); this.btnSua.Name = "btnSua"; this.btnSua.Size = new System.Drawing.Size(120, 38); this.btnSua.TabIndex = 2; this.btnSua.Text = "Sửa"; this.btnSua.UseVisualStyleBackColor = true; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnXoa.Location = new System.Drawing.Point(430, 15); this.btnXoa.Name = "btnXoa"; this.btnXoa.Size = new System.Drawing.Size(120, 38); this.btnXoa.TabIndex = 3; this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.msds.AllowUserToAddRows = false; this.msds.AllowUserToDeleteRows = false; this.msds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.msds.AutoGenerateColumns = false;
            this.msds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.msds.Dock = System.Windows.Forms.DockStyle.Fill; this.msds.Location = new System.Drawing.Point(0, 185); this.msds.Name = "msds"; this.msds.ReadOnly = true;
            this.msds.RowHeadersVisible = false; this.msds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.msds.Size = new System.Drawing.Size(1050, 465); this.msds.TabIndex = 2;

            System.Windows.Forms.DataGridViewTextBoxColumn col1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col1.DataPropertyName = "MaHD"; col1.HeaderText = "Mã HĐ"; col1.Name = "colMaHD"; col1.MinimumWidth = 90; col1.FillWeight = 12;
            this.msds.Columns.Add(col1);

            System.Windows.Forms.DataGridViewTextBoxColumn col2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col2.DataPropertyName = "MaHang"; col2.HeaderText = "Tên Hàng Hóa"; col2.Name = "colTenHang"; col2.MinimumWidth = 280; col2.FillWeight = 36;
            this.msds.Columns.Add(col2);

            System.Windows.Forms.DataGridViewTextBoxColumn col3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col3.DataPropertyName = "SoLuongMua"; col3.HeaderText = "Số Lượng Mua"; col3.Name = "colSL"; col3.MinimumWidth = 120; col3.FillWeight = 15;
            col3.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            col3.DefaultCellStyle.Format = "#,##0";
            this.msds.Columns.Add(col3);

            System.Windows.Forms.DataGridViewTextBoxColumn col4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col4.DataPropertyName = "DonGiaBan"; col4.HeaderText = "Đơn Giá Bán"; col4.Name = "colDG"; col4.MinimumWidth = 140; col4.FillWeight = 17;
            col4.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            col4.DefaultCellStyle.Format = "#,##0";
            this.msds.Columns.Add(col4);

            System.Windows.Forms.DataGridViewTextBoxColumn col5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col5.DataPropertyName = "ThanhTien"; col5.HeaderText = "Thành Tiền"; col5.Name = "colTT"; col5.MinimumWidth = 150; col5.FillWeight = 20;
            col5.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            col5.DefaultCellStyle.Format = "#,##0";
            this.msds.Columns.Add(col5);

            this.msds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.msds_CellClick);
            this.msds.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.msds_CellFormatting);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 650); this.Controls.Add(this.msds); this.Controls.Add(this.panel2); this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox = false; this.Name = "frmChiTietHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "[BUILD MOI] === QUAN LY CHI TIET HOA DON ===";
            this.Load += new System.EventHandler(this.frmChiTietHoaDon_Load);
            this.panel1.ResumeLayout(false); this.panel1.PerformLayout(); this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.msds)).EndInit(); this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView msds;
        private System.Windows.Forms.ComboBox cbMaHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbMaHang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
