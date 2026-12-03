using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Controls.BaoCao;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.BaoCao
{
    /// <summary>
    /// Trang "Báo cáo doanh thu":
    /// Thanh lọc năm tài chính + 4 thẻ KPI tổng quan + 3 tab bố cục chia đôi thống nhất:
    /// 1. Doanh thu theo món ăn (Danh sách món ăn phân trang + Top 5 món doanh thu cao nhất theo quý)
    /// 2. Tài chính theo quý (Bảng tài chính + Biểu đồ đường cong Thu – Chi – Lợi nhuận)
    /// 3. Doanh thu theo nhân viên (Danh sách nhân viên lọc chức vụ + Top 5 nhân viên doanh thu cao nhất)
    /// </summary>
    public class BaoCaoBanHangForm : Form
    {
        private const int TopLimit = 5;
        private const int YearIdx = 4;   // Chỉ số mục "Cả năm" trên nút chuyển của tab Món ăn
        private readonly BaoCaoService _service;

        // Cuộn trang chính
        private Panel _scroll;

        // 1. Thanh lọc năm tài chính
        private BcCard _cardFilter;
        private Label _lblNam;
        private BcSelect _selNam;
        private BcButton _btnRefresh;
        private BcButton _btnExport;
        private Label _lblStatus;

        // 2. 4 thẻ KPI tổng quan
        private BaoCaoKpiTile _kpiThu;
        private BaoCaoKpiTile _kpiChi;
        private BaoCaoKpiTile _kpiLoiNhuan;
        private BaoCaoKpiTile _kpiTop;

        // 3. Thanh tab
        private BcTabBar _tabs;

        // 4. Tab 0 – Doanh thu theo món ăn (chia đôi)
        private Panel _viewDish;
        private BcCard _cardDishLeft;
        private BcPillBadge _badgeDishCount;
        private BcSearchBox _searchDish;
        private BcTable _tblDish;
        private BcPager _pagerDish;

        private BcCard _cardDishRight;
        private BcSegmented _segDishQuarter;
        private BcMiniStat _statDishTop5;
        private BcMiniStat _statDishLeader;
        private BcMiniStat _statDishActive;
        private BcVerticalBarChart _chartDish;

        // 5. Tab 1 – Tài chính theo quý (chia đôi)
        private Panel _viewQuarter;
        private BcCard _cardQLeft;
        private BcTable _tblQuarter;
        private BcMiniStat _statBest;
        private BcMiniStat _statLoss;
        private BcMiniStat _statGrowth;
        private BcCard _cardQRight;
        private BcLegend _legQuarter;
        private BcQuarterChart _chartQuarter;

        // 6. Tab 2 – Doanh thu theo nhân viên (chia đôi)
        private Panel _viewEmp;
        private BcCard _cardEmpLeft;
        private BcPillBadge _badgeEmpCount;
        private BcSearchBox _searchEmp;
        private BcTable _tblEmp;
        private BcPager _pagerEmp;

        private BcCard _cardEmpRight;
        private BcSegmented _segEmpQuarter;
        private BcMiniStat _statEmpTop5;
        private BcMiniStat _statEmpLeader;
        private BcMiniStat _statEmpActive;
        private BcVerticalBarChart _chartEmp;

        // Dữ liệu hiện tại
        private BaoCaoDoanhThuTheoQuyDto _data;
        private bool _loaded;

        public BaoCaoBanHangForm()
        {
            _service = new BaoCaoService();

            Text = "Báo cáo doanh thu | Lẩu Phố";
            Tag = UiStyler.NoStyleTag;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1240, 860);
            MinimumSize = new Size(980, 680);
            BackColor = BcTheme.Bg;
            Font = BcTheme.F(9.5F);

            BuildUI();

            Shown += async (s, e) =>
            {
                InitYears();
                Relayout();
                await LoadDataAsync();
            };
        }

        private void InitYears()
        {
            int y = DateTime.Now.Year;
            _selNam.SetItems(new[] { y.ToString(), (y - 1).ToString(), (y - 2).ToString() }, 0);
        }

        private int SelectedYear
        {
            get
            {
                int y;
                return _selNam?.SelectedItem != null && int.TryParse(_selNam.SelectedItem, out y) ? y : DateTime.Now.Year;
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
            Controls.Add(_scroll);

            // ── 1. Thanh lọc năm ────────────────────────────────────────
            _cardFilter = new BcCard { Height = 60 };
            _lblNam = new Label
            {
                Text = "Năm tài chính",
                AutoSize = true,
                Font = BcTheme.F(10F, FontStyle.Bold),
                ForeColor = BcTheme.Text,
                BackColor = Color.White
            };
            _selNam = new BcSelect { BoldValue = true };
            _selNam.SelectedIndexChanged += async (s, e) =>
            {
                if (_loaded) await LoadDataAsync();
            };
            _btnRefresh = new BcButton("Làm mới");
            _btnRefresh.Click += async (s, e) => await LoadDataAsync();
            _btnExport = new BcButton("Xuất / In ▾");
            ExportActions.GanMenu(_btnExport, TaoBangBaoCao);
            _lblStatus = new Label
            {
                Text = "",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = BcTheme.F(9.25F),
                ForeColor = BcTheme.Muted,
                BackColor = Color.White
            };
            _cardFilter.Controls.AddRange(new Control[] { _lblNam, _selNam, _btnRefresh, _btnExport, _lblStatus });
            _scroll.Controls.Add(_cardFilter);

            // ── 2. 4 thẻ KPI ────────────────────────────────────────────
            _kpiThu = new BaoCaoKpiTile("Tổng doanh thu", "0 đ", "0 đơn hoàn tất", BcTheme.Brand);
            _kpiChi = new BaoCaoKpiTile("Giá vốn & hao hụt", "0 đ", "Hao hụt 0 đ", BcTheme.AmberText);
            _kpiLoiNhuan = new BaoCaoKpiTile("Lợi nhuận gộp", "0 đ", "Biên lãi gộp 0.0%", BcTheme.Green);
            _kpiTop = new BaoCaoKpiTile("Nhân viên xuất sắc", "Chưa có", "Món bán chạy: Chưa có", BcTheme.Muted);
            _scroll.Controls.AddRange(new Control[] { _kpiThu, _kpiChi, _kpiLoiNhuan, _kpiTop });

            // ── 3. Thanh tab ────────────────────────────────────────────
            _tabs = new BcTabBar
            {
                Items = new[] { "Doanh thu theo món ăn", "Tài chính theo quý", "Doanh thu theo nhân viên" }
            };
            _tabs.SelectedIndexChanged += (s, e) => SwitchTab(_tabs.SelectedIndex);
            _scroll.Controls.Add(_tabs);

            // ── 4. Ba vùng nội dung tab ─────────────────────────────────
            BuildTabDishes();
            BuildTabQuarter();
            BuildTabEmployees();

            _scroll.Resize += (s, e) => Relayout();
            SwitchTab(0);
        }

        // ─────────────── Tab 0: Doanh thu theo món ăn ───────────────
        private void BuildTabDishes()
        {
            _viewDish = new Panel { BackColor = BcTheme.Bg };

            // Trái: Danh sách món ăn
            _cardDishLeft = new BcCard
            {
                Title = "Danh sách món ăn",
                Subtitle = "Xếp hạng theo tổng doanh thu năm " + DateTime.Now.Year + " · Đơn vị: VNĐ"
            };
            _badgeDishCount = new BcPillBadge("0 món");
            _searchDish = new BcSearchBox("Tìm tên món, mã món...");
            _searchDish.SearchChanged += (s, e) =>
            {
                _pagerDish.SetState(_pagerDish.Total, 1);
                RenderDishes();
                Relayout();
            };

            _tblDish = new BcTable
            {
                RowHeight = 40,
                HeaderHeight = 36,
                EmptyText = "Không có món ăn phù hợp"
            };

            _pagerDish = new BcPager { Unit = "món", PageSize = 10 };
            _pagerDish.PageChanged += (s, e) => { RenderDishes(); Relayout(); };

            _cardDishLeft.Controls.AddRange(new Control[] { _badgeDishCount, _searchDish, _tblDish, _pagerDish });

            // Phải: Top 5 món doanh thu cao nhất theo quý
            _cardDishRight = new BcCard
            {
                Title = "Top " + TopLimit + " món doanh thu cao nhất",
                Subtitle = "Quý 1 / " + DateTime.Now.Year + " · Đơn vị: VNĐ"
            };
            _segDishQuarter = new BcSegmented("Quý 1", "Quý 2", "Quý 3", "Quý 4", "Cả năm");
            _segDishQuarter.SelectedIndexChanged += (s, e) => RenderDishes();

            _statDishTop5 = new BcMiniStat();
            _statDishLeader = new BcMiniStat();
            _statDishActive = new BcMiniStat();

            _chartDish = new BcVerticalBarChart
            {
                EmptyText = "Chưa phát sinh doanh thu món ăn trong quý này"
            };

            _cardDishRight.Controls.AddRange(new Control[]
            {
                _segDishQuarter, _statDishTop5, _statDishLeader, _statDishActive, _chartDish
            });

            _viewDish.Controls.AddRange(new Control[] { _cardDishLeft, _cardDishRight });
            _scroll.Controls.Add(_viewDish);
        }

        // ─────────────── Tab 1: Tài chính theo quý ───────────────
        private void BuildTabQuarter()
        {
            _viewQuarter = new Panel { BackColor = BcTheme.Bg, Visible = false };

            _cardQLeft = new BcCard
            {
                Title = "Bảng tài chính theo quý",
                Subtitle = "Tổng thu, giá vốn & hao hụt và lợi nhuận năm " + DateTime.Now.Year + " · Đơn vị: VNĐ"
            };
            _tblQuarter = new BcTable { RowHeight = 40, HeaderHeight = 36 };
            _statBest = new BcMiniStat();
            _statLoss = new BcMiniStat();
            _statGrowth = new BcMiniStat();
            _cardQLeft.Controls.AddRange(new Control[] { _tblQuarter, _statBest, _statLoss, _statGrowth });

            _cardQRight = new BcCard
            {
                Title = "Thu – Chi – Lợi nhuận theo quý",
                Subtitle = "Rê chuột vào từng quý để xem chi tiết"
            };
            _legQuarter = new BcLegend();
            _legQuarter.SetItems(
                new[] { "Tổng thu", "Giá vốn", "Lợi nhuận gộp" },
                new[] { BcTheme.Brand, BcTheme.Amber, BcTheme.Green });
            _chartQuarter = new BcQuarterChart();
            _cardQRight.Controls.AddRange(new Control[] { _legQuarter, _chartQuarter });

            _viewQuarter.Controls.AddRange(new Control[] { _cardQLeft, _cardQRight });
            _scroll.Controls.Add(_viewQuarter);
        }

        // ─────────────── Tab 2: Doanh thu theo nhân viên ───────────────
        private void BuildTabEmployees()
        {
            _viewEmp = new Panel { BackColor = BcTheme.Bg, Visible = false };

            // Trái: Danh sách nhân viên
            _cardEmpLeft = new BcCard
            {
                Title = "Danh sách nhân viên",
                Subtitle = "Xếp hạng theo tổng doanh thu năm " + DateTime.Now.Year + " · Đơn vị: VNĐ"
            };
            _badgeEmpCount = new BcPillBadge("0 nhân viên");
            _searchEmp = new BcSearchBox("Tìm tên nhân viên, mã NV, chức vụ...");
            _searchEmp.SearchChanged += (s, e) =>
            {
                _pagerEmp.SetState(_pagerEmp.Total, 1);
                RenderEmployees();
                Relayout();
            };

            _tblEmp = new BcTable
            {
                RowHeight = 40,
                HeaderHeight = 36,
                EmptyText = "Không có nhân viên phù hợp"
            };

            _pagerEmp = new BcPager { Unit = "nhân viên", PageSize = 10 };
            _pagerEmp.PageChanged += (s, e) => { RenderEmployees(); Relayout(); };

            _cardEmpLeft.Controls.AddRange(new Control[] { _badgeEmpCount, _searchEmp, _tblEmp, _pagerEmp });

            // Phải: Top 5 nhân viên doanh thu cao nhất theo quý
            _cardEmpRight = new BcCard
            {
                Title = "Top " + TopLimit + " nhân viên doanh thu cao nhất",
                Subtitle = "Quý 1 / " + DateTime.Now.Year + " · Đơn vị: VNĐ"
            };
            _segEmpQuarter = new BcSegmented("Quý 1", "Quý 2", "Quý 3", "Quý 4", "Cả năm");
            _segEmpQuarter.SelectedIndexChanged += (s, e) => RenderEmployees();

            _statEmpTop5 = new BcMiniStat();
            _statEmpLeader = new BcMiniStat();
            _statEmpActive = new BcMiniStat();

            _chartEmp = new BcVerticalBarChart
            {
                EmptyText = "Chưa phát sinh doanh thu nhân viên trong quý này"
            };

            _cardEmpRight.Controls.AddRange(new Control[]
            {
                _segEmpQuarter, _statEmpTop5, _statEmpLeader, _statEmpActive, _chartEmp
            });

            _viewEmp.Controls.AddRange(new Control[] { _cardEmpLeft, _cardEmpRight });
            _scroll.Controls.Add(_viewEmp);
        }

        private void SwitchTab(int index)
        {
            _viewDish.Visible = index == 0;
            _viewQuarter.Visible = index == 1;
            _viewEmp.Visible = index == 2;
            Relayout();
        }

        // ═════════════════════════════════════════════════════════════════
        //  BỐ CỤC RESPONSIVE (THEO KÍCH THƯỚC KHUNG NHÌN)
        // ═════════════════════════════════════════════════════════════════
        private void Relayout()
        {
            if (_scroll == null || _cardFilter == null || _viewDish == null || _viewQuarter == null || _viewEmp == null || _scroll.ClientSize.Width <= 0)
                return;

            const int padX = 18;
            const int gap = 14;
            int sx = _scroll.HorizontalScroll.Value;
            int sy = _scroll.VerticalScroll.Value;
            int x0 = padX - sx;
            int y = 8 - sy;
            int w = Math.Max(760, _scroll.ClientSize.Width - padX * 2);

            _scroll.SuspendLayout();

            // 1. Thanh lọc năm
            _cardFilter.SetBounds(x0, y, w, 60);
            _lblNam.Location = new Point(18, (60 - _lblNam.Height) / 2);
            _selNam.Location = new Point(_lblNam.Right + 10, (60 - _selNam.Height) / 2);
            _btnRefresh.Location = new Point(_selNam.Right + 10, (60 - _btnRefresh.Height) / 2);
            _btnExport.Location = new Point(_btnRefresh.Right + 8, (60 - _btnExport.Height) / 2);
            int statusX = _btnExport.Right + 14;
            _lblStatus.SetBounds(statusX, 16, Math.Max(80, w - statusX - 18), 28);
            y += 60 + gap;

            // 2. Hàng 4 KPI (4 cột bằng nhau)
            int kw = (w - gap * 3) / 4;
            var kpis = new[] { _kpiThu, _kpiChi, _kpiLoiNhuan, _kpiTop };
            for (int i = 0; i < 4; i++)
            {
                int cx = x0 + i * (kw + gap);
                int cw = i == 3 ? (x0 + w - cx) : kw;
                kpis[i].SetBounds(cx, y, cw, 104);
            }
            y += 104 + gap;

            // 3. Thanh tab
            _tabs.SetBounds(x0, y, w, 50);
            y += 50 + gap;

            // 4. Nội dung từng tab
            if (_viewDish.Visible)
                LayoutTabDishes(x0, y, w, gap);
            else if (_viewQuarter.Visible)
                LayoutTabQuarter(x0, y, w, gap);
            else if (_viewEmp.Visible)
                LayoutTabEmployees(x0, y, w, gap);

            _scroll.ResumeLayout(true);
        }

        private void LayoutTabDishes(int x0, int y, int w, int gap)
        {
            LayoutSplitTop5Tab(
                _viewDish, x0, y, w, gap,
                _cardDishLeft, _badgeDishCount, _searchDish, _tblDish, _pagerDish,
                _cardDishRight, _segDishQuarter, _statDishTop5, _statDishLeader, _statDishActive, _chartDish);
        }

        private void LayoutTabQuarter(int x0, int y, int w, int gap)
        {
            int half = (w - gap) / 2;
            int rightW = w - half - gap;
            const int p = 20;

            _tblQuarter.Location = new Point(p, 70);
            _tblQuarter.Width = half - p * 2;

            int miniY = _tblQuarter.Bottom + 14;
            int mw = (_tblQuarter.Width - 20) / 3;
            _statBest.SetBounds(p, miniY, mw, 62);
            _statLoss.SetBounds(p + mw + 10, miniY, mw, 62);
            _statGrowth.SetBounds(p + (mw + 10) * 2, miniY, _tblQuarter.Width - (mw + 10) * 2, 62);

            int cardH = Math.Max(430, _statBest.Bottom + 18);
            _cardQLeft.SetBounds(0, 0, half, cardH);
            _cardQRight.SetBounds(half + gap, 0, rightW, cardH);

            int titleW = BcTheme.Measure(_cardQRight.Title, BcTheme.F(12F, FontStyle.Bold));
            bool legendOnTop = (rightW - p * 2 - _legQuarter.Width - 14) >= titleW;
            if (legendOnTop)
            {
                _cardQRight.HeaderRightReserve = _legQuarter.Width + 12;
                _legQuarter.Location = new Point(rightW - p - _legQuarter.Width, 18);
                _chartQuarter.SetBounds(p, 70, rightW - p * 2, cardH - 70 - 16);
            }
            else
            {
                _cardQRight.HeaderRightReserve = 0;
                _legQuarter.Location = new Point(p, 64);
                _chartQuarter.SetBounds(p, 88, rightW - p * 2, cardH - 88 - 16);
            }

            _viewQuarter.SetBounds(x0, y, w, cardH + 20);
        }

        private void LayoutTabEmployees(int x0, int y, int w, int gap)
        {
            LayoutSplitTop5Tab(
                _viewEmp, x0, y, w, gap,
                _cardEmpLeft, _badgeEmpCount, _searchEmp, _tblEmp, _pagerEmp,
                _cardEmpRight, _segEmpQuarter, _statEmpTop5, _statEmpLeader, _statEmpActive, _chartEmp);
        }

        /// <summary>Bố cục chia đôi cân đối 50/50 dùng chung cho tab Món ăn & Nhân viên.</summary>
        private static void LayoutSplitTop5Tab(
            Panel container, int x0, int y, int w, int gap,
            BcCard leftCard, BcPillBadge badge, BcSearchBox search, BcTable table, BcPager pager,
            BcCard rightCard, BcSegmented seg, BcMiniStat s1, BcMiniStat s2, BcMiniStat s3, BcVerticalBarChart chart)
        {
            const int p = 20;
            int leftW = (w - gap) / 2;
            int rightW = w - leftW - gap;
            int leftInner = leftW - p * 2;

            // Thẻ trái: Danh sách + tìm kiếm + bảng + phân trang
            leftCard.HeaderRightReserve = badge.Width + 12;
            badge.Location = new Point(leftW - p - badge.Width, 18);
            search.SetBounds(p, 70, leftInner, 36);
            table.Location = new Point(p, 118);
            table.Width = leftInner;

            int cardH = Math.Max(540, table.Bottom + 4 + 46 + 14);
            int pagerY = Math.Max(table.Bottom + 4, cardH - 46 - 14);
            pager.SetBounds(p, pagerY, leftInner, 46);

            leftCard.SetBounds(0, 0, leftW, cardH);
            rightCard.SetBounds(leftW + gap, 0, rightW, cardH);

            // Thẻ phải: Top 5 theo quý
            int iw = rightW - p * 2;
            int titleW = BcTheme.Measure(rightCard.Title, BcTheme.F(12F, FontStyle.Bold));
            bool segOnTop = (iw - seg.Width - 12) >= titleW;
            int miniY;

            if (segOnTop)
            {
                rightCard.HeaderRightReserve = seg.Width + 12;
                seg.Location = new Point(rightW - p - seg.Width, 16);
                miniY = 70;
            }
            else
            {
                rightCard.HeaderRightReserve = 0;
                seg.Location = new Point(p, 66);
                miniY = 112;
            }

            const int mGap = 10;
            int mw = (iw - mGap * 2) / 3;
            s1.SetBounds(p, miniY, mw, 62);
            s2.SetBounds(p + mw + mGap, miniY, mw, 62);
            s3.SetBounds(p + (mw + mGap) * 2, miniY, iw - (mw + mGap) * 2, 62);

            int chartTop = miniY + 62 + 16;
            int chartH = Math.Max(240, cardH - chartTop - 16);
            chart.SetBounds(p, chartTop, iw, chartH);

            container.SetBounds(x0, y, w, cardH + 20);
        }

        // ═════════════════════════════════════════════════════════════════
        //  TẢI DỮ LIỆU TỪ API
        // ═════════════════════════════════════════════════════════════════
        private async Task LoadDataAsync()
        {
            int year = SelectedYear;
            _lblStatus.Text = "Đang tổng hợp dữ liệu năm " + year + "...";
            _btnRefresh.Enabled = false;

            try
            {
                var data = await _service.GetBaoCaoDoanhThuTheoQuyAsync(year);
                if (data != null)
                {
                    _data = data;
                    _loaded = true;

                    // Đồng bộ danh sách năm từ CSDL
                    if (data.DanhSachNam != null && data.DanhSachNam.Count > 0)
                    {
                        var years = _selNam.Items
                            .Concat(data.DanhSachNam.Select(n => n.ToString()))
                            .Distinct()
                            .OrderByDescending(s => s)
                            .ToList();
                        int idx = Math.Max(0, years.IndexOf(year.ToString()));
                        _selNam.SetItems(years, idx);
                    }

                    // Chọn quý mặc định có doanh thu cao nhất cho biểu đồ Top 5 món ăn & nhân viên
                    int defaultQ = PickDefaultQuarterIndex(data);
                    if (_segDishQuarter.SelectedIndex != YearIdx)
                        _segDishQuarter.SetSelectedIndexSilent(defaultQ);
                    if (_segEmpQuarter.SelectedIndex != YearIdx)
                        _segEmpQuarter.SetSelectedIndexSilent(defaultQ);

                    RenderAll();
                    _lblStatus.Text = "Dữ liệu năm " + year + " cập nhật lúc " + DateTime.Now.ToString("HH:mm:ss");
                }
                else
                {
                    _lblStatus.Text = "Không thể kết nối hoặc chưa có dữ liệu năm " + year;
                }
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "Lỗi tải dữ liệu: " + ex.Message;
            }
            finally
            {
                _btnRefresh.Enabled = true;
                Relayout();
            }
        }

        private static int PickDefaultQuarterIndex(BaoCaoDoanhThuTheoQuyDto data)
        {
            if (data?.BangMonAn == null || data.BangMonAn.Count == 0) return 0;
            double[] qSums =
            {
                data.BangMonAn.Sum(m => m.Quy1),
                data.BangMonAn.Sum(m => m.Quy2),
                data.BangMonAn.Sum(m => m.Quy3),
                data.BangMonAn.Sum(m => m.Quy4)
            };
            double max = qSums.Max();
            return max > 0 ? Array.IndexOf(qSums, max) : 0;
        }

        /// <summary>Báo cáo năm đang xem dạng bảng (tài chính theo quý, nhân viên, món ăn) để xuất / in.</summary>
        private BangDuLieuDto TaoBangBaoCao()
        {
            if (_data == null) return null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            int nam = _data.Nam > 0 ? _data.Nam : SelectedYear;
            var bang = new BangDuLieuDto
            {
                TieuDe = "Báo cáo doanh thu năm " + nam,
                PhuDe = "Đơn vị: VNĐ · Tổng doanh thu " + _data.TongThuNam.ToString("#,##0") + " · Giá vốn & hao hụt " + _data.TongChiNam.ToString("#,##0")
                        + " · Lợi nhuận gộp " + _data.LoiNhuanNam.ToString("#,##0") + " · " + _data.TongDonNam + " đơn hoàn tất",
                GhiChuCuoi = "Nhân viên xuất sắc: " + (string.IsNullOrWhiteSpace(_data.NhanVienXuatSac) ? "Chưa có" : BcTheme.Clean(_data.NhanVienXuatSac))
                             + "   ·   Món bán chạy nhất: " + (string.IsNullOrWhiteSpace(_data.MonBanChayNhat) ? "Chưa có" : BcTheme.Clean(_data.MonBanChayNhat))
            };
            bang.Cot.Add(new CotDuLieuDto { TieuDe = "Nhóm", Kieu = KieuCot.Chu });
            bang.Cot.Add(new CotDuLieuDto { TieuDe = "Chỉ tiêu", Kieu = KieuCot.Chu });
            foreach (var q in new[] { "Quý 1", "Quý 2", "Quý 3", "Quý 4", "Cả năm" })
                bang.Cot.Add(new CotDuLieuDto { TieuDe = q, Kieu = KieuCot.So });

            Func<double, string> s = v => v.ToString("R", inv);
            Action<string, string, double, double, double, double, double?> them = (nhom, ten, q1, q2, q3, q4, ca) =>
                bang.Dong.Add(new List<string> { nhom, ten, s(q1), s(q2), s(q3), s(q4), ca.HasValue ? s(ca.Value) : null });

            foreach (var r in _data.BangTaiChinhQuy ?? new List<DongTaiChinhQuyDto>())
            {
                // Dòng tỷ lệ (%) không cộng dồn theo năm
                bool tyLe = (r.ChiTieu ?? "").IndexOf("tỷ lệ", StringComparison.OrdinalIgnoreCase) >= 0 || (r.ChiTieu ?? "").Contains("%");
                them("Tài chính", BcTheme.Clean(r.ChiTieu), r.Quy1, r.Quy2, r.Quy3, r.Quy4, tyLe ? (double?)null : r.Quy1 + r.Quy2 + r.Quy3 + r.Quy4);
            }
            foreach (var r in _data.BangNhanVien ?? new List<DongNhanVienQuyDto>())
                them("Doanh thu nhân viên", BcTheme.Clean(r.TenNhanVien) + (string.IsNullOrWhiteSpace(r.ChucVu) ? "" : " (" + r.ChucVu + ")"),
                    r.Quy1, r.Quy2, r.Quy3, r.Quy4, r.TongNam);
            foreach (var r in (_data.BangMonAn ?? new List<DongMonAnDoanhThuDto>()).OrderByDescending(m => m.TongDoanhThu))
                them("Doanh thu món ăn", BcTheme.Clean(r.TenMon) + (string.IsNullOrWhiteSpace(r.DanhMuc) ? "" : " – " + r.DanhMuc),
                    r.Quy1, r.Quy2, r.Quy3, r.Quy4, r.TongDoanhThu);
            return bang;
        }

        private void RenderAll()
        {
            if (_data == null) return;

            // 1. 4 thẻ KPI
            _kpiThu.SetValue(
                BcTheme.Money(_data.TongThuNam),
                _data.TongDonNam + " đơn hoàn tất",
                BcTheme.Text,
                BcTheme.Brand);

            _kpiChi.SetValue(
                BcTheme.Money(_data.TongChiNam),
                "Hao hụt " + BcTheme.Money(_data.TongHaoHutNam),
                BcTheme.Text,
                BcTheme.AmberText);

            Color lnColor = _data.LoiNhuanNam >= 0 ? BcTheme.Green : BcTheme.Red;
            string bienLai = _data.TyLeLoiNhuanNam >= 0
                ? "Biên lãi gộp " + BcTheme.Pct(_data.TyLeLoiNhuanNam)
                : "Biên lãi gộp " + BcTheme.Minus + BcTheme.Pct(Math.Abs(_data.TyLeLoiNhuanNam));
            _kpiLoiNhuan.SetValue(BcTheme.Money(_data.LoiNhuanNam), bienLai, lnColor, lnColor);

            string topNv = string.IsNullOrWhiteSpace(_data.NhanVienXuatSac) ? "Chưa có" : BcTheme.Clean(_data.NhanVienXuatSac);
            string topMon = string.IsNullOrWhiteSpace(_data.MonBanChayNhat) ? "Chưa có" : BcTheme.Clean(_data.MonBanChayNhat);
            _kpiTop.SetValue(topNv, "Món bán chạy: " + topMon, BcTheme.Text, BcTheme.Muted);

            // 2. Render 3 tab
            RenderDishes();
            RenderQuarter();
            RenderEmployees();
        }

        // ═════════════════════════════════════════════════════════════════
        //  RENDER TAB 0 – DOANH THU THEO MÓN ĂN (DANH SÁCH + TOP 5 THEO QUÝ)
        // ═════════════════════════════════════════════════════════════════
        private static double DishQuarterRevenue(DongMonAnDoanhThuDto m, int quarterIdx)
        {
            switch (quarterIdx)
            {
                case 0: return m.Quy1;
                case 1: return m.Quy2;
                case 2: return m.Quy3;
                case 3: return m.Quy4;
                default: return m.TongDoanhThu;   // YearIdx: cả năm
            }
        }

        private static int DishQuarterQty(DongMonAnDoanhThuDto m, int quarterIdx)
        {
            switch (quarterIdx)
            {
                case 0: return m.SoLuongQ1;
                case 1: return m.SoLuongQ2;
                case 2: return m.SoLuongQ3;
                case 3: return m.SoLuongQ4;
                default: return m.SoLuongNam;     // YearIdx: cả năm
            }
        }

        /// <summary>Quý có doanh thu cao nhất của một món (-1 nếu chưa có doanh thu).</summary>
        private static int DishBestQuarter(DongMonAnDoanhThuDto m)
        {
            int best = -1;
            double max = 0;
            for (int q = 0; q < 4; q++)
            {
                double v = DishQuarterRevenue(m, q);
                if (v > max) { max = v; best = q; }
            }
            return best;
        }

        private void RenderDishes()
        {
            if (_data?.BangMonAn == null) return;
            int year = _data.Nam > 0 ? _data.Nam : SelectedYear;
            int qIdx = _segDishQuarter.SelectedIndex; // 0..3 -> Quý 1..4, 4 -> Cả năm
            bool isYear = qIdx == YearIdx;
            string qName = isYear ? "Cả năm" : BcTheme.QuarterNames[qIdx];

            // --- Phần trái: Danh sách món ăn xếp hạng theo tổng doanh thu năm ---
            _cardDishLeft.Subtitle = "Xếp hạng theo tổng doanh thu năm " + year + " · Rê chuột ô quý để xem chi tiết";

            var orderedAll = _data.BangMonAn
                .OrderByDescending(m => m.TongDoanhThu)
                .ThenByDescending(m => m.SoLuongNam)
                .ThenBy(m => m.MaMon)
                .ToList();

            var rankMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < orderedAll.Count; i++)
                if (!string.IsNullOrEmpty(orderedAll[i].MaMon) && !rankMap.ContainsKey(orderedAll[i].MaMon))
                    rankMap[orderedAll[i].MaMon] = i + 1;

            string query = (_searchDish.Value ?? "").Trim();
            var filtered = string.IsNullOrWhiteSpace(query)
                ? orderedAll
                : orderedAll.Where(m => UiStyler.MatchesSearch(query, m.TenMon, m.MaMon, BcTheme.Cap(m.DanhMuc))).ToList();
            _badgeDishCount.BadgeText = filtered.Count + " món";

            _pagerDish.SetState(filtered.Count, _pagerDish.Page);
            var pageItems = filtered
                .Skip((_pagerDish.Page - 1) * _pagerDish.PageSize)
                .Take(_pagerDish.PageSize)
                .ToList();

            // Q1–Q4: số gọn, rê chuột xem số tiền đủ + số phần; cột quý đang chọn ở khung Top 5 có dấu "•"
            var cols = new List<BcColumn>
            {
                new BcColumn("Hạng", false, 0.42f),
                new BcColumn("Tên món", false, 1.6f, true),
                new BcColumn("SL", true, 0.42f)
            };
            for (int q = 0; q < 4; q++)
                cols.Add(new BcColumn((q == qIdx ? "• Q" : "Q") + (q + 1), true, 0.62f));
            cols.Add(new BcColumn(isYear ? "• Tổng năm" : "Tổng năm", true, 1.05f));

            var rows = new List<BcRow>(pageItems.Count);
            for (int i = 0; i < pageItems.Count; i++)
            {
                var m = pageItems[i];
                int rank = (!string.IsNullOrEmpty(m.MaMon) && rankMap.ContainsKey(m.MaMon))
                    ? rankMap[m.MaMon]
                    : (_pagerDish.Page - 1) * _pagerDish.PageSize + i + 1;

                var nameCell = BcCell.T(BcTheme.Clean(m.TenMon), null, true);
                nameCell.Sub = m.MaMon;   // mã món nhỏ dưới tên (thay cho cột Mã món)

                var cells = new List<BcCell>
                {
                    BcCell.Rank(rank),
                    nameCell,
                    BcCell.T(m.SoLuongNam.ToString(BcTheme.Num), m.SoLuongNam == 0 ? BcTheme.Zero : BcTheme.Text2)
                };
                for (int q = 0; q < 4; q++)
                {
                    var qc = BcCell.Q(DishQuarterRevenue(m, q), DishQuarterQty(m, q), BcTheme.QuarterNames[q]);
                    if (q == qIdx && !qc.Fore.HasValue) qc.Fore = BcTheme.Brand;   // nhấn quý đang chọn
                    cells.Add(qc);
                }
                cells.Add(BcCell.M(m.TongDoanhThu, true));

                rows.Add(new BcRow { Cells = cells.ToArray() });
            }
            _tblDish.SetData(cols, rows);

            // --- Phần phải: Top 5 món doanh thu cao nhất trong quý đang chọn ---
            _cardDishRight.Title = "Top " + TopLimit + " món doanh thu cao nhất";
            _cardDishRight.Subtitle = (isYear ? "Cả năm " + year : qName + " / " + year) + " · Đơn vị: VNĐ";
            _chartDish.EmptyText = isYear
                ? "Chưa phát sinh doanh thu món ăn trong năm này"
                : "Chưa phát sinh doanh thu món ăn trong quý này";

            var activeInQuarter = orderedAll
                .Where(m => DishQuarterRevenue(m, qIdx) > 0)
                .OrderByDescending(m => DishQuarterRevenue(m, qIdx))
                .ThenByDescending(m => DishQuarterQty(m, qIdx))
                .ThenBy(m => m.MaMon)
                .ToList();

            var top5 = activeInQuarter.Take(TopLimit).ToList();
            double quarterTotal = activeInQuarter.Sum(m => DishQuarterRevenue(m, qIdx));
            double top5Total = top5.Sum(m => DishQuarterRevenue(m, qIdx));
            var leader = top5.FirstOrDefault();

            _statDishTop5.SetValue("Tổng doanh thu top " + TopLimit, BcTheme.Money(top5Total));
            _statDishLeader.SetValue("Món dẫn đầu", leader != null ? BcTheme.Clean(leader.TenMon) : "Chưa có");
            _statDishActive.SetValue("Món có doanh thu", activeInQuarter.Count + " món");

            var chartItems = top5.Select(m =>
            {
                double qRev = DishQuarterRevenue(m, qIdx);
                int qQty = DishQuarterQty(m, qIdx);
                double share = quarterTotal > 0 ? qRev / quarterTotal * 100 : 0;
                string name = BcTheme.Clean(m.TenMon);
                if (isYear)
                {
                    int bq = DishBestQuarter(m);
                    return new BcColumnItem
                    {
                        Name = name,
                        Code = m.MaMon,
                        Value = qRev,
                        TooltipTitle = name + " (" + m.MaMon + ")",
                        TooltipLabels = new[] { "Doanh thu năm " + year, "Số lượng năm", "Tỷ trọng năm", "Quý cao nhất" },
                        TooltipValues = new[]
                        {
                            BcTheme.Money(qRev), qQty + " phần", BcTheme.Pct(share),
                            bq >= 0 ? BcTheme.QuarterNames[bq] + " – " + BcTheme.Money(DishQuarterRevenue(m, bq)) : "Chưa có"
                        }
                    };
                }
                return new BcColumnItem
                {
                    Name = name,
                    Code = m.MaMon,
                    Value = qRev,
                    TooltipTitle = name + " (" + m.MaMon + ")",
                    TooltipLabels = new[] { "Doanh thu " + qName, "Số lượng " + qName, "Tỷ trọng " + qName, "Tổng năm " + year },
                    TooltipValues = new[] { BcTheme.Money(qRev), qQty + " phần", BcTheme.Pct(share), BcTheme.Money(m.TongDoanhThu) }
                };
            }).ToList();

            _chartDish.SetItems(chartItems);
        }

        // ═════════════════════════════════════════════════════════════════
        //  RENDER TAB 1 – TÀI CHÍNH THEO QUÝ
        // ═════════════════════════════════════════════════════════════════
        private void RenderQuarter()
        {
            if (_data == null) return;
            int year = _data.Nam > 0 ? _data.Nam : SelectedYear;
            _cardQLeft.Subtitle = "Tổng thu, giá vốn & hao hụt và lợi nhuận năm " + year + " · Đơn vị: VNĐ";

            var thuRow = _data.BangTaiChinhQuy?.FirstOrDefault(r => r.ChiTieu != null && r.ChiTieu.IndexOf("thu", StringComparison.OrdinalIgnoreCase) >= 0)
                         ?? (_data.BangTaiChinhQuy != null && _data.BangTaiChinhQuy.Count > 0 ? _data.BangTaiChinhQuy[0] : new DongTaiChinhQuyDto());
            var chiRow = _data.BangTaiChinhQuy?.FirstOrDefault(r => r.ChiTieu != null &&
                             (r.ChiTieu.IndexOf("giá vốn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              r.ChiTieu.IndexOf("chi", StringComparison.OrdinalIgnoreCase) >= 0))
                         ?? (_data.BangTaiChinhQuy != null && _data.BangTaiChinhQuy.Count > 1 ? _data.BangTaiChinhQuy[1] : new DongTaiChinhQuyDto());

            double[] thu = { thuRow.Quy1, thuRow.Quy2, thuRow.Quy3, thuRow.Quy4 };
            double[] chi = { chiRow.Quy1, chiRow.Quy2, chiRow.Quy3, chiRow.Quy4 };
            double[] ln = new double[4];
            for (int i = 0; i < 4; i++) ln[i] = thu[i] - chi[i];

            var cols = new List<BcColumn>
            {
                new BcColumn("Kỳ", false, 1.0f),
                new BcColumn("Tổng thu", true, 1.3f),
                new BcColumn("Giá vốn", true, 1.3f),
                new BcColumn("Lợi nhuận gộp", true, 1.35f),
                new BcColumn("Biên LN", true, 0.9f)
            };

            var rows = new List<BcRow>();
            for (int i = 0; i < 4; i++)
            {
                bool pos = ln[i] >= 0;
                Color c = pos ? BcTheme.Green : BcTheme.Red;
                string marginStr = thu[i] > 0
                    ? (pos ? "" : BcTheme.Minus) + BcTheme.Pct(Math.Abs(ln[i] / thu[i] * 100))
                    : (ln[i] < 0 ? BcTheme.Minus + "100.0%" : "0.0%");

                rows.Add(new BcRow
                {
                    Cells = new[]
                    {
                        BcCell.T(BcTheme.QuarterNames[i], null, true),
                        BcCell.M(thu[i]),
                        BcCell.M(chi[i]),
                        new BcCell { Text = BcTheme.SignedMoney(ln[i]), Fore = c, Bold = true, IsMoney = true },
                        BcCell.T(marginStr, c, true)
                    }
                });
            }

            double totThu = _data.TongThuNam > 0 ? _data.TongThuNam : thu.Sum();
            double totChi = _data.TongChiNam > 0 ? _data.TongChiNam : chi.Sum();
            double totLn = totThu - totChi;
            bool totPos = totLn >= 0;
            Color totColor = totPos ? BcTheme.Green : BcTheme.Red;
            string totMargin = totThu > 0
                ? (totPos ? "" : BcTheme.Minus) + BcTheme.Pct(Math.Abs(totLn / totThu * 100))
                : "0.0%";

            rows.Add(new BcRow
            {
                Total = true,
                Cells = new[]
                {
                    BcCell.T("Cả năm", null, true),
                    BcCell.M(totThu, true),
                    BcCell.M(totChi, true),
                    new BcCell { Text = BcTheme.SignedMoney(totLn), Fore = totColor, Bold = true, IsMoney = true },
                    BcCell.T(totMargin, totColor, true)
                }
            });

            _tblQuarter.SetData(cols, rows);
            _chartQuarter.SetData(thu, chi, ln, year);

            // 3 ô tóm tắt dưới bảng
            double maxThu = thu.Max();
            int bestIdx = maxThu > 0 ? Array.IndexOf(thu, maxThu) : -1;
            _statBest.SetValue("Quý cao nhất", bestIdx >= 0 ? BcTheme.QuarterNames[bestIdx] : "Chưa có");

            var lossQuarters = Enumerable.Range(0, 4).Where(i => ln[i] < 0).Select(i => BcTheme.QuarterNames[i]).ToList();
            if (lossQuarters.Count > 0)
                _statLoss.SetValue("Quý lỗ", string.Join(", ", lossQuarters), BcTheme.Red);
            else
                _statLoss.SetValue("Quý lỗ", "Không có", BcTheme.Green);

            int curQ = 2;
            for (int i = 3; i >= 1; i--)
            {
                if (thu[i] > 0 && thu[i - 1] > 0)
                {
                    if (i == 3 && year == DateTime.Now.Year && thu[3] < thu[2] * 0.5 && thu[1] > 0)
                        curQ = 2;
                    else
                        curQ = i;
                    break;
                }
            }
            string growthLabel = "Tăng trưởng Q" + (curQ + 1) + " so Q" + curQ;
            if (thu[curQ - 1] > 0)
            {
                double g = (thu[curQ] - thu[curQ - 1]) / thu[curQ - 1] * 100;
                _statGrowth.SetValue(growthLabel, BcTheme.SignedPct(g), g >= 0 ? BcTheme.Green : BcTheme.Red);
            }
            else
            {
                _statGrowth.SetValue(growthLabel, "0.0%", BcTheme.Muted);
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  RENDER TAB 2 – DOANH THU THEO NHÂN VIÊN (DANH SÁCH + TOP 5)
        // ═════════════════════════════════════════════════════════════════
        private static void RoleBadgeColors(string role, out Color back, out Color fore)
        {
            if (string.Equals(role, "Bán hàng", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Vận hành", StringComparison.OrdinalIgnoreCase))
            {
                back = BcTheme.BrandSoft;
                fore = BcTheme.Brand;
            }
            else if (string.Equals(role, "Sale", StringComparison.OrdinalIgnoreCase))
            {
                back = BcTheme.AmberSoft;
                fore = BcTheme.AmberText;
            }
            else
            {
                back = BcTheme.TagBg;
                fore = BcTheme.Text2;
            }
        }

        private static double EmpQuarterRevenue(DongNhanVienQuyDto nv, int quarterIdx)
        {
            switch (quarterIdx)
            {
                case 0: return nv.Quy1;
                case 1: return nv.Quy2;
                case 2: return nv.Quy3;
                case 3: return nv.Quy4;
                default: return nv.TongNam;   // YearIdx: cả năm
            }
        }

        /// <summary>Quý có doanh thu cao nhất của một nhân viên (-1 nếu chưa có doanh thu).</summary>
        private static int EmpBestQuarter(DongNhanVienQuyDto nv)
        {
            int best = -1;
            double max = 0;
            for (int q = 0; q < 4; q++)
            {
                double v = EmpQuarterRevenue(nv, q);
                if (v > max) { max = v; best = q; }
            }
            return best;
        }

        private void RenderEmployees()
        {
            if (_data?.BangNhanVien == null) return;
            int year = _data.Nam > 0 ? _data.Nam : SelectedYear;
            int qIdx = _segEmpQuarter.SelectedIndex; // 0..3 -> Quý 1..4, 4 -> Cả năm
            bool isYear = qIdx == YearIdx;
            string qName = isYear ? "Cả năm" : BcTheme.QuarterNames[qIdx];

            // --- Phần trái: Danh sách nhân viên ---
            _cardEmpLeft.Subtitle = "Xếp hạng theo tổng doanh thu năm " + year + " · Đơn vị: VNĐ";

            var orderedAll = _data.BangNhanVien
                .OrderByDescending(x => x.TongNam)
                .ThenBy(x => x.MaNhanVien)
                .ToList();

            var rankMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < orderedAll.Count; i++)
                if (!string.IsNullOrEmpty(orderedAll[i].MaNhanVien) && !rankMap.ContainsKey(orderedAll[i].MaNhanVien))
                    rankMap[orderedAll[i].MaNhanVien] = i + 1;

            string query = (_searchEmp.Value ?? "").Trim();
            var filtered = string.IsNullOrWhiteSpace(query)
                ? orderedAll
                : orderedAll.Where(nv => UiStyler.MatchesSearch(query, nv.MaNhanVien, nv.TenNhanVien, BcTheme.Cap(nv.ChucVu))).ToList();
            _badgeEmpCount.BadgeText = filtered.Count + " nhân viên";

            _pagerEmp.SetState(filtered.Count, _pagerEmp.Page);
            var pageItems = filtered
                .Skip((_pagerEmp.Page - 1) * _pagerEmp.PageSize)
                .Take(_pagerEmp.PageSize)
                .ToList();

            var cols = new List<BcColumn>
            {
                new BcColumn("Hạng", false, 0.45f),
                new BcColumn("Mã NV", false, 0.68f),
                new BcColumn("Họ tên", false, 1.65f, true),
                new BcColumn("Chức vụ", false, 0.95f, true),
                new BcColumn(isYear ? "• Tổng năm" : "Tổng năm", true, 1.25f)
            };

            var rows = new List<BcRow>(pageItems.Count);
            for (int i = 0; i < pageItems.Count; i++)
            {
                var nv = pageItems[i];
                int rank = (!string.IsNullOrEmpty(nv.MaNhanVien) && rankMap.ContainsKey(nv.MaNhanVien))
                    ? rankMap[nv.MaNhanVien]
                    : (_pagerEmp.Page - 1) * _pagerEmp.PageSize + i + 1;
                string role = BcTheme.Cap(nv.ChucVu);
                Color tagBack, tagFore;
                RoleBadgeColors(role, out tagBack, out tagFore);

                rows.Add(new BcRow
                {
                    Cells = new[]
                    {
                        BcCell.Rank(rank),
                        BcCell.T(nv.MaNhanVien, BcTheme.Text2),
                        BcCell.T(BcTheme.Clean(nv.TenNhanVien), null, true),
                        BcCell.Tag(role, tagBack, tagFore),
                        BcCell.M(nv.TongNam, true)
                    }
                });
            }
            _tblEmp.SetData(cols, rows);

            // --- Phần phải: Top 5 nhân viên doanh thu cao nhất trong quý đang chọn ---
            _cardEmpRight.Title = "Top " + TopLimit + " nhân viên doanh thu cao nhất";
            _cardEmpRight.Subtitle = (isYear ? "Cả năm " + year : qName + " / " + year) + " · Đơn vị: VNĐ";
            _chartEmp.EmptyText = isYear
                ? "Chưa phát sinh doanh thu nhân viên trong năm này"
                : "Chưa phát sinh doanh thu nhân viên trong quý này";

            var activeInQuarter = orderedAll
                .Where(nv => EmpQuarterRevenue(nv, qIdx) > 0)
                .OrderByDescending(nv => EmpQuarterRevenue(nv, qIdx))
                .ThenByDescending(nv => nv.TongNam)
                .ThenBy(nv => nv.MaNhanVien)
                .ToList();

            var top5 = activeInQuarter.Take(TopLimit).ToList();
            double quarterTotal = activeInQuarter.Sum(nv => EmpQuarterRevenue(nv, qIdx));
            double top5Total = top5.Sum(nv => EmpQuarterRevenue(nv, qIdx));
            var leader = top5.FirstOrDefault();

            _statEmpTop5.SetValue("Tổng doanh thu top " + TopLimit, BcTheme.Money(top5Total));
            _statEmpLeader.SetValue("Nhân viên dẫn đầu", leader != null ? BcTheme.Clean(leader.TenNhanVien) : "Chưa có");
            _statEmpActive.SetValue("NV có doanh thu", activeInQuarter.Count + " nhân viên");

            var chartItems = top5.Select(nv =>
            {
                double qRev = EmpQuarterRevenue(nv, qIdx);
                double share = quarterTotal > 0 ? qRev / quarterTotal * 100 : 0;
                string name = BcTheme.Clean(nv.TenNhanVien);
                if (isYear)
                {
                    int bq = EmpBestQuarter(nv);
                    return new BcColumnItem
                    {
                        Name = name,
                        Code = nv.MaNhanVien,
                        Value = qRev,
                        TooltipTitle = name + " (" + nv.MaNhanVien + ")",
                        TooltipLabels = new[] { "Doanh thu năm " + year, "Chức vụ", "Tỷ trọng năm", "Quý cao nhất" },
                        TooltipValues = new[]
                        {
                            BcTheme.Money(qRev), BcTheme.Cap(nv.ChucVu), BcTheme.Pct(share),
                            bq >= 0 ? BcTheme.QuarterNames[bq] + " – " + BcTheme.Money(EmpQuarterRevenue(nv, bq)) : "Chưa có"
                        }
                    };
                }
                return new BcColumnItem
                {
                    Name = name,
                    Code = nv.MaNhanVien,
                    Value = qRev,
                    TooltipTitle = name + " (" + nv.MaNhanVien + ")",
                    TooltipLabels = new[] { "Doanh thu " + qName, "Chức vụ", "Tỷ trọng " + qName, "Tổng năm " + year },
                    TooltipValues = new[] { BcTheme.Money(qRev), BcTheme.Cap(nv.ChucVu), BcTheme.Pct(share), BcTheme.Money(nv.TongNam) }
                };
            }).ToList();

            _chartEmp.SetItems(chartItems);
        }
    }
}
