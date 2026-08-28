namespace DoAn
{
    partial class frmHang
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnXoaAnh = new System.Windows.Forms.Button();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.picHinhAnh = new System.Windows.Forms.PictureBox();
            this.txtHinhAnh = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSLCon = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbNhaSX = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbDVT = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.msds = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHinhAnh)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.msds)).BeginInit();
            this.SuspendLayout();

            this.panel1.Controls.Add(this.btnXoaAnh);
            this.panel1.Controls.Add(this.btnChonAnh);
            this.panel1.Controls.Add(this.picHinhAnh);
            this.panel1.Controls.Add(this.txtHinhAnh); this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtSLCon); this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtMoTa); this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cbNhaSX); this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtDonGia); this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbDVT); this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtTen); this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtMa); this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top; this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1"; this.panel1.Size = new System.Drawing.Size(1450, 230); this.panel1.TabIndex = 0;

            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label1.Location = new System.Drawing.Point(30, 25); this.label1.Name = "label1"; this.label1.Size = new System.Drawing.Size(90, 20); this.label1.TabIndex = 0; this.label1.Text = "Mã Hàng:";
            this.txtMa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtMa.Location = new System.Drawing.Point(140, 22); this.txtMa.Name = "txtMa"; this.txtMa.Size = new System.Drawing.Size(200, 24); this.txtMa.TabIndex = 0;

            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label2.Location = new System.Drawing.Point(380, 25); this.label2.Name = "label2"; this.label2.Size = new System.Drawing.Size(95, 20); this.label2.TabIndex = 2; this.label2.Text = "Tên Hàng:";
            this.txtTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtTen.Location = new System.Drawing.Point(490, 22); this.txtTen.Name = "txtTen"; this.txtTen.Size = new System.Drawing.Size(200, 24); this.txtTen.TabIndex = 1;

            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label3.Location = new System.Drawing.Point(30, 65); this.label3.Name = "label3"; this.label3.Size = new System.Drawing.Size(90, 20); this.label3.TabIndex = 4; this.label3.Text = "ĐVT:";
            this.cbDVT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbDVT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbDVT.Location = new System.Drawing.Point(140, 62); this.cbDVT.Name = "cbDVT"; this.cbDVT.Size = new System.Drawing.Size(200, 26); this.cbDVT.TabIndex = 2;

            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label4.Location = new System.Drawing.Point(380, 65); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(100, 20); this.label4.TabIndex = 6; this.label4.Text = "Đơn Giá:";
            this.txtDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtDonGia.Location = new System.Drawing.Point(490, 62); this.txtDonGia.Name = "txtDonGia"; this.txtDonGia.Size = new System.Drawing.Size(200, 24); this.txtDonGia.TabIndex = 3;

            this.label5.AutoSize = true; this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label5.Location = new System.Drawing.Point(30, 105); this.label5.Name = "label5"; this.label5.Size = new System.Drawing.Size(105, 20); this.label5.TabIndex = 8; this.label5.Text = "Nhà SX:";
            this.cbNhaSX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbNhaSX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbNhaSX.Location = new System.Drawing.Point(140, 102); this.cbNhaSX.Name = "cbNhaSX"; this.cbNhaSX.Size = new System.Drawing.Size(200, 26); this.cbNhaSX.TabIndex = 4;

            this.label6.AutoSize = true; this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label6.Location = new System.Drawing.Point(380, 105); this.label6.Name = "label6"; this.label6.Size = new System.Drawing.Size(90, 20); this.label6.TabIndex = 10; this.label6.Text = "Mô Tả:";
            this.txtMoTa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtMoTa.Location = new System.Drawing.Point(490, 102); this.txtMoTa.Name = "txtMoTa"; this.txtMoTa.Multiline = true; this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical; this.txtMoTa.Size = new System.Drawing.Size(675, 72); this.txtMoTa.TabIndex = 5;

            this.label7.AutoSize = true; this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label7.Location = new System.Drawing.Point(750, 25); this.label7.Name = "label7"; this.label7.Size = new System.Drawing.Size(80, 20); this.label7.TabIndex = 12; this.label7.Text = "SL Còn:";
            this.txtSLCon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtSLCon.Location = new System.Drawing.Point(850, 22); this.txtSLCon.Name = "txtSLCon"; this.txtSLCon.Size = new System.Drawing.Size(200, 24); this.txtSLCon.TabIndex = 6;

            this.label8.AutoSize = true; this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label8.Location = new System.Drawing.Point(750, 65); this.label8.Name = "label8"; this.label8.Size = new System.Drawing.Size(95, 20); this.label8.TabIndex = 14; this.label8.Text = "Hình Ảnh:";
            this.txtHinhAnh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtHinhAnh.Location = new System.Drawing.Point(850, 62); this.txtHinhAnh.Name = "txtHinhAnh"; this.txtHinhAnh.Size = new System.Drawing.Size(150, 24); this.txtHinhAnh.TabIndex = 7;

            this.btnChonAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.btnChonAnh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChonAnh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(255)))), ((int)(((byte)(200)))));
            this.btnChonAnh.FlatAppearance.BorderSize = 1;
            this.btnChonAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChonAnh.ForeColor = System.Drawing.Color.White;
            this.btnChonAnh.Location = new System.Drawing.Point(1008, 60);
            this.btnChonAnh.Margin = new System.Windows.Forms.Padding(0);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnChonAnh.Size = new System.Drawing.Size(102, 30);
            this.btnChonAnh.TabIndex = 15;
            this.btnChonAnh.Text = "Chọn ảnh...";
            this.btnChonAnh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnChonAnh.UseVisualStyleBackColor = false;
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);

            this.btnXoaAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnXoaAnh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaAnh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnXoaAnh.FlatAppearance.BorderSize = 1;
            this.btnXoaAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaAnh.ForeColor = System.Drawing.Color.White;
            this.btnXoaAnh.Location = new System.Drawing.Point(1115, 60);
            this.btnXoaAnh.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoaAnh.Name = "btnXoaAnh";
            this.btnXoaAnh.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnXoaAnh.Size = new System.Drawing.Size(88, 30);
            this.btnXoaAnh.TabIndex = 16;
            this.btnXoaAnh.Text = "Xóa ảnh";
            this.btnXoaAnh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnXoaAnh.UseVisualStyleBackColor = false;
            this.btnXoaAnh.Click += new System.EventHandler(this.btnXoaAnh_Click);

            this.picHinhAnh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.picHinhAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHinhAnh.Location = new System.Drawing.Point(1215, 8);
            this.picHinhAnh.Name = "picHinhAnh";
            this.picHinhAnh.Size = new System.Drawing.Size(225, 144);
            this.picHinhAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHinhAnh.TabIndex = 17;
            this.picHinhAnh.TabStop = false;

            this.panel2.Controls.Add(this.btnXoa); this.panel2.Controls.Add(this.btnSua); this.panel2.Controls.Add(this.btnLuu); this.panel2.Controls.Add(this.btnThem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top; this.panel2.Location = new System.Drawing.Point(0, 230); this.panel2.Name = "panel2"; this.panel2.Size = new System.Drawing.Size(1450, 65); this.panel2.TabIndex = 1;

            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnThem.Location = new System.Drawing.Point(25, 15); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(120, 38); this.btnThem.TabIndex = 0; this.btnThem.Text = "Thêm Mới"; this.btnThem.UseVisualStyleBackColor = true; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnLuu.Location = new System.Drawing.Point(160, 15); this.btnLuu.Name = "btnLuu"; this.btnLuu.Size = new System.Drawing.Size(120, 38); this.btnLuu.TabIndex = 1; this.btnLuu.Text = "Lưu"; this.btnLuu.UseVisualStyleBackColor = true; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnSua.Location = new System.Drawing.Point(295, 15); this.btnSua.Name = "btnSua"; this.btnSua.Size = new System.Drawing.Size(120, 38); this.btnSua.TabIndex = 2; this.btnSua.UseVisualStyleBackColor = true; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnXoa.Location = new System.Drawing.Point(430, 15); this.btnXoa.Name = "btnXoa"; this.btnXoa.Size = new System.Drawing.Size(120, 38); this.btnXoa.TabIndex = 3; this.btnXoa.UseVisualStyleBackColor = true; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.msds.AllowUserToAddRows = false; this.msds.AllowUserToDeleteRows = false; this.msds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.msds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.msds.Dock = System.Windows.Forms.DockStyle.Fill; this.msds.Location = new System.Drawing.Point(0, 295); this.msds.Name = "msds"; this.msds.ReadOnly = true;
            this.msds.RowHeadersVisible = false; this.msds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.msds.Size = new System.Drawing.Size(1450, 425); this.msds.TabIndex = 2;
            this.msds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.msds_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1450, 720); this.Controls.Add(this.msds); this.Controls.Add(this.panel2); this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox = false; this.Name = "frmHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "[BUILD MOI] === QUAN LY HANG HOA ===";
            this.Load += new System.EventHandler(this.frmHang_Load);
            this.panel1.ResumeLayout(false); this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHinhAnh)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.msds)).EndInit(); this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView msds;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbDVT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbNhaSX;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSLCon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtHinhAnh;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Button btnXoaAnh;
        private System.Windows.Forms.PictureBox picHinhAnh;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
