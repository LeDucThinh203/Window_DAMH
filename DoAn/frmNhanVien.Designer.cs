namespace DoAn
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbTinhTrang = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMK = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTenDN = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDC = new System.Windows.Forms.TextBox();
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
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.msds)).BeginInit();
            this.SuspendLayout();

            this.panel1.Controls.Add(this.cbTinhTrang); this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtMK); this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtTenDN); this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtDt); this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtDC); this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtTen); this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtMa); this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top; this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1"; this.panel1.Size = new System.Drawing.Size(1100, 145); this.panel1.TabIndex = 0;

            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label1.Location = new System.Drawing.Point(30, 25); this.label1.Name = "label1"; this.label1.Size = new System.Drawing.Size(90, 20); this.label1.TabIndex = 0; this.label1.Text = "Mã NV:";
            this.txtMa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtMa.Location = new System.Drawing.Point(140, 22); this.txtMa.Name = "txtMa"; this.txtMa.Size = new System.Drawing.Size(200, 24); this.txtMa.TabIndex = 0;

            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label2.Location = new System.Drawing.Point(380, 25); this.label2.Name = "label2"; this.label2.Size = new System.Drawing.Size(90, 20); this.label2.TabIndex = 2; this.label2.Text = "Tên NV:";
            this.txtTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtTen.Location = new System.Drawing.Point(490, 22); this.txtTen.Name = "txtTen"; this.txtTen.Size = new System.Drawing.Size(200, 24); this.txtTen.TabIndex = 1;

            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label3.Location = new System.Drawing.Point(30, 65); this.label3.Name = "label3"; this.label3.Size = new System.Drawing.Size(90, 20); this.label3.TabIndex = 4; this.label3.Text = "Địa Chỉ:";
            this.txtDC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtDC.Location = new System.Drawing.Point(140, 62); this.txtDC.Name = "txtDC"; this.txtDC.Size = new System.Drawing.Size(200, 24); this.txtDC.TabIndex = 2;

            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label4.Location = new System.Drawing.Point(380, 65); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(105, 20); this.label4.TabIndex = 6; this.label4.Text = "Điện Thoại:";
            this.txtDt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtDt.Location = new System.Drawing.Point(490, 62); this.txtDt.Name = "txtDt"; this.txtDt.Size = new System.Drawing.Size(200, 24); this.txtDt.TabIndex = 3;

            this.label5.AutoSize = true; this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label5.Location = new System.Drawing.Point(30, 105); this.label5.Name = "label5"; this.label5.Size = new System.Drawing.Size(100, 20); this.label5.TabIndex = 8; this.label5.Text = "Tên DN:";
            this.txtTenDN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtTenDN.Location = new System.Drawing.Point(140, 102); this.txtTenDN.Name = "txtTenDN"; this.txtTenDN.Size = new System.Drawing.Size(200, 24); this.txtTenDN.TabIndex = 4;

            this.label6.AutoSize = true; this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label6.Location = new System.Drawing.Point(380, 105); this.label6.Name = "label6"; this.label6.Size = new System.Drawing.Size(100, 20); this.label6.TabIndex = 10; this.label6.Text = "Mật Khẩu:";
            this.txtMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtMK.Location = new System.Drawing.Point(490, 102); this.txtMK.Name = "txtMK"; this.txtMK.Size = new System.Drawing.Size(200, 24); this.txtMK.TabIndex = 5;

            this.label7.AutoSize = true; this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label7.Location = new System.Drawing.Point(750, 25); this.label7.Name = "label7"; this.label7.Size = new System.Drawing.Size(100, 20); this.label7.TabIndex = 12; this.label7.Text = "Tình Trạng:";
            this.cbTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbTinhTrang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbTinhTrang.FormattingEnabled = true; this.cbTinhTrang.Items.AddRange(new object[] { "Hoạt động", "Ngưng hoạt động" });
            this.cbTinhTrang.Location = new System.Drawing.Point(850, 22); this.cbTinhTrang.Name = "cbTinhTrang"; this.cbTinhTrang.Size = new System.Drawing.Size(200, 26); this.cbTinhTrang.TabIndex = 6;

            this.panel2.Controls.Add(this.btnXoa); this.panel2.Controls.Add(this.btnSua); this.panel2.Controls.Add(this.btnLuu); this.panel2.Controls.Add(this.btnThem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top; this.panel2.Location = new System.Drawing.Point(0, 145); this.panel2.Name = "panel2"; this.panel2.Size = new System.Drawing.Size(1100, 65); this.panel2.TabIndex = 1;

            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnThem.Location = new System.Drawing.Point(25, 15); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(120, 38); this.btnThem.TabIndex = 0; this.btnThem.Text = "Thêm Mới"; this.btnThem.UseVisualStyleBackColor = true; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnLuu.Location = new System.Drawing.Point(160, 15); this.btnLuu.Name = "btnLuu"; this.btnLuu.Size = new System.Drawing.Size(120, 38); this.btnLuu.TabIndex = 1; this.btnLuu.Text = "Lưu"; this.btnLuu.UseVisualStyleBackColor = true; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnSua.Location = new System.Drawing.Point(295, 15); this.btnSua.Name = "btnSua"; this.btnSua.Size = new System.Drawing.Size(120, 38); this.btnSua.TabIndex = 2; this.btnSua.Text = "Sửa"; this.btnSua.UseVisualStyleBackColor = true; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnXoa.Location = new System.Drawing.Point(430, 15); this.btnXoa.Name = "btnXoa"; this.btnXoa.Size = new System.Drawing.Size(120, 38); this.btnXoa.TabIndex = 3; this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.msds.AllowUserToAddRows = false; this.msds.AllowUserToDeleteRows = false; this.msds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.msds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.msds.Dock = System.Windows.Forms.DockStyle.Fill; this.msds.Location = new System.Drawing.Point(0, 210); this.msds.Name = "msds"; this.msds.ReadOnly = true;
            this.msds.RowHeadersVisible = false; this.msds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.msds.Size = new System.Drawing.Size(1100, 440); this.msds.TabIndex = 2;
            this.msds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.msds_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650); this.Controls.Add(this.msds); this.Controls.Add(this.panel2); this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox = false; this.Name = "frmNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "[BUILD MOI] === QUAN LY NHAN VIEN ===";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);
            this.panel1.ResumeLayout(false); this.panel1.PerformLayout(); this.panel2.ResumeLayout(false);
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
        private System.Windows.Forms.TextBox txtDC;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTenDN;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbTinhTrang;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
