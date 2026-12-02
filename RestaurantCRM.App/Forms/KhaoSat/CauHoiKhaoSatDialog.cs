using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Models.KhaoSat;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.KhaoSat
{
    /// <summary>
    /// Thêm / sửa câu hỏi khảo sát và các tùy chọn trả lời của nó.
    ///  - Trắc nghiệm: cần ≥ 2 tùy chọn, không trùng nhau; thêm / sửa / xóa nhiều tùy chọn ngay trong hộp thoại.
    ///  - Tự luận: không cần tùy chọn.
    ///  - Chế độ thêm có nút "Lưu & thêm câu khác" để nhập liên tiếp nhiều câu hỏi.
    ///  - Khi sửa: tùy chọn đổi chữ được cập nhật giữ nguyên mã (không mất lượt chọn cũ); câu đã có người trả lời không đổi loại được.
    ///  - "Cho chọn nhiều đáp án" (chonNhieu) cho câu trắc nghiệm.
    ///  - Hồ sơ sở thích: câu "Món yêu thích" có đáp án là món ăn (chọn từ danh sách món, tối thiểu 1 món).
    /// </summary>
    public class CauHoiKhaoSatDialog : CrmDialog
    {
        private const int DlgWidth = 640;

        private class OptItem
        {
            public string Ma;      // null = tùy chọn mới chưa lưu
            public string Text;
            public string Goc;     // nội dung lúc tải (để biết có đổi chữ không)
            public string MaMon;   // đáp án gắn món (câu "Món yêu thích")
            public bool NgungBan;
            public override string ToString() { return Text; }
        }

        private class MonItem
        {
            public string Ma;
            public string Ten;
            public override string ToString() { return Ten + "  (" + Ma + ")"; }
        }

        private readonly KhaoSatService _service = new KhaoSatService();
        private readonly string _maKhaoSat;
        private readonly CauHoiDto _edit;
        private readonly bool _laSoThich;

        private readonly CheckBox _chkChonNhieu = new CheckBox { Text = "Cho chọn nhiều đáp án", AutoSize = true };
        private readonly CheckBox _chkMonYeuThich = new CheckBox { Text = "Câu \"Món yêu thích\" (đáp án là món ăn)", AutoSize = true };
        private readonly ComboBox _cboMon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
        private bool _daTaiMon;
        private List<MonItem> _tatCaMon;   // mọi món đang bán (null = chưa tải xong)
        private readonly Button _btnThemTatCa;
        // Khung viền mảnh bo góc của danh sách (UiStyler đổi Panel FixedSingle thành viền mảnh)
        private readonly Panel _lstFrame = new Panel { BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White, Padding = new Padding(2) };
        private bool _dangXepCot;

        private readonly TextBox _txtNoiDung = new TextBox { Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.None };
        private readonly ComboBox _cboLoai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Panel _pnlTuyChon = new Panel();
        private readonly Label _lblTuLuan = new Label();
        private readonly TextBox _txtTuyChonMoi = new TextBox { MaxLength = 255 };
        private readonly Button _btnThemTC;
        private readonly ListBox _lst = new ListBox();
        private readonly Button _btnSuaTC;
        private readonly Button _btnXoaTC;
        private readonly Label _lblSoTC = new Label();
        private readonly Label _lblError = new Label();
        private readonly Button _btnLuuTiep;

        /// <summary>Số câu hỏi đã lưu thành công trong lần mở hộp thoại này.</summary>
        public int SoCauDaLuu { get; private set; }
        /// <summary>Mã câu hỏi lưu gần nhất (để danh sách chọn lại).</summary>
        public string MaCauHoiCuoi { get; private set; }

        /// <param name="laSoThich">Đang sửa bộ hồ sơ sở thích.</param>
        /// <param name="coCauMonKhac">Hồ sơ sở thích đã có câu "Món yêu thích" khác (mỗi hồ sơ chỉ 1 câu).</param>
        public CauHoiKhaoSatDialog(string maKhaoSat, CauHoiDto edit, bool laSoThich = false, bool coCauMonKhac = false)
            : base(edit == null ? "Thêm câu hỏi" : "Sửa câu hỏi",
                   edit == null ? "Nhập nội dung, chọn loại câu hỏi và các tùy chọn trả lời." : "Mã câu hỏi: " + edit.MaCauHoi + (edit.DaCoTraLoi ? " · đã có khách trả lời" : ""),
                   DlgWidth, 466, edit == null ? "Lưu câu hỏi" : "Lưu thay đổi")
        {
            _maKhaoSat = maKhaoSat;
            _edit = edit;
            _laSoThich = laSoThich;
            const int L = Gutter, W = DlgWidth - Gutter * 2;

            Field(Body, "Nội dung câu hỏi", _txtNoiDung, L, 4, W, true);
            _txtNoiDung.Height = 58;
            UiStyler.SetPlaceholder(_txtNoiDung, "Ví dụ: Anh/chị đánh giá thế nào về chất lượng món ăn?");

            Field(Body, "Loại câu hỏi", _cboLoai, L, 98, 300, true);
            _cboLoai.Items.AddRange(new object[] { "Trắc nghiệm — khách chọn đáp án", "Tự luận — khách tự nhập câu trả lời" });
            if (edit != null && edit.DaCoTraLoi)
            {
                _cboLoai.Enabled = false;
                Hint(Body, "Đã có người trả lời nên không đổi loại được.", L + 316, 148, W - 316);
            }

            _chkChonNhieu.Location = new Point(L + 316, 100);
            _chkChonNhieu.Font = new Font(ThemeManager.FontFamily, 9F);
            Body.Controls.Add(_chkChonNhieu);
            _chkMonYeuThich.Location = new Point(L + 316, 124);
            _chkMonYeuThich.Font = new Font(ThemeManager.FontFamily, 9F);
            bool laCauMonHienTai = edit != null && edit.LaCauMonYeuThich;
            // Chỉ hồ sơ sở thích mới có câu món yêu thích, và mỗi hồ sơ chỉ có 1 câu
            _chkMonYeuThich.Visible = laSoThich && (laCauMonHienTai || !coCauMonKhac);
            Body.Controls.Add(_chkMonYeuThich);

            // Khối tùy chọn (chỉ hiện với trắc nghiệm)
            _pnlTuyChon.SetBounds(L, 166, W, 262);
            _pnlTuyChon.BackColor = Color.White;
            Body.Controls.Add(_pnlTuyChon);
            FieldLabel(_pnlTuyChon, "Tùy chọn trả lời", 0, 0, true);
            _lblSoTC.SetBounds(W - 220, 0, 220, 20);
            _lblSoTC.TextAlign = ContentAlignment.MiddleRight;
            _lblSoTC.Font = new Font(ThemeManager.FontFamily, 8.5F);
            _lblSoTC.ForeColor = ThemeManager.Muted;
            _lblSoTC.UseMnemonic = false;
            _pnlTuyChon.Controls.Add(_lblSoTC);

            _btnThemTC = MakeButton("Thêm", ButtonSkin.Kind.Soft, 92);
            _btnSuaTC = MakeButton("Sửa", ButtonSkin.Kind.Secondary, 92);
            _btnXoaTC = MakeButton("Xóa", ButtonSkin.Kind.Danger, 92);
            int colX = W - 92;
            _txtTuyChonMoi.SetBounds(0, 28, colX - 10, 30);
            _pnlTuyChon.Controls.Add(_txtTuyChonMoi);
            _cboMon.SetBounds(0, 28, colX - 10, 30);
            _pnlTuyChon.Controls.Add(_cboMon);
            UiStyler.SetPlaceholder(_txtTuyChonMoi, "Nhập tùy chọn rồi nhấn Enter (ví dụ: Rất hài lòng)");
            _btnThemTC.Location = new Point(colX, 24);
            _pnlTuyChon.Controls.Add(_btnThemTC);

            // Khung viền mảnh bo góc (UiStyler đổi Panel FixedSingle thành viền mảnh)
            var lstFrame = _lstFrame;
            lstFrame.SetBounds(0, 72, colX - 10, 188);
            _pnlTuyChon.Controls.Add(lstFrame);
            _lst.Dock = DockStyle.Fill;
            _lst.BorderStyle = BorderStyle.None;
            _lst.DrawMode = DrawMode.OwnerDrawFixed;
            _lst.ItemHeight = 34;
            _lst.IntegralHeight = false;
            _lst.Font = new Font(ThemeManager.FontFamily, 9.5F);
            _lst.DrawItem += DrawOption;
            lstFrame.Controls.Add(_lst);
            _btnSuaTC.Location = new Point(colX, 72);
            _btnXoaTC.Location = new Point(colX, 72 + 46);
            _pnlTuyChon.Controls.Add(_btnSuaTC);
            _pnlTuyChon.Controls.Add(_btnXoaTC);
            // Câu "Món yêu thích": thêm một lần mọi món đang bán còn thiếu
            _btnThemTatCa = MakeButton("Thêm tất cả", ButtonSkin.Kind.Secondary, 92);
            _btnThemTatCa.Location = new Point(colX, 72 + 92);
            _btnThemTatCa.Visible = false;
            _pnlTuyChon.Controls.Add(_btnThemTatCa);
            // Nút tự nới theo chữ / DPI → xếp lại cột nút để không tràn mép phải
            foreach (var b in CotNut) b.SizeChanged += (s, e) => XepCotNut();
            XepCotNut();

            _lblTuLuan.SetBounds(L, 166, W, 56);
            _lblTuLuan.Text = "Câu hỏi tự luận không cần tùy chọn.\nKhách hàng sẽ nhập câu trả lời vào một ô văn bản; bạn xem các câu trả lời trong phần Thống kê.";
            _lblTuLuan.ForeColor = ThemeManager.Ink2;
            _lblTuLuan.BackColor = ThemeManager.Surface2;
            _lblTuLuan.Padding = new Padding(12, 8, 12, 8);
            _lblTuLuan.Font = new Font(ThemeManager.FontFamily, 9F);
            _lblTuLuan.UseMnemonic = false;
            Body.Controls.Add(_lblTuLuan);

            _lblError.SetBounds(L, 432, W, 34);
            _lblError.ForeColor = ThemeManager.Red;
            _lblError.Font = new Font(ThemeManager.FontFamily, 9F);
            _lblError.UseMnemonic = false;
            Body.Controls.Add(_lblError);

            if (edit == null)
            {
                _btnLuuTiep = AddLeftButton("Lưu & thêm câu khác", ButtonSkin.Kind.Secondary);
                _btnLuuTiep.Click += async (s, e) => await LuuAsync(true);
            }

            // Dữ liệu ban đầu
            if (edit != null)
            {
                _txtNoiDung.Text = edit.NoiDungCauHoi ?? "";
                _cboLoai.SelectedIndex = edit.LaTracNghiem ? 0 : 1;
                _chkChonNhieu.Checked = edit.ChonNhieu;
                _chkMonYeuThich.Checked = laCauMonHienTai;
                // Không bỏ được vai trò câu món yêu thích (API chặn); muốn bỏ thì xóa câu hỏi
                if (laCauMonHienTai) _chkMonYeuThich.Enabled = false;
                foreach (var t in edit.TuyChon)
                    _lst.Items.Add(new OptItem { Ma = t.MaTuyChon, Text = t.NoiDungTuyChon ?? "", Goc = t.NoiDungTuyChon ?? "", MaMon = t.MaMon, NgungBan = t.NgungBan });
            }
            else _cboLoai.SelectedIndex = 0;

            _cboLoai.SelectedIndexChanged += (s, e) => { _lblError.Text = ""; if (!LaTracNghiem) _chkChonNhieu.Checked = false; UpdateUi(); };
            _chkChonNhieu.CheckedChanged += (s, e) => UpdateUi();
            _chkMonYeuThich.CheckedChanged += async (s, e) =>
            {
                _lblError.Text = "";
                if (_chkMonYeuThich.Checked)
                {
                    _cboLoai.SelectedIndex = 0;
                    _chkChonNhieu.Checked = true;
                    // Đáp án thường không dùng được trong câu món yêu thích
                    foreach (var it in Items.Where(i => i.MaMon == null).ToList()) _lst.Items.Remove(it);
                    await TaiMonAsync();
                }
                UpdateUi();
            };
            _txtNoiDung.TextChanged += (s, e) => _lblError.Text = "";
            _txtTuyChonMoi.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ThemTuyChon(); } };
            _txtTuyChonMoi.Enter += (s, e) => AcceptButton = null;
            _txtTuyChonMoi.Leave += (s, e) => AcceptButton = PrimaryButton;
            _btnThemTC.Click += (s, e) => ThemTuyChon();
            _btnSuaTC.Click += (s, e) => SuaTuyChon();
            _btnXoaTC.Click += (s, e) => XoaTuyChon();
            _btnThemTatCa.Click += (s, e) => ThemTatCaMon();
            _lst.DoubleClick += (s, e) => SuaTuyChon();
            _lst.SelectedIndexChanged += (s, e) => UpdateUi();
            _lst.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) { e.Handled = true; XoaTuyChon(); } };

            PrimaryButton.Click += async (s, e) => await LuuAsync(false);
            AcceptButton = PrimaryButton;
            Shown += async (s, e) =>
            {
                _txtNoiDung.Focus();
                if (_chkMonYeuThich.Checked) await TaiMonAsync();
            };
            UpdateUi();
        }

        private bool LaTracNghiem { get { return _cboLoai.SelectedIndex != 1; } }
        private bool LaCauMon { get { return _chkMonYeuThich.Visible && _chkMonYeuThich.Checked; } }
        private int SoToiThieu { get { return LaCauMon ? 1 : 2; } }

        /// <summary>Tải danh sách món (còn kinh doanh) cho ô chọn món của câu "Món yêu thích".</summary>
        private async Task TaiMonAsync()
        {
            if (_daTaiMon) return;
            _daTaiMon = true;
            var mons = await new MonAnService().GetAllAsync();
            if (IsDisposed) return;
            _tatCaMon = mons.Where(m => m.TrangThai && !string.IsNullOrWhiteSpace(m.MaMonAn))
                .OrderBy(m => m.TenMonAn)
                .Select(m => new MonItem { Ma = m.MaMonAn, Ten = m.TenMonAn ?? m.MaMonAn })
                .ToList();
            if (_tatCaMon.Count == 0) _lblError.Text = "Không tải được danh sách món ăn.";
            UpdateUi();
        }

        /// <summary>Món đang bán chưa có trong danh sách đáp án (nguồn cho ô chọn món).</summary>
        private List<MonItem> MonConThieu()
        {
            if (_tatCaMon == null) return new List<MonItem>();
            var daCo = new HashSet<string>(Items.Where(i => i.MaMon != null).Select(i => i.MaMon));
            return _tatCaMon.Where(m => !daCo.Contains(m.Ma)).ToList();
        }

        /// <summary>Đổ lại ô chọn món theo danh sách đáp án hiện tại, giữ món đang chọn nếu còn.</summary>
        private void LamMoiCboMon()
        {
            var dangChon = (_cboMon.SelectedItem as MonItem)?.Ma;
            var conThieu = MonConThieu();
            _cboMon.BeginUpdate();
            _cboMon.Items.Clear();
            foreach (var m in conThieu) _cboMon.Items.Add(m);
            _cboMon.EndUpdate();
            if (conThieu.Count > 0)
            {
                int idx = conThieu.FindIndex(m => m.Ma == dangChon);
                _cboMon.SelectedIndex = idx >= 0 ? idx : 0;
            }
            _cboMon.Enabled = conThieu.Count > 0;
        }

        private void ThemTatCaMon()
        {
            var conThieu = MonConThieu();
            if (conThieu.Count == 0) return;
            foreach (var m in conThieu) _lst.Items.Add(new OptItem { Text = m.Ten, MaMon = m.Ma });
            _lst.SelectedIndex = _lst.Items.Count - 1;
            _lblError.Text = "";
            UpdateUi();
        }

        private Button[] CotNut { get { return new[] { _btnThemTC, _btnSuaTC, _btnXoaTC, _btnThemTatCa }; } }

        /// <summary>Cột nút bên phải: cùng độ rộng (theo nút chữ dài nhất), canh sát mép phải; ô nhập / danh sách co theo.</summary>
        private void XepCotNut()
        {
            if (_dangXepCot) return;
            _dangXepCot = true;
            try
            {
                int W = DlgWidth - Gutter * 2;
                var nuts = CotNut;
                int colW = nuts.Max(b => b.Width);
                foreach (var b in nuts) ButtonSkin.EnableAutoFit(b, colW);
                colW = nuts.Max(b => b.Width);
                int colX = W - colW;
                _btnThemTC.Location = new Point(colX, 24);
                _btnSuaTC.Location = new Point(colX, 72);
                _btnXoaTC.Location = new Point(colX, 72 + 46);
                _btnThemTatCa.Location = new Point(colX, 72 + 92);
                _txtTuyChonMoi.Width = colX - 10;
                _cboMon.Width = colX - 10;
                _lstFrame.Width = colX - 10;
            }
            finally { _dangXepCot = false; }
        }

        private List<OptItem> Items { get { return _lst.Items.Cast<OptItem>().ToList(); } }

        private void UpdateUi()
        {
            _pnlTuyChon.Visible = LaTracNghiem;
            _lblTuLuan.Visible = !LaTracNghiem;
            _chkChonNhieu.Enabled = LaTracNghiem && !LaCauMon;
            _cboLoai.Enabled = !LaCauMon && !(_edit != null && _edit.DaCoTraLoi);
            _cboMon.Visible = LaCauMon;
            _txtTuyChonMoi.Visible = !LaCauMon;
            bool sel = _lst.SelectedItem != null;
            _btnSuaTC.Enabled = sel;
            _btnXoaTC.Enabled = sel;
            int n = _lst.Items.Count;
            int toiThieu = SoToiThieu;
            _lblSoTC.Text = n + (LaCauMon ? " món" : " tùy chọn") + (n < toiThieu ? " · cần ít nhất " + toiThieu : "");
            _lblSoTC.ForeColor = n < toiThieu ? ThemeManager.Amber : ThemeManager.Muted;

            // Câu món: ô chọn chỉ còn món chưa có; hết món thì khóa Thêm / Thêm tất cả
            _btnThemTatCa.Visible = LaCauMon;
            _btnThemTC.Enabled = true;
            if (LaCauMon && _tatCaMon != null)
            {
                LamMoiCboMon();
                bool conMon = _cboMon.Items.Count > 0;
                _btnThemTC.Enabled = conMon;
                _btnThemTatCa.Enabled = conMon;
                if (!conMon && _tatCaMon.Count > 0) _lblSoTC.Text += " · đã có đủ tất cả món đang bán";
            }
            else if (LaCauMon) _btnThemTatCa.Enabled = false;
        }

        private void DrawOption(object sender, DrawItemEventArgs e)
        {
            var g = e.Graphics;
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var br = new SolidBrush(sel ? ThemeManager.PrimarySoft : Color.White)) g.FillRectangle(br, e.Bounds);
            if (e.Index < 0 || e.Index >= _lst.Items.Count) return;
            var it = (OptItem)_lst.Items[e.Index];

            // Ô tròn chữ cái A, B, C... giống giao diện khách
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var circle = new Rectangle(e.Bounds.X + 10, e.Bounds.Y + (e.Bounds.Height - 20) / 2, 20, 20);
            using (var pen = new Pen(sel ? ThemeManager.Primary : ThemeManager.Line, 1.5f)) g.DrawEllipse(pen, circle);
            string chu = e.Index < 26 ? ((char)('A' + e.Index)).ToString() : (e.Index + 1).ToString();
            using (var f = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                TextRenderer.DrawText(g, chu, f, circle, sel ? ThemeManager.Primary : ThemeManager.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            string tag = it.Ma == null ? "mới" : (it.Text != it.Goc ? "đã sửa" : (it.NgungBan ? "ngừng bán" : null));
            int tagW = 0;
            if (tag != null)
            {
                using (var f = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                {
                    tagW = TextRenderer.MeasureText(g, tag, f).Width + 10;
                    var tr = new Rectangle(e.Bounds.Right - tagW - 10, e.Bounds.Y + (e.Bounds.Height - 18) / 2, tagW, 18);
                    using (var path = SkinUtil.Round(tr, 9))
                    using (var br = new SolidBrush(it.Ma == null ? ThemeManager.GreenSoft : ThemeManager.AmberSoft)) g.FillPath(br, path);
                    TextRenderer.DrawText(g, tag, f, tr, it.Ma == null ? ThemeManager.Green : ThemeManager.Amber,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
            var textRect = new Rectangle(circle.Right + 10, e.Bounds.Y, e.Bounds.Width - circle.Right - 20 - tagW - 10, e.Bounds.Height);
            TextRenderer.DrawText(g, it.Text, _lst.Font, textRect, ThemeManager.Ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            using (var pen = new Pen(ThemeManager.Line)) g.DrawLine(pen, e.Bounds.Left + 8, e.Bounds.Bottom - 1, e.Bounds.Right - 8, e.Bounds.Bottom - 1);
        }

        // ── Tùy chọn ─────────────────────────────────────────────────────────

        private bool TrungTuyChon(string text, OptItem tru)
        {
            return Items.Any(i => i != tru && string.Equals(i.Text.Trim(), text.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }

        private void ThemTuyChon()
        {
            if (LaCauMon)
            {
                var mon = _cboMon.SelectedItem as MonItem;
                if (mon == null) { _lblError.Text = "Vui lòng chọn món."; return; }
                if (Items.Any(i => i.MaMon == mon.Ma)) { _lblError.Text = "Món \"" + mon.Ten + "\" đã có trong danh sách."; return; }
                _lst.Items.Add(new OptItem { Text = mon.Ten, MaMon = mon.Ma });
                _lst.SelectedIndex = _lst.Items.Count - 1;
                _lblError.Text = "";
                UpdateUi();
                return;
            }
            string t = _txtTuyChonMoi.Text.Trim();
            if (t.Length == 0) { _txtTuyChonMoi.Focus(); return; }
            if (TrungTuyChon(t, null)) { _lblError.Text = "Tùy chọn \"" + t + "\" đã có trong danh sách."; _txtTuyChonMoi.SelectAll(); _txtTuyChonMoi.Focus(); return; }
            _lst.Items.Add(new OptItem { Text = t });
            _lst.SelectedIndex = _lst.Items.Count - 1;
            _txtTuyChonMoi.Text = "";
            _txtTuyChonMoi.Focus();
            _lblError.Text = "";
            UpdateUi();
        }

        private void SuaTuyChon()
        {
            var it = _lst.SelectedItem as OptItem;
            if (it == null) return;
            var others = Items.Where(i => i != it).Select(i => i.Text).ToList();
            using (var dlg = new TuyChonCauHoiDialog(it.Text, others, _lst.SelectedIndex))
            {
                if (Notify.ShowDialog(dlg, this) != DialogResult.OK) return;
                it.Text = dlg.Value;
                int idx = _lst.SelectedIndex;
                _lst.Items[idx] = it;   // vẽ lại dòng
                _lst.SelectedIndex = idx;
            }
            UpdateUi();
        }

        private void XoaTuyChon()
        {
            var it = _lst.SelectedItem as OptItem;
            if (it == null) return;
            if (_edit != null && _edit.DaCoTraLoi && it.Ma != null &&
                !Notify.Confirm(this, "Câu hỏi đã có người trả lời. Nếu tùy chọn \"" + it.Goc + "\" đã có người chọn, máy chủ sẽ từ chối xóa khi lưu.\nVẫn bỏ tùy chọn này khỏi danh sách?", "Xóa tùy chọn"))
                return;
            int idx = _lst.SelectedIndex;
            _lst.Items.RemoveAt(idx);
            if (_lst.Items.Count > 0) _lst.SelectedIndex = Math.Min(idx, _lst.Items.Count - 1);
            UpdateUi();
        }

        // ── Lưu ──────────────────────────────────────────────────────────────

        private bool KiemTra()
        {
            string nd = _txtNoiDung.Text.Trim();
            if (nd.Length == 0) return Fail(_txtNoiDung, "Vui lòng nhập nội dung câu hỏi.");
            if (nd.Length < 5) return Fail(_txtNoiDung, "Nội dung câu hỏi quá ngắn.");
            if (LaTracNghiem)
            {
                if (LaCauMon)
                {
                    if (!Items.Any(i => i.MaMon != null)) return Fail(_cboMon, "Câu \"Món yêu thích\" cần ít nhất 1 món.");
                    return true;
                }
                if (_txtTuyChonMoi.Text.Trim().Length > 0)
                    return Fail(_txtTuyChonMoi, "Bạn đang nhập dở một tùy chọn — nhấn Thêm (hoặc xóa chữ trong ô) trước khi lưu.");
                if (_lst.Items.Count < 2) return Fail(_txtTuyChonMoi, "Câu hỏi trắc nghiệm cần ít nhất 2 tùy chọn.");
                if (Items.Any(i => i.Text.Trim().Length == 0)) return Fail(_lst, "Có tùy chọn đang để trống.");
            }
            return true;
        }

        private bool Fail(Control c, string msg)
        {
            _lblError.Text = msg;
            c.Focus();
            return false;
        }

        private CauHoiUpsertRequest TaoRequest()
        {
            return new CauHoiUpsertRequest
            {
                NoiDung = _txtNoiDung.Text.Trim(),
                LoaiCauHoi = LaTracNghiem ? KhaoSatConst.TracNghiem : KhaoSatConst.TuLuan,
                TuyChons = LaTracNghiem && !LaCauMon ? Items.Select(i => i.Text.Trim()).ToList() : new List<string>(),
                ChonNhieu = LaTracNghiem && (LaCauMon || _chkChonNhieu.Checked),
                LaCauMonYeuThich = LaCauMon,
                MaMons = LaCauMon ? Items.Where(i => i.MaMon != null).Select(i => i.MaMon).ToList() : new List<string>()
            };
        }

        private async Task LuuAsync(bool themTiep)
        {
            if (!KiemTra()) return;
            var req = TaoRequest();
            SetBusy(true);
            ApiResult r;

            if (_edit == null)
            {
                r = await _service.AddCauHoiAsync(_maKhaoSat, req);
                if (IsDisposed) return;
                SetBusy(false);
                if (!r.Success) { _lblError.Text = r.Message; return; }
                SoCauDaLuu++;
                MaCauHoiCuoi = r.Field("maCauHoi") ?? MaCauHoiCuoi;
                if (themTiep)
                {
                    if (SubtitleLabel != null) SubtitleLabel.Text = "Đã thêm " + SoCauDaLuu + " câu hỏi. Nhập câu tiếp theo hoặc nhấn Đóng.";
                    _txtNoiDung.Text = "";
                    _lst.Items.Clear();
                    _lblError.Text = "";
                    UpdateUi();
                    _txtNoiDung.Focus();
                    return;
                }
            }
            else
            {
                // 1. Tùy chọn đã có mà đổi chữ: cập nhật theo mã để giữ lượt chọn cũ
                if (LaTracNghiem)
                {
                    foreach (var it in Items.Where(i => i.Ma != null && i.Text.Trim() != (i.Goc ?? "").Trim()))
                    {
                        r = await _service.UpdateTuyChonAsync(_maKhaoSat, _edit.MaCauHoi, it.Ma, it.Text.Trim());
                        if (IsDisposed) return;
                        if (!r.Success) { SetBusy(false); _lblError.Text = "Tùy chọn \"" + it.Goc + "\": " + r.Message; return; }
                        it.Goc = it.Text.Trim();
                        SoCauDaLuu = Math.Max(SoCauDaLuu, 1);
                    }
                }
                // 2. Nội dung, loại và danh sách tùy chọn cuối cùng (API tự thêm tùy chọn mới, xóa tùy chọn bị bỏ)
                r = await _service.UpdateCauHoiAsync(_maKhaoSat, _edit.MaCauHoi, req);
                if (IsDisposed) return;
                SetBusy(false);
                if (!r.Success) { _lblError.Text = r.Message; return; }
                SoCauDaLuu++;
                MaCauHoiCuoi = _edit.MaCauHoi;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}