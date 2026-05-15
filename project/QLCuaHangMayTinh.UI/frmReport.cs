using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmReport : Form
{
    private readonly ReportBLL   _reportBLL   = new();
    private readonly CategoryBLL _categoryBLL = new();

    public frmReport() { InitializeComponent(); }

    private void frmReport_Load(object sender, EventArgs e)
    {
        var firstOfYear = new DateTime(DateTime.Today.Year, 1, 1);
        dtpkFromImport.Value = dtpkFromExport.Value = dtpkFromTop.Value = firstOfYear;
        dtpkToImport.Value   = dtpkToExport.Value   = dtpkToTop.Value   = DateTime.Today;

        cmbGranularityImport.SelectedIndex = 0; // Theo tháng
        cmbGranularityExport.SelectedIndex = 0;

        for (int m = 1; m <= 12; m++)
            cmbKpiMonth.Items.Add($"Tháng {m:D2}");
        cmbKpiMonth.SelectedIndex = DateTime.Today.Month - 1;
        nudKpiYear.Value          = DateTime.Today.Year;

        nudChartYear.Value = DateTime.Today.Year; // set đúng năm hiện tại khi mở
        LoadDashboard();
        LoadRevenueChart();
        LoadCategoryComboBox();
        LoadImport();
        LoadExport();
        LoadTopProducts();
    }

    // ── KPI Dashboard ─────────────────────────────────────────────────────────

    private void btnRefreshKpi_Click(object sender, EventArgs e) => LoadDashboard();
    private void btnLoadChart_Click(object sender, EventArgs e)  => LoadRevenueChart();

    private void LoadDashboard()
    {
        try
        {
            int selectedMonth = cmbKpiMonth.SelectedIndex + 1;
            int selectedYear  = (int)nudKpiYear.Value;
            var kpi = _reportBLL.GetKpiSummary(selectedYear, selectedMonth);
            lblDashMonth.Text = $"Tháng {kpi.Month:D2}/{kpi.Year}";

            lblKpi1Value.Text = kpi.RevenueThisMonth.ToString("N0") + " đ";

            lblKpi2Value.Text = kpi.ImportCostThisMonth.ToString("N0") + " đ";

            lblKpi3Value.Text      = kpi.EstimatedProfit.ToString("N0") + " đ";
            lblKpi3Value.ForeColor = kpi.EstimatedProfit >= 0
                ? Color.FromArgb(21, 101, 192)
                : Color.FromArgb(183, 28, 28);

            lblKpi4Value.Text      = $"{kpi.PendingOrders} đơn";
            lblKpi4Value.ForeColor = kpi.PendingOrders > 0
                ? Color.FromArgb(183, 28, 28)
                : Color.FromArgb(46, 125, 50);

            lblKpi5Value.Text      = $"{kpi.LowStockCount} sản phẩm";
            lblKpi5Value.ForeColor = kpi.LowStockCount > 0
                ? Color.FromArgb(183, 28, 28)
                : Color.FromArgb(46, 125, 50);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi KPI: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadRevenueChart()
    {
        try
        {
            int year    = (int)nudChartYear.Value;
            var revenue = _reportBLL.GetMonthlyRevenue(year);

            pnlRevenueChart.Data = Enumerable.Range(0, 12)
                .Select(i => ($"T{i + 1:D2}", (double)revenue[i]))
                .ToList();
            pnlRevenueChart.Title = $"Doanh thu bán năm {year} (đ)";
            pnlRevenueChart.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Nhập kho ─────────────────────────────────────────────────────────────

    private void btnLoadImport_Click(object sender, EventArgs e) => LoadImport();

    private void LoadImport()
    {
        try
        {
            var col   = dgvImport.Columns["colImportDate"]!;
            bool byDay = cmbGranularityImport.SelectedIndex == 1;

            int totalOrders; decimal totalAmount;

            if (byDay)
            {
                var rows = _reportBLL.GetImportByDay(dtpkFromImport.Value, dtpkToImport.Value);
                dgvImport.DataSource = null;
                col.DataPropertyName = "DateLabel";
                col.HeaderText       = "Ngày";
                dgvImport.DataSource = rows;
                totalOrders          = rows.Sum(r => r.TotalOrders);
                totalAmount          = rows.Sum(r => r.TotalAmount);
                pnlChartImport.Data  = rows.TakeLast(12)
                    .Select(r => (r.DateLabel[..5], (double)r.TotalAmount)).ToList();
            }
            else
            {
                var rows = _reportBLL.GetImportByMonth(dtpkFromImport.Value, dtpkToImport.Value);
                dgvImport.DataSource = null;
                col.DataPropertyName = "MonthLabel";
                col.HeaderText       = "Tháng";
                dgvImport.DataSource = rows;
                totalOrders          = rows.Sum(r => r.TotalOrders);
                totalAmount          = rows.Sum(r => r.TotalAmount);
                pnlChartImport.Data  = rows.Select(r => ($"T{r.Month:D2}/{r.Year % 100:D2}", (double)r.TotalAmount)).ToList();
            }

            pnlChartImport.Title = "Tổng tiền nhập (đ)";
            pnlChartImport.Invalidate();
            lblSumImport.Text = $"Tổng cộng: {totalOrders} phiếu   |   Tổng tiền nhập: {totalAmount:N0} đ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Xuất kho ─────────────────────────────────────────────────────────────

    private void btnLoadExport_Click(object sender, EventArgs e) => LoadExport();

    private void LoadExport()
    {
        try
        {
            var col    = dgvExport.Columns["colExportDate"]!;
            bool byDay = cmbGranularityExport.SelectedIndex == 1;

            int totalOrders; decimal totalAmount;

            if (byDay)
            {
                var rows = _reportBLL.GetExportByDay(dtpkFromExport.Value, dtpkToExport.Value);
                dgvExport.DataSource = null;
                col.DataPropertyName = "DateLabel";
                col.HeaderText       = "Ngày";
                dgvExport.DataSource = rows;
                totalOrders          = rows.Sum(r => r.TotalOrders);
                totalAmount          = rows.Sum(r => r.TotalAmount);
                pnlChartExport.Data  = rows.TakeLast(12)
                    .Select(r => (r.DateLabel[..5], (double)r.TotalAmount)).ToList();
            }
            else
            {
                var rows = _reportBLL.GetExportByMonth(dtpkFromExport.Value, dtpkToExport.Value);
                dgvExport.DataSource = null;
                col.DataPropertyName = "MonthLabel";
                col.HeaderText       = "Tháng";
                dgvExport.DataSource = rows;
                totalOrders          = rows.Sum(r => r.TotalOrders);
                totalAmount          = rows.Sum(r => r.TotalAmount);
                pnlChartExport.Data  = rows.Select(r => ($"T{r.Month:D2}/{r.Year % 100:D2}", (double)r.TotalAmount)).ToList();
            }

            pnlChartExport.Title = "Doanh thu xuất (đ)";
            pnlChartExport.Invalidate();
            lblSumExport.Text = $"Tổng cộng: {totalOrders} phiếu   |   Doanh thu xuất: {totalAmount:N0} đ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Top sản phẩm ─────────────────────────────────────────────────────────

    private void btnLoadTop_Click(object sender, EventArgs e) => LoadTopProducts();

    private void LoadTopProducts()
    {
        try
        {
            int? categoryID = cmbCategoryTop.SelectedValue is int id ? id : null;
            int  top        = (int)nudTopN.Value;
            var  rows       = _reportBLL.GetTopExportProducts(
                                  dtpkFromTop.Value, dtpkToTop.Value, categoryID, top);
            dgvTop.DataSource = rows;
            HighlightTopRows();

            lblSumTop.Text = $"Top {rows.Count} sản phẩm   |   " +
                             $"Tổng SL bán: {rows.Sum(r => r.TotalQty):N0}   |   " +
                             $"Tổng doanh thu: {rows.Sum(r => r.TotalAmount):N0} đ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HighlightTopRows()
    {
        Color[] palette =
        {
            Color.FromArgb(255, 243, 224),
            Color.FromArgb(255, 249, 196),
            Color.FromArgb(241, 248, 233),
        };
        for (int i = 0; i < dgvTop.Rows.Count; i++)
            dgvTop.Rows[i].DefaultCellStyle.BackColor =
                i < palette.Length ? palette[i] : Color.White;
    }

    private void LoadCategoryComboBox()
    {
        try
        {
            var cats  = _categoryBLL.GetAll();
            var items = new List<CategoryItem> { new("Tất cả danh mục", null) };
            items.AddRange(cats.Select(c => new CategoryItem(c.Name, c.CategoryID)));
            cmbCategoryTop.DataSource    = items;
            cmbCategoryTop.DisplayMember = "Name";
            cmbCategoryTop.ValueMember   = "CategoryID";
            cmbCategoryTop.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh mục: {ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private record CategoryItem(string Name, int? CategoryID);

    // ── GDI+ Bar Chart ────────────────────────────────────────────────────────

    internal class SimpleBarChart : Panel
    {
        public List<(string Label, double Value)> Data  { get; set; } = new();
        public string                              Title { get; set; } = "";

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.Clear(Color.White);

            if (Data.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 9F);
                g.DrawString("Chưa có dữ liệu", emptyFont, Brushes.LightGray, 12, 8);
                return;
            }

            var rect   = ClientRectangle;
            int padL   = 58, padR = 12, padT = 26, padB = 42;
            int chartW = rect.Width  - padL - padR;
            int chartH = rect.Height - padT - padB;
            double maxVal = Data.Max(d => d.Value);
            if (maxVal <= 0) maxVal = 1;

            using var titleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            g.DrawString(Title, titleFont, Brushes.DimGray, padL, 5);

            // Axes
            g.DrawLine(Pens.LightGray, padL, padT, padL, padT + chartH);
            g.DrawLine(Pens.LightGray, padL, padT + chartH, padL + chartW, padT + chartH);

            int  barSlot = chartW / Data.Count;
            int  barW    = Math.Max(4, barSlot - 4);
            using var barBrush = new SolidBrush(Color.FromArgb(33, 150, 243));
            using var lblFont  = new Font("Segoe UI", 7F);

            for (int i = 0; i < Data.Count; i++)
            {
                int barH = (int)(Data[i].Value / maxVal * chartH);
                int x    = padL + i * barSlot + (barSlot - barW) / 2;
                int y    = padT + chartH - barH;
                g.FillRectangle(barBrush, x, y, barW, barH);

                var lbl     = Data[i].Label;
                var lblSize = g.MeasureString(lbl, lblFont);
                g.DrawString(lbl, lblFont, Brushes.Gray,
                    x + barW / 2f - lblSize.Width / 2f, padT + chartH + 4);
            }

            // Y max label
            using var axisFont = new Font("Segoe UI", 7F);
            g.DrawString(FormatAmount(maxVal), axisFont, Brushes.Gray, 2, padT);
        }

        private static string FormatAmount(double v) =>
            v >= 1_000_000_000 ? $"{v / 1_000_000_000:F1}B" :
            v >= 1_000_000     ? $"{v / 1_000_000:F0}M"     :
                                 $"{v / 1_000:F0}K";
    }
}
