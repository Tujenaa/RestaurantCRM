using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Controls.BaoCao;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Services;
using RestaurantCRM.Shared;

namespace RestaurantCRM.App.Forms.BaoCao
{
    /// <summary>
    /// Trang "Báo cáo doanh thu" đa kỳ (Tháng / Quý / 3 năm gần đây):
    /// - Thanh lọc chung: Kỳ [Tháng | Quý | 3 năm] • Năm • Hiển thị [Top 5 | Top 10 | Tất cả] • Làm mới • Xuất Excel / PDF / In
    /// - 4 thẻ KPI tổng quan
    /// - 4 Tab: Thu – Chi | Sản phẩm | Nhân viên | Khách hàng
    /// - Bố cục chia đôi: Trái = Bảng ma trận (có dòng Tổng cộng, click dòng lọc biểu đồ) | Phải = Biểu đồ cột nhóm GDI+
    /// </summary>
    public class BaoCaoBanHangForm : Form
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly BaoCaoService _service;

        private Panel _scroll;

        // 1. Thanh lọc chung
        private BcCard _cardFilter;
        private BcSegmented _segKy;
        private Label _lblNam;
        private BcSelect _selNam;
        private Label _lblTop;
        private BcSelect _selTop;
        private BcButton _btnRefresh;
        private Button _btnExcel;
        private BcButton _btnMoreExport;
        private Label _lblStatus;

        // 2. 4 thẻ KPI tổng quan
        private BaoCaoKpiTile _kpiThu;
        private BaoCaoKpiTile _kpiChi;
        private BaoCaoKpiTile _kpiLoiNhuan;
        private BaoCaoKpiTile _kpiTop;

        // 3. Thanh 4 Tab
        private BcTabBar _tabs;

        // 4. Vùng chia đôi: Trái (Bảng ma trận) | Phải (Biểu đồ cột nhóm)
        private Panel _splitHost;
        private BcCard _cardLeft;
        private BcSearchBox _searchBox;
        private DataGridView _dgv;

        private BcCard _cardRight;
        private BcButton _btnShowAll;
        private PastelStatBox _miniLeft;
        private PastelStatBox _miniRight;
        private BcGroupedBarChart _chart;

        // Trạng thái dữ liệu
        private BaoCaoTongHopDto _data;
        private List<DongBaoCaoKyDto> _displayedRows = new List<DongBaoCaoKyDto>();
        private DongBaoCaoKyDto _focusedItem;
        private bool _loaded;
        private bool _suppressSelection;

        public BaoCaoBanHangForm()
        {
            _service = new BaoCaoService();

            Text = "Báo cáo doanh thu | Lẩu Phố";
            Tag = UiStyler.NoStyleTag;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1260, 860);
            MinimumSize = new Size(980, 680);
            BackColor = BcTheme.Bg;
            Font = BcTheme.F(9.5F);
            DoubleBuffered = true;

            BuildUI();

            Shown += async (s, e) =>
            {
                InitFilters();
                Relayout();
                await LoadDataAsync();
            };
        }

        private void InitFilters()
        {
            int y = DateTime.Now.Year;
            _selNam.SetItems(new[] { y.ToString(), (y - 1).ToString(), (y - 2).ToString() }, 0);
            _selTop.SetItems(new[] { "Top 5", "Top 10", "Tất cả" }, 0);
            _segKy.SelectedIndex = 1; // Mặc định: Quý
        }

        private int SelectedYear
        {
            get
            {
                int y;
                return _selNam?.SelectedItem != null && int.TryParse(_selNam.SelectedItem, out y) ? y : DateTime.Now.Year;
            }
        }

        private string SelectedKy
        {
            get
            {
                if (_segKy == null) return "Quy";
                if (_segKy.SelectedIndex == 0) return "Thang";
                if (_segKy.SelectedIndex == 2) return "Nam";
                return "Quy";
            }
        }

        private string SelectedKyLabel => SelectedKy == "Thang" ? "Tháng" : SelectedKy == "Nam" ? "3 Năm" : "Quý";

        private int SelectedTopLimit
        {
            get
            {
                if (_selTop == null || _selTop.SelectedIndex == 2) return int.MaxValue;
                return _selTop.SelectedIndex == 1 ? 10 : 5;
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  DỰNG GIAO DIỆN
        // ═════════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            _scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BcTheme.Bg
            };
            _scroll.HorizontalScroll.Enabled = false;
            _scroll.HorizontalScroll.Visible = false;
            UiStyler.EnableDoubleBuffered(_scroll);
            Controls.Add(_scroll);

            // ── 1. Thanh lọc chung ──────────────────────────────────────
            _cardFilter = new BcCard { Height = 62 };

            _segKy = new BcSegmented("Tháng", "Quý", "3 năm");
            _segKy.SelectedIndexChanged += async (s, e) =>
            {
                if (_loaded) await LoadDataAsync();
            };

            _lblNam = new Label
            {
                Text = "Năm",
                AutoSize = true,
                Font = BcTheme.F(9.5F, FontStyle.Bold),
                ForeColor = BcTheme.Text2,
                BackColor = Color.White
            };
            _selNam = new BcSelect { BoldValue = true };
            _selNam.SelectedIndexChanged += async (s, e) =>
            {
                if (_loaded) await LoadDataAsync();
            };

            _lblTop = new Label
            {
                Text = "Hiển thị",
                AutoSize = true,
                Font = BcTheme.F(9.5F, FontStyle.Bold),
                ForeColor = BcTheme.Text2,
                BackColor = Color.White
            };
            _selTop = new BcSelect { BoldValue = false };
            _selTop.SelectedIndexChanged += (s, e) =>
            {
                if (!_loaded) return;
                _focusedItem = null;
                RenderCurrentTab();
            };

            _btnRefresh = new BcButton("Làm mới");
            _btnRefresh.Click += async (s, e) => await LoadDataAsync();

            _btnExcel = new Button
            {
                Text = "Xuất Excel",
                FlatStyle = FlatStyle.Flat,
                BackColor = BcTheme.Brand,
                ForeColor = Color.White,
                Font = BcTheme.F(9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Size = new Size(106, 36),
                UseMnemonic = false,
                Tag = UiStyler.NoStyleTag
            };
            _btnExcel.FlatAppearance.BorderSize = 0;
            _btnExcel.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#A63509");
            _btnExcel.Click += async (s, e) => await ExportActions.XuatAsync(_btnExcel, TaoBangXuat, false);

            _btnMoreExport = new BcButton("PDF / In ▾");
            ExportActions.GanMenu(_btnMoreExport, TaoBangXuat);

            _lblStatus = new Label
            {
                Text = "",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = BcTheme.F(9F),
                ForeColor = BcTheme.Muted,
                BackColor = Color.White
            };

            _cardFilter.Controls.AddRange(new Control[]
            {
                _segKy, _lblNam, _selNam, _lblTop, _selTop, _btnRefresh, _btnExcel, _btnMoreExport, _lblStatus
            });
            _scroll.Controls.Add(_cardFilter);

            // ── 2. 4 thẻ KPI tổng quan ──────────────────────────────────
            _kpiThu = new BaoCaoKpiTile("Tổng doanh thu", "0 đ", "0 đơn hoàn tất", BcTheme.Brand);
            _kpiChi = new BaoCaoKpiTile("Giá vốn & hao hụt", "0 đ", "Hao hụt 0 đ", BcTheme.AmberText);
            _kpiLoiNhuan = new BaoCaoKpiTile("Lợi nhuận gộp", "0 đ", "Biên lãi gộp 0.0%", BcTheme.Green);
            _kpiTop = new BaoCaoKpiTile("Nhân viên xuất sắc", "Chưa có", "Món bán chạy: Chưa có", BcTheme.Muted);
            _scroll.Controls.AddRange(new Control[] { _kpiThu, _kpiChi, _kpiLoiNhuan, _kpiTop });

            // ── 3. Thanh 4 Tab ──────────────────────────────────────────
            _tabs = new BcTabBar
            {
                Items = new[] { "Thu – Chi", "Sản phẩm", "Nhân viên", "Khách hàng" }
            };
            _tabs.SelectedIndexChanged += (s, e) =>
            {
                _focusedItem = null;
                if (_searchBox != null) _searchBox.Text = "";
                UpdateTopFilterVisibility();
                RenderCurrentTab();
                Relayout();
            };
            _scroll.Controls.Add(_tabs);

            // ── 4. Vùng chia đôi Trái (Bảng) | Phải (Biểu đồ) ───────────
            _splitHost = new Panel { BackColor = BcTheme.Bg };

            // Card Trái: Bảng ma trận
            _cardLeft = new BcCard
            {
                Title = "Thống kê Tổng thu – Tổng chi",
                Subtitle = "Đơn vị: VNĐ"
            };
            _searchBox = new BcSearchBox("Tìm theo tên, mã...");
            _searchBox.SearchChanged += (s, e) =>
            {
                _focusedItem = null;
                RenderCurrentTab();
            };

            _dgv = BuildPivotGrid();
            _cardLeft.Controls.AddRange(new Control[] { _searchBox, _dgv });

            // Card Phải: Biểu đồ cột nhóm
            _cardRight = new BcCard
            {
                Title = "Biểu đồ Doanh thu theo Quý",
                Subtitle = "Tất cả mục đang hiển thị"
            };
            _btnShowAll = new BcButton("Xem tất cả") { Visible = false };
            _btnShowAll.Click += (s, e) =>
            {
                _focusedItem = null;
                _dgv.ClearSelection();
                RenderChartAndMinis();
            };

            _miniLeft = new PastelStatBox(BcTheme.MiniBg, BcTheme.Text);
            _miniRight = new PastelStatBox(BcTheme.BrandSoft, BcTheme.Brand);
            _chart = new BcGroupedBarChart();

            _cardRight.Controls.AddRange(new Control[] { _btnShowAll, _miniLeft, _miniRight, _chart });

            _splitHost.Controls.AddRange(new Control[] { _cardLeft, _cardRight });
            _scroll.Controls.Add(_splitHost);

            _scroll.Resize += (s, e) => Relayout();
            UpdateTopFilterVisibility();
        }

        private DataGridView BuildPivotGrid()
        {
            var g = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = BcTheme.Line2,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 40,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 46 },
                ScrollBars = ScrollBars.Both,
                Tag = UiStyler.NoStyleTag
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = BcTheme.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.ForeColor = BcTheme.Muted;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = BcTheme.HeaderBg;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = BcTheme.Muted;
            g.ColumnHeadersDefaultCellStyle.Font = BcTheme.F(8.25F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = BcTheme.Text;
            g.DefaultCellStyle.Font = BcTheme.F(9F);
            g.DefaultCellStyle.SelectionBackColor = BcTheme.HoverBg;
            g.DefaultCellStyle.SelectionForeColor = BcTheme.Text;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            UiStyler.EnableDoubleBuffered(g);

            // Tự vẽ cột đầu tiên (2 dòng: Tên đậm + dòng phụ "Đã bán / Số đơn • Xem biểu đồ")
            g.CellPainting += OnPivotCellPainting;
            g.CellClick += OnPivotCellClick;
            return g;
        }

        private void OnPivotCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            var row = _dgv.Rows[e.RowIndex];
            var dto = row.Tag as DongBaoCaoKyDto;
            if (dto == null) return; // Dòng Tổng cộng vẽ mặc định

            e.PaintBackground(e.CellBounds, true);

            bool isSelected = row.Selected || (_focusedItem != null && string.Equals(_focusedItem.Ma, dto.Ma, StringComparison.OrdinalIgnoreCase));
            string prefix = _tabs.SelectedIndex == 0 ? "" : $"{e.RowIndex + 1}. ";
            string mainText = prefix + dto.Ten;

            string subText;
            if (_tabs.SelectedIndex == 0)
                subText = dto.PhuDe;
            else if (_tabs.SelectedIndex == 1)
                subText = $"Đã bán: {dto.SoLuong:N0} • Xem biểu đồ";
            else
                subText = $"{dto.SoLuong:N0} đơn • Xem biểu đồ";

            var fMain = BcTheme.F(9F, FontStyle.Bold);
            var fSub = BcTheme.F(7.75F);
            int padX = 10;
            int topY = e.CellBounds.Y + 6;
            int w = Math.Max(20, e.CellBounds.Width - padX * 2);

            Color titleColor = isSelected ? BcTheme.Brand : BcTheme.Text;
            BcTheme.DrawText(e.Graphics, mainText, fMain, new Rectangle(e.CellBounds.X + padX, topY, w, 19), titleColor, TextFormatFlags.EndEllipsis);
            BcTheme.DrawText(e.Graphics, subText, fSub, new Rectangle(e.CellBounds.X + padX, topY + 19, w, 16), BcTheme.Muted, TextFormatFlags.EndEllipsis);

            using (var pen = new Pen(BcTheme.Line2))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            e.Handled = true;
        }

        private void OnPivotCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressSelection || e.RowIndex < 0) return;
            var dto = _dgv.Rows[e.RowIndex].Tag as DongBaoCaoKyDto;
            if (dto == null)
            {
                // Click dòng Tổng cộng → về xem tất cả
                _focusedItem = null;
                _dgv.ClearSelection();
            }
            else if (_focusedItem != null && string.Equals(_focusedItem.Ma, dto.Ma, StringComparison.OrdinalIgnoreCase))
            {
                // Click lại chính dòng đang chọn → bỏ lọc riêng
                _focusedItem = null;
                _dgv.ClearSelection();
            }
            else
            {
                _focusedItem = dto;
            }
            RenderChartAndMinis();
        }

        private void UpdateTopFilterVisibility()
        {
            bool showTop = _tabs != null && _tabs.SelectedIndex != 0;
            if (_lblTop != null) _lblTop.Visible = showTop;
            if (_selTop != null) _selTop.Visible = showTop;
            if (_searchBox != null) _searchBox.Visible = showTop;
        }

        // ═════════════════════════════════════════════════════════════════
        //  BỐ CỤC RESPONSIVE
        // ═════════════════════════════════════════════════════════════════
        private void Relayout()
        {
            if (_scroll == null || _cardFilter == null || _splitHost == null || _scroll.ClientSize.Width <= 0)
                return;

            const int padX = 18;
            const int gap = 14;
            int sx = _scroll.HorizontalScroll.Value;
            int sy = _scroll.VerticalScroll.Value;
            int x0 = padX - sx;
            int y = 8 - sy;
            int w = Math.Max(820, _scroll.ClientSize.Width - padX * 2);

            _scroll.SuspendLayout();

            // 1. Thanh lọc chung
            _cardFilter.SetBounds(x0, y, w, 62);
            int cy = 62;
            _segKy.Location = new Point(16, (cy - _segKy.Height) / 2);
            _lblNam.Location = new Point(_segKy.Right + 16, (cy - _lblNam.Height) / 2);
            _selNam.Location = new Point(_lblNam.Right + 6, (cy - _selNam.Height) / 2);

            int nextX = _selNam.Right + 14;
            if (_lblTop.Visible)
            {
                _lblTop.Location = new Point(nextX, (cy - _lblTop.Height) / 2);
                _selTop.Location = new Point(_lblTop.Right + 6, (cy - _selTop.Height) / 2);
                nextX = _selTop.Right + 14;
            }

            _btnRefresh.Location = new Point(nextX, (cy - _btnRefresh.Height) / 2);
            _btnExcel.Location = new Point(_btnRefresh.Right + 8, (cy - _btnExcel.Height) / 2);
            _btnMoreExport.Location = new Point(_btnExcel.Right + 8, (cy - _btnMoreExport.Height) / 2);

            int statusX = _btnMoreExport.Right + 12;
            _lblStatus.SetBounds(statusX, 16, Math.Max(40, w - statusX - 16), 28);
            y += 62 + gap;

            // 2. Hàng 4 KPI
            int kw = (w - gap * 3) / 4;
            var kpis = new[] { _kpiThu, _kpiChi, _kpiLoiNhuan, _kpiTop };
            for (int i = 0; i < 4; i++)
            {
                int cx = x0 + i * (kw + gap);
                int cw = i == 3 ? (x0 + w - cx) : kw;
                kpis[i].SetBounds(cx, y, cw, 100);
            }
            y += 100 + gap;

            // 3. Thanh 4 Tab
            _tabs.SetBounds(x0, y, w, 48);
            y += 48 + gap;

            // 4. Chia đôi Trái 52% (Bảng) | Phải 48% (Biểu đồ)
            int leftW = (int)Math.Round((w - gap) * 0.52);
            int rightW = w - leftW - gap;
            int minH = Math.Max(490, _scroll.ClientSize.Height - y - 20);
            int cardH = Math.Max(520, minH);

            _cardLeft.SetBounds(0, 0, leftW, cardH);
            _cardRight.SetBounds(leftW + gap, 0, rightW, cardH);

            const int p = 18;
            // Bên trong Card Trái
            _cardLeft.HeaderRightReserve = 0;

            int gridTop = 74;
            if (_searchBox.Visible)
            {
                _searchBox.SetBounds(p, 74, leftW - p * 2, 34);
                gridTop = 118;
            }
            _dgv.SetBounds(p, gridTop, leftW - p * 2, Math.Max(220, cardH - gridTop - 16));

            // Bên trong Card Phải
            _cardRight.HeaderRightReserve = _btnShowAll.Visible ? _btnShowAll.Width + 12 : 0;
            _btnShowAll.Location = new Point(rightW - p - _btnShowAll.Width, 16);

            int rInner = rightW - p * 2;
            int miniW = (rInner - 12) / 2;
            _miniLeft.SetBounds(p, 70, miniW, 68);
            _miniRight.SetBounds(p + miniW + 12, 70, rInner - miniW - 12, 68);

            int chartTop = _miniLeft.Bottom + 14;
            _chart.SetBounds(p, chartTop, rInner, Math.Max(240, cardH - chartTop - 14));

            _splitHost.SetBounds(x0, y, w, cardH + 18);
            _scroll.ResumeLayout(true);
        }

        // ═════════════════════════════════════════════════════════════════
        //  TẢI DỮ LIỆU & HIỂN THỊ
        // ═════════════════════════════════════════════════════════════════
        private async Task LoadDataAsync()
        {
            try
            {
                _lblStatus.Text = "Đang tải...";
                _btnRefresh.Enabled = false;
                Cursor = Cursors.WaitCursor;

                int nam = SelectedYear;
                string ky = SelectedKy;
                var dto = await _service.GetBaoCaoTongHopAsync(nam, ky);
                if (IsDisposed) return;

                if (dto == null)
                {
                    _lblStatus.Text = "Không tải được dữ liệu";
                    MessageBox.Show(this, "Không thể kết nối API báo cáo doanh thu. Hãy kiểm tra RestaurantCRM.API đang chạy.",
                        "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _data = dto;
                _focusedItem = null;

                // Đồng bộ danh sách năm từ API nếu có năm khác
                if (_data.DanhSachNam != null && _data.DanhSachNam.Count > 0)
                {
                    var items = _data.DanhSachNam.Select(x => x.ToString()).ToArray();
                    int idx = Array.IndexOf(items, nam.ToString());
                    if (idx < 0) idx = 0;
                    _loaded = false;
                    _selNam.SetItems(items, idx);
                    _loaded = true;
                }
                else
                {
                    _loaded = true;
                }

                BindKpis();
                RenderCurrentTab();
                Relayout();
                _lblStatus.Text = "Cập nhật " + DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    _lblStatus.Text = "Lỗi tải dữ liệu";
                    MessageBox.Show(this, "Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    _btnRefresh.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        private void BindKpis()
        {
            if (_data == null) return;
            string kySub = SelectedKy == "Nam"
                ? $"Giai đoạn {_data.Nam - 2} – {_data.Nam}"
                : $"Năm {_data.Nam}";

            _kpiThu.SetValue(Money(_data.TongThu), $"{_data.TongDon:N0} đơn hoàn tất • {kySub}", BcTheme.Text, BcTheme.Brand);
            _kpiChi.SetValue(Money(_data.TongChi), $"Hao hụt: {Money(_data.TongHaoHut)}", BcTheme.Text, BcTheme.AmberText);
            _kpiLoiNhuan.SetValue(Money(_data.LoiNhuan), $"Biên lãi gộp {_data.TyLeLoiNhuan:0.0}%",
                _data.LoiNhuan >= 0 ? BcTheme.Green : BcTheme.Red, _data.LoiNhuan >= 0 ? BcTheme.Green : BcTheme.Red);
            _kpiTop.SetValue(_data.NhanVienXuatSac, "Món bán chạy: " + _data.MonBanChayNhat, BcTheme.Text, BcTheme.Muted);
        }

        private List<DongBaoCaoKyDto> GetRawListForActiveTab()
        {
            if (_data == null) return new List<DongBaoCaoKyDto>();
            switch (_tabs.SelectedIndex)
            {
                case 0: return _data.BangTaiChinh ?? new List<DongBaoCaoKyDto>();
                case 1: return _data.BangMonAn ?? new List<DongBaoCaoKyDto>();
                case 2: return _data.BangNhanVien ?? new List<DongBaoCaoKyDto>();
                case 3: return _data.BangKhachHang ?? new List<DongBaoCaoKyDto>();
                default: return new List<DongBaoCaoKyDto>();
            }
        }

        private void RenderCurrentTab()
        {
            if (_data == null) return;

            int tabIdx = _tabs.SelectedIndex;
            string kyLabel = SelectedKyLabel;
            string periodDesc = SelectedKy == "Nam" ? $"{_data.Nam - 2} – {_data.Nam}" : $"năm {_data.Nam}";
            string topText = _selTop.SelectedItem ?? "Top 5";

            // 1. Lọc danh sách theo từ khóa + giới hạn Top
            var raw = GetRawListForActiveTab();
            string kw = (_searchBox != null && _searchBox.Visible) ? (_searchBox.Text ?? "").Trim() : "";
            IEnumerable<DongBaoCaoKyDto> filtered = raw;
            if (kw.Length > 0)
            {
                filtered = raw.Where(x => TimKiemTiengViet.Khop(kw, x.Ma, x.Ten, x.PhuDe));
            }
            if (tabIdx != 0 && SelectedTopLimit < int.MaxValue)
            {
                filtered = filtered.Take(SelectedTopLimit);
            }
            _displayedRows = filtered.ToList();

            // 2. Cập nhật tiêu đề Card Trái
            string entityName = tabIdx == 0 ? "Tổng Thu – Tổng Chi"
                : tabIdx == 1 ? "Sản Phẩm"
                : tabIdx == 2 ? "Nhân Viên"
                : "Khách Hàng";

            _cardLeft.Title = $"Thống Kê {entityName} Theo {kyLabel}";
            _cardLeft.Subtitle = tabIdx == 0
                ? $"Tổng thu, giá vốn & lợi nhuận • {periodDesc} • Đơn vị: VNĐ"
                : $"{topText} theo doanh thu • {periodDesc} • Chỉ tính đơn hoàn tất";
            _cardLeft.Invalidate();

            // 3. Dựng bảng ma trận
            RebuildPivotGrid(tabIdx);

            // 4. Vẽ biểu đồ + 2 mini-KPI bên phải
            RenderChartAndMinis();
        }

        private void RebuildPivotGrid(int tabIdx)
        {
            var nhanKy = _data.NhanKy ?? new List<string>();
            bool isMonthly = nhanKy.Count > 6;

            _suppressSelection = true;
            UiStyler.WithRedrawSuspended(_dgv, () =>
            {
                _dgv.Rows.Clear();
                _dgv.Columns.Clear();

                string firstHeader = tabIdx == 0 ? "CHỈ TIÊU"
                    : tabIdx == 1 ? "SẢN PHẨM"
                    : tabIdx == 2 ? "NHÂN VIÊN"
                    : "KHÁCH HÀNG";

                var colFirst = new DataGridViewTextBoxColumn
                {
                    Name = "colTen",
                    HeaderText = firstHeader,
                    Width = isMonthly ? 185 : 195,
                    MinimumWidth = 155,
                    Frozen = isMonthly,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (!isMonthly)
                {
                    colFirst.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    colFirst.FillWeight = 34;
                }
                _dgv.Columns.Add(colFirst);

                for (int i = 0; i < nhanKy.Count; i++)
                {
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = "colKy_" + i,
                        HeaderText = nhanKy[i].ToUpperInvariant(),
                        Width = isMonthly ? 112 : 98,
                        MinimumWidth = 86,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    };
                    if (!isMonthly)
                    {
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        col.FillWeight = 13;
                    }
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    _dgv.Columns.Add(col);
                }

                var colTong = new DataGridViewTextBoxColumn
                {
                    Name = "colTong",
                    HeaderText = "TỔNG CỘNG",
                    Width = 124,
                    MinimumWidth = 104,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (!isMonthly)
                {
                    colTong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    colTong.FillWeight = 17;
                }
                colTong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                colTong.DefaultCellStyle.Font = BcTheme.F(9F, FontStyle.Bold);
                colTong.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                _dgv.Columns.Add(colTong);

                // Đổ từng dòng dữ liệu
                var sumPerPeriod = new double[nhanKy.Count];
                double grandTotal = 0;

                foreach (var item in _displayedRows)
                {
                    var vals = new object[nhanKy.Count + 2];
                    vals[0] = item.Ten;
                    for (int i = 0; i < nhanKy.Count; i++)
                    {
                        double v = (item.GiaTriTheoKy != null && i < item.GiaTriTheoKy.Count) ? item.GiaTriTheoKy[i] : 0;
                        vals[i + 1] = Money(v);
                        sumPerPeriod[i] += v;
                    }
                    vals[nhanKy.Count + 1] = Money(item.TongCong);
                    grandTotal += item.TongCong;

                    int rIdx = _dgv.Rows.Add(vals);
                    _dgv.Rows[rIdx].Tag = item;
                }

                // Thêm dòng Tổng cộng ở cuối bảng (cho các tab Sản phẩm, Nhân viên, Khách hàng)
                if (tabIdx != 0 && _displayedRows.Count > 0)
                {
                    var totalVals = new object[nhanKy.Count + 2];
                    totalVals[0] = "Tổng doanh thu hiển thị";
                    for (int i = 0; i < nhanKy.Count; i++)
                        totalVals[i + 1] = Money(sumPerPeriod[i]);
                    totalVals[nhanKy.Count + 1] = Money(grandTotal);

                    int tIdx = _dgv.Rows.Add(totalVals);
                    var tRow = _dgv.Rows[tIdx];
                    tRow.Tag = null;
                    tRow.Height = 40;
                    tRow.DefaultCellStyle.BackColor = BcTheme.TotalBg;
                    tRow.DefaultCellStyle.SelectionBackColor = BcTheme.BrandSoft;
                    tRow.DefaultCellStyle.Font = BcTheme.F(9F, FontStyle.Bold);
                    tRow.DefaultCellStyle.ForeColor = BcTheme.Brand;
                }

                _dgv.ClearSelection();
            });
            _suppressSelection = false;
        }

        private void RenderChartAndMinis()
        {
            if (_data == null) return;

            int tabIdx = _tabs.SelectedIndex;
            string kyLabel = SelectedKyLabel;
            var nhanKy = (_data.NhanKy ?? new List<string>()).ToArray();
            string periodNote = SelectedKy == "Nam"
                ? $"Doanh thu (VNĐ) • giai đoạn {_data.Nam - 2} – {_data.Nam}"
                : $"Doanh thu (VNĐ) • năm {_data.Nam}";

            var series = new List<BcSeriesData>();

            if (_focusedItem != null)
            {
                // Đang xem riêng 1 dòng được click từ bảng trái
                _cardRight.Title = $"Chi Tiết Theo {kyLabel}";
                _cardRight.Subtitle = $"Đang xem riêng: {_focusedItem.Ten}";
                _btnShowAll.Visible = true;

                series.Add(new BcSeriesData
                {
                    Name = _focusedItem.Ten,
                    Color = BcGroupedBarChart.Palette[0],
                    Values = PadValues(_focusedItem.GiaTriTheoKy, nhanKy.Length)
                });

                string leftCap = tabIdx == 1 ? "Số lượng đã bán" : "Tổng số đơn";
                _miniLeft.SetData(leftCap, _focusedItem.SoLuong.ToString("N0", Vi));
                _miniRight.SetData("Tổng doanh thu", Money(_focusedItem.TongCong));
            }
            else if (tabIdx == 0)
            {
                // Tab 0: Thu – Chi – Lợi nhuận
                _cardRight.Title = $"Thu – Chi – Lợi Nhuận Theo {kyLabel}";
                _cardRight.Subtitle = "So sánh tổng thu, giá vốn & hao hụt và lợi nhuận gộp";
                _btnShowAll.Visible = false;

                var finColors = new[] { BcGroupedBarChart.Palette[0], BcGroupedBarChart.Palette[1], BcGroupedBarChart.Palette[2] };
                for (int i = 0; i < _displayedRows.Count && i < 3; i++)
                {
                    series.Add(new BcSeriesData
                    {
                        Name = _displayedRows[i].Ten,
                        Color = finColors[i],
                        Values = PadValues(_displayedRows[i].GiaTriTheoKy, nhanKy.Length)
                    });
                }

                _miniLeft.SetData("Tổng đơn hoàn tất", _data.TongDon.ToString("N0", Vi));
                _miniRight.SetData("Lợi nhuận gộp", Money(_data.LoiNhuan));
            }
            else
            {
                // Tab 1, 2, 3: Top 5 của danh sách đang hiển thị
                var top5 = _displayedRows.Take(5).ToList();
                string objLabel = tabIdx == 1 ? "sản phẩm" : tabIdx == 2 ? "nhân viên" : "khách hàng";
                _cardRight.Title = $"Doanh Thu Theo {kyLabel}";
                _cardRight.Subtitle = top5.Count > 0 ? $"Top {top5.Count} {objLabel} doanh thu cao nhất" : "Chưa có dữ liệu";
                _btnShowAll.Visible = false;

                for (int i = 0; i < top5.Count; i++)
                {
                    series.Add(new BcSeriesData
                    {
                        Name = top5[i].Ten,
                        Color = BcGroupedBarChart.Palette[i % BcGroupedBarChart.Palette.Length],
                        Values = PadValues(top5[i].GiaTriTheoKy, nhanKy.Length)
                    });
                }

                int totalQty = top5.Sum(x => x.SoLuong);
                double totalRev = top5.Sum(x => x.TongCong);
                string leftCap = tabIdx == 1 ? "Tổng số lượng (Top 5)" : "Tổng số đơn (Top 5)";
                _miniLeft.SetData(leftCap, totalQty.ToString("N0", Vi));
                _miniRight.SetData($"Doanh thu Top {Math.Max(1, top5.Count)}", Money(totalRev));
            }

            _cardRight.HeaderRightReserve = _btnShowAll.Visible ? _btnShowAll.Width + 12 : 0;
            _cardRight.Invalidate();
            _chart.SetData(nhanKy, series, periodNote);
        }

        private static double[] PadValues(List<double> src, int len)
        {
            var arr = new double[len];
            if (src == null) return arr;
            for (int i = 0; i < Math.Min(len, src.Count); i++) arr[i] = src[i];
            return arr;
        }

        private static string Money(double v) => v.ToString("#,##0", Vi) + "đ";

        // ═════════════════════════════════════════════════════════════════
        //  XUẤT EXCEL / PDF / IN
        // ═════════════════════════════════════════════════════════════════
        private BangDuLieuDto TaoBangXuat()
        {
            if (_data == null) return null;
            var nhanKy = _data.NhanKy ?? new List<string>();
            int tabIdx = _tabs.SelectedIndex;
            string tabName = tabIdx == 0 ? "Tổng thu – Tổng chi"
                : tabIdx == 1 ? "Doanh thu theo sản phẩm"
                : tabIdx == 2 ? "Doanh thu theo nhân viên"
                : "Doanh thu theo khách hàng";

            string sub = SelectedKy == "Nam"
                ? $"Giai đoạn {_data.Nam - 2} – {_data.Nam} • Kỳ: 3 năm gần đây"
                : $"Năm {_data.Nam} • Kỳ: Theo {SelectedKyLabel}";

            var bang = new BangDuLieuDto
            {
                TieuDe = $"{tabName} ({SelectedKyLabel})",
                PhuDe = sub
            };

            bang.Cot.Add(new CotDuLieuDto { TieuDe = tabIdx == 0 ? "Chỉ tiêu" : "Tên", Kieu = KieuCot.Chu });
            if (tabIdx != 0)
                bang.Cot.Add(new CotDuLieuDto { TieuDe = tabIdx == 1 ? "SL bán" : "Số đơn", Kieu = KieuCot.So });
            foreach (var k in nhanKy)
                bang.Cot.Add(new CotDuLieuDto { TieuDe = k, Kieu = KieuCot.So });
            bang.Cot.Add(new CotDuLieuDto { TieuDe = "Tổng cộng", Kieu = KieuCot.So });

            var sumKy = new double[nhanKy.Count];
            int sumSl = 0;
            double sumAll = 0;

            foreach (var r in _displayedRows)
            {
                var row = new List<string> { r.Ten ?? "" };
                if (tabIdx != 0) { row.Add(r.SoLuong.ToString(CultureInfo.InvariantCulture)); sumSl += r.SoLuong; }
                for (int i = 0; i < nhanKy.Count; i++)
                {
                    double v = (r.GiaTriTheoKy != null && i < r.GiaTriTheoKy.Count) ? r.GiaTriTheoKy[i] : 0;
                    row.Add(Math.Round(v, 0).ToString(CultureInfo.InvariantCulture));
                    sumKy[i] += v;
                }
                row.Add(Math.Round(r.TongCong, 0).ToString(CultureInfo.InvariantCulture));
                sumAll += r.TongCong;
                bang.Dong.Add(row);
            }

            if (tabIdx != 0 && _displayedRows.Count > 0)
            {
                var totalRow = new List<string> { "TỔNG CỘNG", sumSl.ToString(CultureInfo.InvariantCulture) };
                foreach (var s in sumKy) totalRow.Add(Math.Round(s, 0).ToString(CultureInfo.InvariantCulture));
                totalRow.Add(Math.Round(sumAll, 0).ToString(CultureInfo.InvariantCulture));
                bang.Dong.Add(totalRow);
            }

            return bang;
        }

        // ── Thẻ mini-KPI nền pastel bo tròn (giống ảnh mẫu) ──────────────
        private sealed class PastelStatBox : Control
        {
            private readonly Color _bg;
            private readonly Color _valColor;
            private string _caption = "";
            private string _value = "0";

            public PastelStatBox(Color bg, Color valColor)
            {
                _bg = bg;
                _valColor = valColor;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Color.White;
            }

            public void SetData(string caption, string value)
            {
                _caption = caption ?? "";
                _value = value ?? "";
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                BcTheme.FillRound(g, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 11f, _bg);
                BcTheme.DrawText(g, _caption, BcTheme.F(8.5F), new Rectangle(14, 10, Width - 28, 18), BcTheme.Text2, TextFormatFlags.EndEllipsis);
                BcTheme.DrawText(g, _value, BcTheme.F(14.5F, FontStyle.Bold), new Rectangle(14, 30, Width - 28, 28), _valColor, TextFormatFlags.EndEllipsis);
            }
        }
    }
}
