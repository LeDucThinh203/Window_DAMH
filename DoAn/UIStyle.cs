using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAn
{
    internal static class UIStyle
    {
        // === Màu chủ đạo (Deep Blue Enterprise) ===
        public static Color ColorPrimary = Color.FromArgb(28, 88, 128);        // Deep Blue (đậm hơn cũ)
        public static Color ColorPrimaryDark = Color.FromArgb(21, 67, 96);      // Dark hơn 1 tông cho Header

        // === 4 Nút CRUD chuẩn Bootstrap (đậm, tương phản cao) ===
        public static Color ColorInfo = Color.FromArgb(36, 113, 163);           // THÊM MỚI - Xanh dương
        public static Color ColorInfoHover = Color.FromArgb(46, 134, 193);
        public static Color ColorSuccess = Color.FromArgb(34, 153, 84);         // LƯU - Xanh lá đậm
        public static Color ColorSuccessHover = Color.FromArgb(40, 180, 99);
        public static Color ColorWarning = Color.FromArgb(211, 84, 0);          // SỬA - Cam đậm (không bị vàng nhạt)
        public static Color ColorWarningHover = Color.FromArgb(230, 126, 34);
        public static Color ColorDanger = Color.FromArgb(192, 57, 43);          // XÓA - Đỏ đậm
        public static Color ColorDangerHover = Color.FromArgb(231, 76, 60);

        // === Màu nền (tương phản cao) ===
        public static Color ColorBg = Color.FromArgb(218, 227, 233);            // Nền form xám xanh (không quá sáng không bị chói)
        public static Color ColorCard = Color.White;                            // Panel control / GroupBox nền trắng
        public static Color ColorRowAlt = Color.FromArgb(242, 244, 246);        // Row xen kẽ xám sáng rõ

        // === Màu chữ (tương phản cao, không bị nhạt) ===
        public static Color ColorText = Color.FromArgb(27, 38, 49);             // Chữ thường - Đen đậm (không phải xám nhạt)
        public static Color ColorMuted = Color.FromArgb(93, 109, 126);          // Chữ phụ - Xám đậm (từ 127→93 tối hơn)

        // === Màu state ENABLED vs DISABLED (KHÁC BIỆT RÕ RÀNG TỪ XA) ===
        public static Color DisabledButtonBack = Color.FromArgb(171, 183, 193); // Nút TẮT: nền XÁM ĐẬM (rõ nhất)
        public static Color DisabledButtonFore = Color.FromArgb(52, 73, 94);    // Nút TẮT: chữ XANH ĐEN BOLD (không bị mờ)
        public static Color EnabledTextBoxBack = Color.White;                   // Ô BÌNH THƯỜNG: nền TRẮNG (rõ nhất)
        public static Color DisabledTextBoxBack = Color.FromArgb(214, 219, 223); // Ô TẮT / READONLY: nền XÁM SÁNG (khác trắng rất rõ)
        public static Color ReadOnlyTextBoxBack = Color.FromArgb(232, 246, 243); // Ô READONLY (Thành Tiền): nền XANH LÁ SÁNG (dễ phân biệt)
        public static Color ReadOnlyTextBoxFore = Color.FromArgb(11, 83, 69);   // Ô READONLY: chữ XANH LÁ ĐẬM BOLD

        public static Font FontSegoe(float size, FontStyle style) { return new Font("Segoe UI", size, style); }
        public static Font FontSegoe(float size) { return new Font("Segoe UI", size); }

        public static void StyleButton(Button b, Color back, Color fore)
        {
            if (b == null) return;
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;                                 // Thêm viền 1px để nút không bị nhạt
            b.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 255, 80);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 255, 50);
            b.Cursor = Cursors.Hand;
            b.Font = FontSegoe(10.5F, FontStyle.Bold);                      // Tăng 10→10.5 Bold chữ lớn hơn
            try { b.Padding = new Padding(12, 6, 12, 6); } catch { }
            try
            {
                // === LƯU LUÔN MÀU NORMAL VÀO HASHTABLE (fix bug hashtable trống khi nút Enabled từ đầu) ===
                if (!_btnBackNormal.ContainsKey(b)) _btnBackNormal[b] = back;
                else _btnBackNormal[b] = back;
                if (!_btnForeNormal.ContainsKey(b)) _btnForeNormal[b] = fore;
                else _btnForeNormal[b] = fore;

                // === BẮT EVENT THAY ĐỔI ENABLED = ĐỔI MÀU NGAY LẬP TỨC (TĂNG TƯƠNG PHẢN RÕ) ===
                b.EnabledChanged -= new EventHandler(OnButtonEnabledChanged);
                b.EnabledChanged += new EventHandler(OnButtonEnabledChanged);
                // === BẮT EVENT MOUSE HOVER = ĐỔI MÀU NHẸ (feedback click được) ===
                b.MouseEnter -= new EventHandler(OnButtonMouseEnter);
                b.MouseEnter += new EventHandler(OnButtonMouseEnter);
                b.MouseLeave -= new EventHandler(OnButtonMouseLeave);
                b.MouseLeave += new EventHandler(OnButtonMouseLeave);
                // Set màu ban đầu theo state Enabled
                OnButtonEnabledChanged(b, EventArgs.Empty);
                // === BẢO MẬT CUỐI CÙNG: nếu Enabled thì GÁN LẠI MÀU (đảm bảo không bị state cũ ghi đè mất chữ) ===
                if (b.Enabled)
                {
                    b.BackColor = back;
                    b.ForeColor = fore;
                }
            }
            catch { }
        }

        // === STORAGE: Lưu màu NORMAL của button (trước khi đổi sang Disabled / Hover) để restore ===
        static readonly System.Collections.Hashtable _btnBackNormal = new System.Collections.Hashtable();
        static readonly System.Collections.Hashtable _btnForeNormal = new System.Collections.Hashtable();
        static readonly System.Collections.Hashtable _btnKey = new System.Collections.Hashtable();

        static Color HoverOf(Color back)
        {
            if (back == ColorInfo) return ColorInfoHover;
            if (back == ColorSuccess) return ColorSuccessHover;
            if (back == ColorWarning) return ColorWarningHover;
            if (back == ColorDanger) return ColorDangerHover;
            try { return ControlPaint.Light(back, 0.15F); } catch { return back; }
        }

        static void OnButtonEnabledChanged(object sender, EventArgs e)
        {
            try
            {
                Button b = (Button)sender;
                if (b.Enabled)
                {
                    // === NÚT SÁNG (CLICK ĐƯỢC): màu theo Info/Success/Warning/Danger ===
                    if (_btnBackNormal.ContainsKey(b)) b.BackColor = (Color)_btnBackNormal[b];
                    if (_btnForeNormal.ContainsKey(b)) b.ForeColor = (Color)_btnForeNormal[b];
                    try { b.FlatAppearance.BorderSize = 1; } catch { }
                    try { if (b.Font != null && !b.Font.Bold) b.Font = FontSegoe(b.Font.SizeInPoints, FontStyle.Bold); } catch { }
                }
                else
                {
                    // === NÚT TẮT (KHÔNG CLICK ĐƯỢC): NỀN XÁM ĐẬM, CHỮ ĐEN BOLD - KHÁC BIỆT RÕ ===
                    if (!_btnBackNormal.ContainsKey(b)) _btnBackNormal[b] = b.BackColor;
                    if (!_btnForeNormal.ContainsKey(b)) _btnForeNormal[b] = b.ForeColor;
                    b.BackColor = DisabledButtonBack;
                    b.ForeColor = DisabledButtonFore;
                    try { b.FlatAppearance.BorderSize = 0; } catch { }
                    try { if (b.Font != null) b.Font = FontSegoe(10F, FontStyle.Bold); } catch { }
                }
            }
            catch { }
        }

        static void OnButtonMouseEnter(object sender, EventArgs e)
        {
            try
            {
                Button b = (Button)sender;
                if (!b.Enabled) return;
                Color norm = (Color)_btnBackNormal[b];
                b.BackColor = HoverOf(norm);
            }
            catch { }
        }

        static void OnButtonMouseLeave(object sender, EventArgs e)
        {
            try
            {
                Button b = (Button)sender;
                if (!b.Enabled) return;
                if (_btnBackNormal.ContainsKey(b)) b.BackColor = (Color)_btnBackNormal[b];
            }
            catch { }
        }

        public static void StyleTextBox(Control c)
        {
            if (c is TextBox)
            {
                TextBox t = (TextBox)c;
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = FontSegoe(10F);
                t.ForeColor = ColorText;
                // === Ô THƯỜNG (Enabled) nền TRẮNG, Ô DISABLED/READONLY nền XÁM/XANH rõ ===
                ApplyTextBoxBackColorByState(t);
                try
                {
                    t.EnabledChanged -= new EventHandler(OnTextBoxStateChanged);
                    t.EnabledChanged += new EventHandler(OnTextBoxStateChanged);
                    t.ReadOnlyChanged -= new EventHandler(OnTextBoxStateChanged);
                    t.ReadOnlyChanged += new EventHandler(OnTextBoxStateChanged);
                }
                catch { }
            }
            else if (c is ComboBox)
            {
                ComboBox cb = (ComboBox)c;
                cb.FlatStyle = FlatStyle.Flat;
                cb.Font = FontSegoe(10F);
                cb.ForeColor = ColorText;
                cb.BackColor = ColorCard;
            }
            else if (c is MaskedTextBox)
            {
                MaskedTextBox m = (MaskedTextBox)c;
                m.BorderStyle = BorderStyle.FixedSingle;
                m.Font = FontSegoe(10F);
            }
        }

        static void ApplyTextBoxBackColorByState(TextBox t)
        {
            try
            {
                if (t.ReadOnly)
                {
                    // ✅ Ô TỰ ĐỘNG TÍNH (như Thành Tiền): nền XANH LÁ SÁNG → nhìn thấy RỒNG RÀI "đây là ô không gõ được"
                    t.BackColor = ReadOnlyTextBoxBack;
                    t.ForeColor = ReadOnlyTextBoxFore;
                    if (t.Font != null && !t.Font.Bold) t.Font = FontSegoe(t.Font.SizeInPoints, FontStyle.Bold);
                }
                else if (!t.Enabled)
                {
                    // ❌ Ô BỊ KHÓA (KhoaDieuKhien): nền XÁM SÁNG (khác trắng rất rõ)
                    t.BackColor = DisabledTextBoxBack;
                    t.ForeColor = ColorText;
                    if (t.Font != null && t.Font.Bold) t.Font = FontSegoe(t.Font.SizeInPoints);
                }
                else
                {
                    // ✔️ Ô CHO GÕ: nền TRẮNG PHÈN (rõ nhất)
                    t.BackColor = EnabledTextBoxBack;
                    t.ForeColor = ColorText;
                    if (t.Font != null && t.Font.Bold && t.Name != "txtThanhTien") t.Font = FontSegoe(t.Font.SizeInPoints);
                }
            }
            catch { }
        }

        static void OnTextBoxStateChanged(object sender, EventArgs e)
        {
            try { ApplyTextBoxBackColorByState((TextBox)sender); } catch { }
        }

        public static void StyleGrid(DataGridView g)
        {
            if (g == null) return;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.BackgroundColor = ColorCard;
            g.GridColor = Color.FromArgb(200, 207, 214);                                   // Lưới đậm hơn cũ (không mờ)
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimaryDark;                    // Header xanh ĐẬM (không nhạt)
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = FontSegoe(10F, FontStyle.Bold);            // Font header 9.5→10 BOLD lớn hơn
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            g.ColumnHeadersHeight = 36;                                                        // Header cao hơn (32→36)
            g.RowHeadersWidth = 30;
            g.RowHeadersDefaultCellStyle.BackColor = ColorPrimaryDark;
            g.RowHeadersDefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.Font = FontSegoe(10F);                                          // Content lớn hơn (9.5→10)
            g.DefaultCellStyle.BackColor = ColorCard;
            g.DefaultCellStyle.ForeColor = ColorText;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 160, 133);              // Row được chọn: XANH NGỌC ĐẬM (không bị chìm như Xanh dương cũ)
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = ColorRowAlt;
            g.AlternatingRowsDefaultCellStyle.ForeColor = ColorText;
            g.RowTemplate.Height = 32;                                                         // Row cao hơn thoáng (30→32)
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Thêm viền trái + phải header để không bị dính vào panel trắng
            try { g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; } catch { }
        }

        public static void StyleLabel(Control c)
        {
            if (c is Label)
            {
                Label l = (Label)c;
                l.ForeColor = ColorText;
                if (!string.IsNullOrEmpty(l.Text) && (l.Text.Trim().EndsWith(":") || l.Text.Trim().EndsWith(": ") || l.Text.Trim().EndsWith(" :")))
                {
                    l.Font = FontSegoe(10F, FontStyle.Bold);
                }
                else if (!(l.Font.Size >= 14F || l.Font.Bold) && l.Name.StartsWith("lbl") && (l.Name.Contains("Title") || l.Name.Contains("Header") || l.Name.Contains("Logo")))
                {
                    // leave big labels alone
                }
                else
                {
                    if (!l.Font.Bold && l.Font.SizeInPoints < 10F)
                        l.Font = FontSegoe(9.5F);
                }
            }
        }

        public static void WalkControls(Control root, Action<Control> act)
        {
            if (root == null) return;
            try
            {
                foreach (Control c in root.Controls)
                {
                    try { act(c); } catch { }
                    WalkControls(c, act);
                }
            }
            catch { }
        }

        public static void CenterForm(Form f)
        {
            try
            {
                if (f == null) return;
                Screen s = Screen.FromControl(f);
                if (s == null) s = Screen.PrimaryScreen;
                Rectangle wa = s.WorkingArea;
                int x = wa.Left + Math.Max(0, (wa.Width - f.Width) / 2);
                int y = wa.Top + Math.Max(0, (wa.Height - f.Height) / 2);
                f.Location = new Point(x, y);
            }
            catch { }
        }

        public static void ApplyCrudForm(Form f, string title, Button btnThem, Button btnLuu, Button btnSua, Button btnXoa, DataGridView grid)
        {
            try
            {
                // 1. Form
                f.Text = title + " - Hệ thống Quản lý Bán Hàng";
                f.BackColor = ColorBg;
                f.ForeColor = ColorText;
                f.Font = FontSegoe(9F);
                f.StartPosition = FormStartPosition.CenterScreen;
                f.MinimumSize = new Size(1280, 750);
                f.MaximizeBox = true;
                f.MinimizeBox = true;
                CenterForm(f);

                // 2. Buttons CRUD - HARDCODE TEXT luôn (không chỉ Replace) để đảm bảo chữ luôn hiện
                StyleButton(btnThem, ColorInfo, Color.White);
                if (btnThem != null) btnThem.Text = "THÊM";
                StyleButton(btnLuu, ColorSuccess, Color.White);
                if (btnLuu != null) btnLuu.Text = "LƯU";
                StyleButton(btnSua, ColorWarning, Color.White);
                if (btnSua != null) btnSua.Text = "SỬA";
                StyleButton(btnXoa, ColorDanger, Color.White);
                if (btnXoa != null) btnXoa.Text = "XÓA";

                // 3. Grid
                StyleGrid(grid);

                // 4. Walk controls: TextBox / ComboBox / Label
                WalkControls(f, (Control c) =>
                {
                    try
                    {
                        if (c is TextBox || c is ComboBox || c is MaskedTextBox) StyleTextBox(c);
                        else if (c is Label) StyleLabel(c);
                        else if (c is CheckBox) { ((CheckBox)c).Font = FontSegoe(9.5F); ((CheckBox)c).ForeColor = ColorText; }
                        else if (c is RadioButton) { ((RadioButton)c).Font = FontSegoe(9.5F); ((RadioButton)c).ForeColor = ColorText; }
                        else if (c is GroupBox) { GroupBox g = (GroupBox)c; g.Font = FontSegoe(10.5F, FontStyle.Bold); g.ForeColor = ColorPrimaryDark; g.BackColor = ColorCard; }
                        else if (c is Panel)
                        {
                            Panel p = (Panel)c;
                            if (p.Name == "pnlHeader" || p.Dock == DockStyle.Top) { p.BackColor = ColorPrimaryDark; }
                            else if (!(p.Parent is Panel && ((Panel)p.Parent).Dock == DockStyle.Left) && !(p.Parent is Form) && p.Name != "msds" && p.Controls.Count > 5)
                            {
                                try { if (p.BackColor == SystemColors.Control) p.BackColor = ColorCard; } catch { }
                            }
                        }
                        else if (c is Button)
                        {
                            // Nếu có nút nào bên trong panel (như nút chức năng Dashboard) style chung light
                            try
                            {
                                Button bb = (Button)c;
                                if (bb != btnThem && bb != btnLuu && bb != btnSua && bb != btnXoa &&
                                    !(bb.Name == "btnThem" || bb.Name == "btnLuu" || bb.Name == "btnSua" || bb.Name == "btnXoa") &&
                                    !(bb.Name == "btnChonAnh" || bb.Name == "btnXoaAnh"))
                                {
                                    StyleButton(bb, ColorPrimary, Color.White);
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                });

                // 5. FINAL PASS: QUÉT LẠI TOÀN BỘ CONTROLS = REFRESH MÀU STATE (Enabled/Disabled/ReadOnly) LẦN CUỐI
                //    Phòng trường hợp KhoaDieuKhien chạy trước ApplyCrudForm (enabled changed event không kịp fire)
                try
                {
                    WalkControls(f, (Control cc) =>
                    {
                        try
                        {
                            if (cc is TextBox) ApplyTextBoxBackColorByState((TextBox)cc);
                            else if (cc is Button) OnButtonEnabledChanged(cc, EventArgs.Empty);
                        }
                        catch { }
                    });
                    f.BeginInvoke(new MethodInvoker(delegate
                    {
                        try
                        {
                            WalkControls(f, (Control cc) =>
                            {
                                try
                                {
                                    if (cc is TextBox) ApplyTextBoxBackColorByState((TextBox)cc);
                                    else if (cc is Button) OnButtonEnabledChanged(cc, EventArgs.Empty);
                                }
                                catch { }
                            });
                        }
                        catch { }
                    }));
                }
                catch { }

                // 6. Final Center safety (after UI rendered)
                try { f.BeginInvoke(new MethodInvoker(delegate { CenterForm(f); })); } catch { }

                // 7. BẢO MẬT CUỐI CÙNG - Re-apply StyleButton + Text 4 nút CRUD sau khi mọi thứ render xong
                //    Fix lỗi chữ SỬA / XÓA bị ẩn do state event race-condition
                try
                {
                    f.BeginInvoke(new MethodInvoker(delegate
                    {
                        try
                        {
                            if (btnThem != null) { StyleButton(btnThem, ColorInfo, Color.White); btnThem.Text = "THÊM"; if (btnThem.Enabled) { btnThem.BackColor = ColorInfo; btnThem.ForeColor = Color.White; } }
                            if (btnLuu != null) { StyleButton(btnLuu, ColorSuccess, Color.White); btnLuu.Text = "LƯU"; if (btnLuu.Enabled) { btnLuu.BackColor = ColorSuccess; btnLuu.ForeColor = Color.White; } }
                            if (btnSua != null) { StyleButton(btnSua, ColorWarning, Color.White); btnSua.Text = "SỬA"; if (btnSua.Enabled) { btnSua.BackColor = ColorWarning; btnSua.ForeColor = Color.White; } }
                            if (btnXoa != null) { StyleButton(btnXoa, ColorDanger, Color.White); btnXoa.Text = "XÓA"; if (btnXoa.Enabled) { btnXoa.BackColor = ColorDanger; btnXoa.ForeColor = Color.White; } }
                        }
                        catch { }
                    }));
                }
                catch { }
            }
            catch { }
        }
    }
}
