namespace DoAn
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbMaNV = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbMaKH = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNgayLap = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaHD = new System.Windows.Forms.TextBox();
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

            this.panel1.Controls.Add(this.cbMaNV); this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cbMaKH); this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtNgayLap); this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtMaHD); this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top; this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1"; this.panel1.Size = new System.Drawing.Size(1050, 120); this.panel1.TabIndex = 0;

            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label1.Location = new System.Drawing.Point(30, 30); this.label1.Name = "label1"; this.label1.Size = new System.Drawing.Size(100, 20); this.label1.TabIndex = 0; this.label1.Text = "Mã HĐ:";
            this.txtMaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtMaHD.Location = new System.Drawing.Point(150, 27); this.txtMaHD.Name = "txtMaHD"; this.txtMaHD.Size = new System.Drawing.Size(220, 24); this.txtMaHD.TabIndex = 0;

            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label2.Location = new System.Drawing.Point(420, 30); this.label2.Name = "label2"; this.label2.Size = new System.Drawing.Size(100, 20); this.label2.TabIndex = 2; this.label2.Text = "Ngày Lập:";
            this.txtNgayLap.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.txtNgayLap.Location = new System.Drawing.Point(540, 27); this.txtNgayLap.Name = "txtNgayLap"; this.txtNgayLap.Size = new System.Drawing.Size(220, 24); this.txtNgayLap.TabIndex = 1;

            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label3.Location = new System.Drawing.Point(30, 75); this.label3.Name = "label3"; this.label3.Size = new System.Drawing.Size(100, 20); this.label3.TabIndex = 4; this.label3.Text = "Mã KH:";
            this.cbMaKH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbMaKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbMaKH.Location = new System.Drawing.Point(150, 72); this.cbMaKH.Name = "cbMaKH"; this.cbMaKH.Size = new System.Drawing.Size(340, 26); this.cbMaKH.TabIndex = 2;

            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold); this.label4.Location = new System.Drawing.Point(520, 75); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(100, 20); this.label4.TabIndex = 6; this.label4.Text = "Mã NV:";
            this.cbMaNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbMaNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F); this.cbMaNV.Location = new System.Drawing.Point(620, 72); this.cbMaNV.Name = "cbMaNV"; this.cbMaNV.Size = new System.Drawing.Size(340, 26); this.cbMaNV.TabIndex = 3;

            this.panel2.Controls.Add(this.btnXoa); this.panel2.Controls.Add(this.btnSua); this.panel2.Controls.Add(this.btnLuu); this.panel2.Controls.Add(this.btnThem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top; this.panel2.Location = new System.Drawing.Point(0, 120); this.panel2.Name = "panel2"; this.panel2.Size = new System.Drawing.Size(1050, 65); this.panel2.TabIndex = 1;

            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnThem.Location = new System.Drawing.Point(25, 15); this.btnThem.Name = "btnThem"; this.btnThem.Size = new System.Drawing.Size(120, 38); this.btnThem.TabIndex = 0; this.btnThem.Text = "Thêm Mới"; this.btnThem.UseVisualStyleBackColor = true; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnLuu.Location = new System.Drawing.Point(160, 15); this.btnLuu.Name = "btnLuu"; this.btnLuu.Size = new System.Drawing.Size(120, 38); this.btnLuu.TabIndex = 1; this.btnLuu.Text = "Lưu"; this.btnLuu.UseVisualStyleBackColor = true; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnSua.Location = new System.Drawing.Point(295, 15); this.btnSua.Name = "btnSua"; this.btnSua.Size = new System.Drawing.Size(120, 38); this.btnSua.TabIndex = 2; this.btnSua.Text = "Sửa"; this.btnSua.UseVisualStyleBackColor = true; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold); this.btnXoa.Location = new System.Drawing.Point(430, 15); this.btnXoa.Name = "btnXoa"; this.btnXoa.Size = new System.Drawing.Size(120, 38); this.btnXoa.TabIndex = 3; this.btnXoa.Text = "Xóa"; this.btnXoa.UseVisualStyleBackColor = true; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.msds.AllowUserToAddRows = false; this.msds.AllowUserToDeleteRows = false; this.msds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.msds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.msds.Dock = System.Windows.Forms.DockStyle.Fill; this.msds.Location = new System.Drawing.Point(0, 185); this.msds.Name = "msds"; this.msds.ReadOnly = true;
            this.msds.RowHeadersVisible = false; this.msds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.msds.Size = new System.Drawing.Size(1050, 465); this.msds.TabIndex = 2;
            this.msds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.msds_CellClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F); this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 650); this.Controls.Add(this.msds); this.Controls.Add(this.panel2); this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox = false; this.Name = "frmHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "[BUILD MOI] === QUAN LY HOA DON ===";
            this.Load += new System.EventHandler(this.frmHoaDon_Load);
            this.panel1.ResumeLayout(false); this.panel1.PerformLayout(); this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.msds)).EndInit(); this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView msds;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNgayLap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbMaKH;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbMaNV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
