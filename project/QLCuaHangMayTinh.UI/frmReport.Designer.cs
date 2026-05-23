namespace QLCuaHangMayTinh.UI;

partial class frmReport
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // ── Declare controls ────────────────────────────────────────────────────
        tabReport             = new TabControl();
        tpDashboard           = new TabPage();
        tpImport              = new TabPage();
        tpExport              = new TabPage();
        tpTopProduct          = new TabPage();

        // Dashboard tab controls
        pnlDashboard    = new Panel();
        lblDashMonth    = new Label();
        lblKpiMonth     = new Label();
        lblKpiYear      = new Label();
        cmbKpiMonth     = new ComboBox();
        nudKpiYear      = new NumericUpDown();
        btnRefreshKpi   = new Button();
        // Revenue chart controls
        lblChartTitle   = new Label();
        lblChartYear    = new Label();
        nudChartYear    = new NumericUpDown();
        btnLoadChart    = new Button();
        pnlRevenueChart = new SimpleBarChart();
        pnlKpi1 = new Panel(); lblKpi1Title = new Label(); lblKpi1Value = new Label();
        pnlKpi2 = new Panel(); lblKpi2Title = new Label(); lblKpi2Value = new Label();
        pnlKpi3 = new Panel(); lblKpi3Title = new Label(); lblKpi3Value = new Label();
        pnlKpi4 = new Panel(); lblKpi4Title = new Label(); lblKpi4Value = new Label();
        pnlKpi5 = new Panel(); lblKpi5Title = new Label(); lblKpi5Value = new Label();

        // Import tab
        pnlFilterImport       = new Panel();
        grpFilterImport       = new GroupBox();
        lblFromImport         = new Label();   dtpkFromImport      = new DateTimePicker();
        lblToImport           = new Label();   dtpkToImport        = new DateTimePicker();
        lblGranularityImport  = new Label();   cmbGranularityImport = new ComboBox();
        btnLoadImport         = new Button();
        pnlChartImport        = new SimpleBarChart();
        dgvImport             = new DataGridView();
        pnlSumImport          = new Panel();   lblSumImport        = new Label();

        // Export tab
        pnlFilterExport       = new Panel();
        grpFilterExport       = new GroupBox();
        lblFromExport         = new Label();   dtpkFromExport      = new DateTimePicker();
        lblToExport           = new Label();   dtpkToExport        = new DateTimePicker();
        lblGranularityExport  = new Label();   cmbGranularityExport = new ComboBox();
        btnLoadExport         = new Button();
        pnlChartExport        = new SimpleBarChart();
        dgvExport             = new DataGridView();
        pnlSumExport          = new Panel();   lblSumExport        = new Label();

        // Top Product tab
        pnlFilterTop          = new Panel();
        grpFilterTop          = new GroupBox();
        lblFromTop            = new Label();   dtpkFromTop         = new DateTimePicker();
        lblToTop              = new Label();   dtpkToTop           = new DateTimePicker();
        lblCategoryTop        = new Label();   cmbCategoryTop      = new ComboBox();
        lblTopN               = new Label();   nudTopN             = new NumericUpDown();
        btnLoadTop            = new Button();
        dgvTop                = new DataGridView();
        pnlSumTop             = new Panel();   lblSumTop           = new Label();

        // ── BeginInit / SuspendLayout ───────────────────────────────────────────
        tabReport.SuspendLayout();
        tpImport.SuspendLayout(); tpExport.SuspendLayout(); tpTopProduct.SuspendLayout();
        pnlFilterImport.SuspendLayout(); grpFilterImport.SuspendLayout();
        pnlFilterExport.SuspendLayout(); grpFilterExport.SuspendLayout();
        pnlFilterTop.SuspendLayout();    grpFilterTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudKpiYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudChartYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTopN).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvImport).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvExport).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvTop).BeginInit();
        pnlSumImport.SuspendLayout(); pnlSumExport.SuspendLayout(); pnlSumTop.SuspendLayout();
        SuspendLayout();

        // ── Form ────────────────────────────────────────────────────────────────
        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(1020, 660);
        BackColor  = Color.FromArgb(245, 245, 245);
        Font       = f;
        Text       = "Báo cáo & Thống kê";
        Load      += new EventHandler(frmReport_Load);

        // ── TabControl ──────────────────────────────────────────────────────────
        tabReport.Dock = DockStyle.Fill;
        tabReport.Font = new Font("Segoe UI", 10F);
        tabReport.Controls.AddRange(new Control[] { tpDashboard, tpImport, tpExport, tpTopProduct });

        tpDashboard.Text       = "📊 Tổng quan";
        tpImport.Text          = "📥 Nhập kho";
        tpExport.Text          = "📤 Xuất kho";
        tpTopProduct.Text      = "🏆 Top sản phẩm";
        tpDashboard.BackColor  = Color.FromArgb(245, 245, 245);
        tpImport.BackColor     = Color.FromArgb(245, 245, 245);
        tpExport.BackColor     = Color.FromArgb(245, 245, 245);
        tpTopProduct.BackColor = Color.FromArgb(245, 245, 245);
        tpDashboard.Padding    = new Padding(4);
        tpImport.Padding       = new Padding(4);
        tpExport.Padding       = new Padding(4);
        tpTopProduct.Padding   = new Padding(4);

        // =====================================================================
        // TAB TỔNG QUAN (KPI Dashboard)
        // =====================================================================
        pnlDashboard.Dock      = DockStyle.Fill;
        pnlDashboard.BackColor = Color.FromArgb(245, 245, 245);

        lblKpiMonth.Text     = "Tháng:";
        lblKpiMonth.Font     = new Font("Segoe UI", 10F);
        lblKpiMonth.Location = new Point(16, 18);
        lblKpiMonth.AutoSize = true;

        cmbKpiMonth.Size          = new Size(90, 28);
        cmbKpiMonth.Location      = new Point(73, 14);
        cmbKpiMonth.Font          = new Font("Segoe UI", 10F);
        cmbKpiMonth.DropDownStyle = ComboBoxStyle.DropDownList;

        lblKpiYear.Text     = "Năm:";
        lblKpiYear.Font     = new Font("Segoe UI", 10F);
        lblKpiYear.Location = new Point(173, 18);
        lblKpiYear.AutoSize = true;

        nudKpiYear.Size     = new Size(80, 28);
        nudKpiYear.Location = new Point(213, 13);
        nudKpiYear.Minimum  = 2020;
        nudKpiYear.Maximum  = 2099;
        nudKpiYear.Value    = 2026;
        nudKpiYear.Font     = new Font("Segoe UI", 10F);

        btnRefreshKpi.Text      = "🔄 Làm mới";
        btnRefreshKpi.Size      = new Size(110, 30);
        btnRefreshKpi.Location  = new Point(305, 13);
        btnRefreshKpi.BackColor = Color.FromArgb(33, 150, 243);
        btnRefreshKpi.ForeColor = Color.White;
        btnRefreshKpi.FlatStyle = FlatStyle.Flat;
        btnRefreshKpi.FlatAppearance.BorderSize = 0;
        btnRefreshKpi.Font      = new Font("Segoe UI", 9.5F);
        btnRefreshKpi.Cursor    = Cursors.Hand;
        btnRefreshKpi.Click    += new EventHandler(btnRefreshKpi_Click);

        lblDashMonth.Text      = "Tháng --/----";
        lblDashMonth.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDashMonth.ForeColor = Color.FromArgb(30, 58, 95);
        lblDashMonth.Location  = new Point(430, 18);
        lblDashMonth.AutoSize  = true;

        // KPI Card 1 — Doanh thu
        pnlKpi1.Size        = new Size(280, 100);
        pnlKpi1.Location    = new Point(16, 58);
        pnlKpi1.BackColor   = Color.White;
        pnlKpi1.BorderStyle = BorderStyle.FixedSingle;
        lblKpi1Title.Text      = "💰 Doanh thu bán tháng này";
        lblKpi1Title.Font      = new Font("Segoe UI", 9F);
        lblKpi1Title.ForeColor = Color.Gray;
        lblKpi1Title.Location  = new Point(12, 12);
        lblKpi1Title.AutoSize  = true;
        lblKpi1Value.Text      = "—";
        lblKpi1Value.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKpi1Value.ForeColor = Color.FromArgb(46, 125, 50);
        lblKpi1Value.Location  = new Point(12, 40);
        lblKpi1Value.AutoSize  = true;
        pnlKpi1.Controls.Add(lblKpi1Title);
        pnlKpi1.Controls.Add(lblKpi1Value);

        // KPI Card 2 — Chi phí nhập
        pnlKpi2.Size        = new Size(280, 100);
        pnlKpi2.Location    = new Point(316, 58);
        pnlKpi2.BackColor   = Color.White;
        pnlKpi2.BorderStyle = BorderStyle.FixedSingle;
        lblKpi2Title.Text      = "📦 Chi phí nhập tháng này";
        lblKpi2Title.Font      = new Font("Segoe UI", 9F);
        lblKpi2Title.ForeColor = Color.Gray;
        lblKpi2Title.Location  = new Point(12, 12);
        lblKpi2Title.AutoSize  = true;
        lblKpi2Value.Text      = "—";
        lblKpi2Value.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKpi2Value.ForeColor = Color.FromArgb(230, 81, 0);
        lblKpi2Value.Location  = new Point(12, 40);
        lblKpi2Value.AutoSize  = true;
        pnlKpi2.Controls.Add(lblKpi2Title);
        pnlKpi2.Controls.Add(lblKpi2Value);

        // KPI Card 3 — Lợi nhuận
        pnlKpi3.Size        = new Size(280, 100);
        pnlKpi3.Location    = new Point(616, 58);
        pnlKpi3.BackColor   = Color.White;
        pnlKpi3.BorderStyle = BorderStyle.FixedSingle;
        lblKpi3Title.Text      = "📈 Lợi nhuận ước tính";
        lblKpi3Title.Font      = new Font("Segoe UI", 9F);
        lblKpi3Title.ForeColor = Color.Gray;
        lblKpi3Title.Location  = new Point(12, 12);
        lblKpi3Title.AutoSize  = true;
        lblKpi3Value.Text      = "—";
        lblKpi3Value.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKpi3Value.ForeColor = Color.FromArgb(21, 101, 192);
        lblKpi3Value.Location  = new Point(12, 40);
        lblKpi3Value.AutoSize  = true;
        pnlKpi3.Controls.Add(lblKpi3Title);
        pnlKpi3.Controls.Add(lblKpi3Value);

        // KPI Card 4 — Đơn chờ
        pnlKpi4.Size        = new Size(280, 100);
        pnlKpi4.Location    = new Point(16, 178);
        pnlKpi4.BackColor   = Color.White;
        pnlKpi4.BorderStyle = BorderStyle.FixedSingle;
        lblKpi4Title.Text      = "⏳ Đơn hàng chờ duyệt";
        lblKpi4Title.Font      = new Font("Segoe UI", 9F);
        lblKpi4Title.ForeColor = Color.Gray;
        lblKpi4Title.Location  = new Point(12, 12);
        lblKpi4Title.AutoSize  = true;
        lblKpi4Value.Text      = "—";
        lblKpi4Value.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKpi4Value.ForeColor = Color.FromArgb(245, 127, 23);
        lblKpi4Value.Location  = new Point(12, 40);
        lblKpi4Value.AutoSize  = true;
        pnlKpi4.Controls.Add(lblKpi4Title);
        pnlKpi4.Controls.Add(lblKpi4Value);

        // KPI Card 5 — Sắp hết hàng
        pnlKpi5.Size        = new Size(280, 100);
        pnlKpi5.Location    = new Point(316, 178);
        pnlKpi5.BackColor   = Color.White;
        pnlKpi5.BorderStyle = BorderStyle.FixedSingle;
        lblKpi5Title.Text      = "⚠ Sản phẩm sắp hết hàng";
        lblKpi5Title.Font      = new Font("Segoe UI", 9F);
        lblKpi5Title.ForeColor = Color.Gray;
        lblKpi5Title.Location  = new Point(12, 12);
        lblKpi5Title.AutoSize  = true;
        lblKpi5Value.Text      = "—";
        lblKpi5Value.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKpi5Value.ForeColor = Color.FromArgb(183, 28, 28);
        lblKpi5Value.Location  = new Point(12, 40);
        lblKpi5Value.AutoSize  = true;
        pnlKpi5.Controls.Add(lblKpi5Title);
        pnlKpi5.Controls.Add(lblKpi5Value);

        // ── Revenue chart ──────────────────────────────────────────────────────
        lblChartTitle.Text      = "Doanh thu theo tháng";
        lblChartTitle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblChartTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblChartTitle.Location  = new Point(16, 300);
        lblChartTitle.AutoSize  = true;

        lblChartYear.Text     = "Năm:";
        lblChartYear.Font     = new Font("Segoe UI", 10F);
        lblChartYear.Location = new Point(220, 298);
        lblChartYear.AutoSize = true;

        nudChartYear.Size     = new Size(80, 26);
        nudChartYear.Location = new Point(260, 296);
        nudChartYear.Minimum  = 2020;
        nudChartYear.Maximum  = 2099;
        nudChartYear.Value    = 2026;
        nudChartYear.Font     = new Font("Segoe UI", 10F);

        btnLoadChart.Text      = "📊 Xem";
        btnLoadChart.Size      = new Size(90, 28);
        btnLoadChart.Location  = new Point(350, 295);
        btnLoadChart.BackColor = Color.FromArgb(33, 150, 243);
        btnLoadChart.ForeColor = Color.White;
        btnLoadChart.FlatStyle = FlatStyle.Flat;
        btnLoadChart.FlatAppearance.BorderSize = 0;
        btnLoadChart.Font      = new Font("Segoe UI", 9.5F);
        btnLoadChart.Cursor    = Cursors.Hand;
        btnLoadChart.Click    += new EventHandler(btnLoadChart_Click);

        pnlRevenueChart.Location    = new Point(16, 332);
        pnlRevenueChart.Size        = new Size(960, 200);
        pnlRevenueChart.BackColor   = Color.White;
        pnlRevenueChart.BorderStyle = BorderStyle.FixedSingle;
        pnlRevenueChart.Title       = "Doanh thu bán (đ)";

        pnlDashboard.Controls.AddRange(new Control[]
        {
            lblKpiMonth, cmbKpiMonth, lblKpiYear, nudKpiYear,
            btnRefreshKpi, lblDashMonth,
            pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4, pnlKpi5,
            lblChartTitle, lblChartYear, nudChartYear, btnLoadChart, pnlRevenueChart
        });
        tpDashboard.Controls.Add(pnlDashboard);

        // =====================================================================
        // TAB NHẬP KHO
        // =====================================================================
        // Filter panel
        pnlFilterImport.Dock   = DockStyle.Top;
        pnlFilterImport.Height = 72;
        pnlFilterImport.Controls.Add(grpFilterImport);

        grpFilterImport.Text = "Khoảng thời gian";
        grpFilterImport.Dock = DockStyle.Fill;

        lblFromImport.Text     = "Từ ngày:";
        lblFromImport.Size     = new Size(70, 24);
        lblFromImport.Location = new Point(10, 30);
        lblFromImport.Font     = f;

        dtpkFromImport.Size     = new Size(130, 26);
        dtpkFromImport.Location     = new Point(84, 28);
        dtpkFromImport.Format       = DateTimePickerFormat.Custom;
        dtpkFromImport.CustomFormat = "dd/MM/yyyy";
        dtpkFromImport.Font         = f;

        lblToImport.Text     = "Đến ngày:";
        lblToImport.Size     = new Size(76, 24);
        lblToImport.Location = new Point(224, 30);
        lblToImport.Font     = f;

        dtpkToImport.Size     = new Size(130, 26);
        dtpkToImport.Location     = new Point(304, 28);
        dtpkToImport.Format       = DateTimePickerFormat.Custom;
        dtpkToImport.CustomFormat = "dd/MM/yyyy";
        dtpkToImport.Font         = f;

        lblGranularityImport.Text     = "Hiển thị:";
        lblGranularityImport.Size     = new Size(60, 24);
        lblGranularityImport.Location = new Point(448, 30);
        lblGranularityImport.Font     = f;

        cmbGranularityImport.Size          = new Size(120, 26);
        cmbGranularityImport.Location      = new Point(512, 28);
        cmbGranularityImport.Font          = f;
        cmbGranularityImport.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGranularityImport.Items.AddRange(new object[] { "Theo tháng", "Theo ngày" });

        btnLoadImport.Text            = "📊 Xem báo cáo";
        btnLoadImport.Size            = new Size(150, 28);
        btnLoadImport.Location        = new Point(646, 28);
        btnLoadImport.BackColor       = Color.FromArgb(33, 150, 243);
        btnLoadImport.ForeColor       = Color.White;
        btnLoadImport.FlatStyle       = FlatStyle.Flat;
        btnLoadImport.FlatAppearance.BorderSize = 0;
        btnLoadImport.Font            = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLoadImport.Cursor          = Cursors.Hand;
        btnLoadImport.Click          += new EventHandler(btnLoadImport_Click);

        grpFilterImport.Controls.AddRange(new Control[]
        {
            lblFromImport, dtpkFromImport,
            lblToImport,   dtpkToImport,
            lblGranularityImport, cmbGranularityImport,
            btnLoadImport
        });

        // Summary panel
        pnlSumImport.Dock      = DockStyle.Bottom;
        pnlSumImport.Height    = 38;
        pnlSumImport.BackColor = Color.White;
        lblSumImport.Text      = "";
        lblSumImport.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSumImport.ForeColor = Color.FromArgb(30, 58, 95);
        lblSumImport.Size      = new Size(800, 28);
        lblSumImport.Location  = new Point(12, 6);
        pnlSumImport.Controls.Add(lblSumImport);

        // Chart panel
        pnlChartImport.Dock        = DockStyle.Bottom;
        pnlChartImport.Height      = 150;
        pnlChartImport.BackColor   = Color.White;
        pnlChartImport.BorderStyle = BorderStyle.FixedSingle;

        // DataGridView
        dgvImport.Dock                    = DockStyle.Fill;
        dgvImport.ReadOnly                = true;
        dgvImport.SelectionMode           = DataGridViewSelectionMode.FullRowSelect;
        dgvImport.MultiSelect             = false;
        dgvImport.AllowUserToAddRows      = false;
        dgvImport.AllowUserToDeleteRows   = false;
        dgvImport.AutoGenerateColumns     = false;
        dgvImport.AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill;
        dgvImport.BackgroundColor         = Color.White;
        dgvImport.BorderStyle             = BorderStyle.None;
        dgvImport.RowHeadersVisible       = false;
        dgvImport.Font                    = new Font("Segoe UI", 9F);
        dgvImport.ColumnHeadersHeight     = 32;
        dgvImport.RowTemplate.Height      = 28;
        dgvImport.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colImportDate", DataPropertyName = "MonthLabel",
                HeaderText = "Tháng", FillWeight = 25
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalOrders", DataPropertyName = "TotalOrders",
                HeaderText = "Số phiếu", FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount", DataPropertyName = "TotalAmount",
                HeaderText = "Tổng tiền nhập", FillWeight = 30,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );

        // Add to tab — order: Fill first, then Bottom (first=very bottom, second=above first), then Top
        tpImport.Controls.AddRange(new Control[]
        {
            dgvImport, pnlSumImport, pnlChartImport, pnlFilterImport
        });

        // =====================================================================
        // TAB XUẤT KHO
        // =====================================================================
        pnlFilterExport.Dock   = DockStyle.Top;
        pnlFilterExport.Height = 72;
        pnlFilterExport.Controls.Add(grpFilterExport);

        grpFilterExport.Text = "Khoảng thời gian";
        grpFilterExport.Dock = DockStyle.Fill;

        lblFromExport.Text     = "Từ ngày:";
        lblFromExport.Size     = new Size(70, 24);
        lblFromExport.Location = new Point(10, 30);
        lblFromExport.Font     = f;

        dtpkFromExport.Size     = new Size(130, 26);
        dtpkFromExport.Location     = new Point(84, 28);
        dtpkFromExport.Format       = DateTimePickerFormat.Custom;
        dtpkFromExport.CustomFormat = "dd/MM/yyyy";
        dtpkFromExport.Font         = f;

        lblToExport.Text     = "Đến ngày:";
        lblToExport.Size     = new Size(76, 24);
        lblToExport.Location = new Point(224, 30);
        lblToExport.Font     = f;

        dtpkToExport.Size     = new Size(130, 26);
        dtpkToExport.Location     = new Point(304, 28);
        dtpkToExport.Format       = DateTimePickerFormat.Custom;
        dtpkToExport.CustomFormat = "dd/MM/yyyy";
        dtpkToExport.Font         = f;

        lblGranularityExport.Text     = "Hiển thị:";
        lblGranularityExport.Size     = new Size(60, 24);
        lblGranularityExport.Location = new Point(448, 30);
        lblGranularityExport.Font     = f;

        cmbGranularityExport.Size          = new Size(120, 26);
        cmbGranularityExport.Location      = new Point(512, 28);
        cmbGranularityExport.Font          = f;
        cmbGranularityExport.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGranularityExport.Items.AddRange(new object[] { "Theo tháng", "Theo ngày" });

        btnLoadExport.Text            = "📊 Xem báo cáo";
        btnLoadExport.Size            = new Size(150, 28);
        btnLoadExport.Location        = new Point(646, 28);
        btnLoadExport.BackColor       = Color.FromArgb(33, 150, 243);
        btnLoadExport.ForeColor       = Color.White;
        btnLoadExport.FlatStyle       = FlatStyle.Flat;
        btnLoadExport.FlatAppearance.BorderSize = 0;
        btnLoadExport.Font            = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLoadExport.Cursor          = Cursors.Hand;
        btnLoadExport.Click          += new EventHandler(btnLoadExport_Click);

        grpFilterExport.Controls.AddRange(new Control[]
        {
            lblFromExport, dtpkFromExport,
            lblToExport,   dtpkToExport,
            lblGranularityExport, cmbGranularityExport,
            btnLoadExport
        });

        pnlSumExport.Dock      = DockStyle.Bottom;
        pnlSumExport.Height    = 38;
        pnlSumExport.BackColor = Color.White;
        lblSumExport.Text      = "";
        lblSumExport.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSumExport.ForeColor = Color.FromArgb(30, 58, 95);
        lblSumExport.Size      = new Size(800, 28);
        lblSumExport.Location  = new Point(12, 6);
        pnlSumExport.Controls.Add(lblSumExport);

        pnlChartExport.Dock        = DockStyle.Bottom;
        pnlChartExport.Height      = 150;
        pnlChartExport.BackColor   = Color.White;
        pnlChartExport.BorderStyle = BorderStyle.FixedSingle;

        dgvExport.Dock                    = DockStyle.Fill;
        dgvExport.ReadOnly                = true;
        dgvExport.SelectionMode           = DataGridViewSelectionMode.FullRowSelect;
        dgvExport.MultiSelect             = false;
        dgvExport.AllowUserToAddRows      = false;
        dgvExport.AllowUserToDeleteRows   = false;
        dgvExport.AutoGenerateColumns     = false;
        dgvExport.AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill;
        dgvExport.BackgroundColor         = Color.White;
        dgvExport.BorderStyle             = BorderStyle.None;
        dgvExport.RowHeadersVisible       = false;
        dgvExport.Font                    = new Font("Segoe UI", 9F);
        dgvExport.ColumnHeadersHeight     = 32;
        dgvExport.RowTemplate.Height      = 28;
        dgvExport.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colExportDate", DataPropertyName = "MonthLabel",
                HeaderText = "Tháng", FillWeight = 25
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalOrders", DataPropertyName = "TotalOrders",
                HeaderText = "Số phiếu", FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount", DataPropertyName = "TotalAmount",
                HeaderText = "Doanh thu xuất", FillWeight = 30,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );

        tpExport.Controls.AddRange(new Control[]
        {
            dgvExport, pnlSumExport, pnlChartExport, pnlFilterExport
        });

        // =====================================================================
        // TAB TOP SẢN PHẨM
        // =====================================================================
        pnlFilterTop.Dock   = DockStyle.Top;
        pnlFilterTop.Height = 72;
        pnlFilterTop.Controls.Add(grpFilterTop);

        grpFilterTop.Text = "Bộ lọc";
        grpFilterTop.Dock = DockStyle.Fill;

        lblFromTop.Text     = "Từ ngày:";
        lblFromTop.Size     = new Size(70, 24);
        lblFromTop.Location = new Point(10, 30);
        lblFromTop.Font     = f;

        dtpkFromTop.Size     = new Size(130, 26);
        dtpkFromTop.Location     = new Point(84, 28);
        dtpkFromTop.Format       = DateTimePickerFormat.Custom;
        dtpkFromTop.CustomFormat = "dd/MM/yyyy";
        dtpkFromTop.Font         = f;

        lblToTop.Text     = "Đến ngày:";
        lblToTop.Size     = new Size(76, 24);
        lblToTop.Location = new Point(224, 30);
        lblToTop.Font     = f;

        dtpkToTop.Size     = new Size(130, 26);
        dtpkToTop.Location     = new Point(304, 28);
        dtpkToTop.Format       = DateTimePickerFormat.Custom;
        dtpkToTop.CustomFormat = "dd/MM/yyyy";
        dtpkToTop.Font         = f;

        lblCategoryTop.Text     = "Danh mục:";
        lblCategoryTop.Size     = new Size(70, 24);
        lblCategoryTop.Location = new Point(448, 30);
        lblCategoryTop.Font     = f;

        cmbCategoryTop.Size          = new Size(150, 26);
        cmbCategoryTop.Location      = new Point(522, 28);
        cmbCategoryTop.Font          = f;
        cmbCategoryTop.DropDownStyle = ComboBoxStyle.DropDownList;

        lblTopN.Text     = "Top:";
        lblTopN.Size     = new Size(36, 24);
        lblTopN.Location = new Point(684, 30);
        lblTopN.Font     = f;

        nudTopN.Size     = new Size(60, 28);
        nudTopN.Location = new Point(724, 28);
        nudTopN.Minimum  = 5;
        nudTopN.Maximum  = 50;
        nudTopN.Value    = 10;
        nudTopN.Font     = f;

        btnLoadTop.Text            = "📊 Xem báo cáo";
        btnLoadTop.Size            = new Size(150, 28);
        btnLoadTop.Location        = new Point(796, 28);
        btnLoadTop.BackColor       = Color.FromArgb(33, 150, 243);
        btnLoadTop.ForeColor       = Color.White;
        btnLoadTop.FlatStyle       = FlatStyle.Flat;
        btnLoadTop.FlatAppearance.BorderSize = 0;
        btnLoadTop.Font            = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLoadTop.Cursor          = Cursors.Hand;
        btnLoadTop.Click          += new EventHandler(btnLoadTop_Click);

        grpFilterTop.Controls.AddRange(new Control[]
        {
            lblFromTop, dtpkFromTop,
            lblToTop,   dtpkToTop,
            lblCategoryTop, cmbCategoryTop,
            lblTopN, nudTopN,
            btnLoadTop
        });

        pnlSumTop.Dock      = DockStyle.Bottom;
        pnlSumTop.Height    = 38;
        pnlSumTop.BackColor = Color.White;
        lblSumTop.Text      = "";
        lblSumTop.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSumTop.ForeColor = Color.FromArgb(30, 58, 95);
        lblSumTop.Size      = new Size(900, 28);
        lblSumTop.Location  = new Point(12, 6);
        pnlSumTop.Controls.Add(lblSumTop);

        dgvTop.Dock                    = DockStyle.Fill;
        dgvTop.ReadOnly                = true;
        dgvTop.SelectionMode           = DataGridViewSelectionMode.FullRowSelect;
        dgvTop.MultiSelect             = false;
        dgvTop.AllowUserToAddRows      = false;
        dgvTop.AllowUserToDeleteRows   = false;
        dgvTop.AutoGenerateColumns     = false;
        dgvTop.AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTop.BackgroundColor         = Color.White;
        dgvTop.BorderStyle             = BorderStyle.None;
        dgvTop.RowHeadersVisible       = false;
        dgvTop.Font                    = new Font("Segoe UI", 9F);
        dgvTop.ColumnHeadersHeight     = 32;
        dgvTop.RowTemplate.Height      = 28;
        dgvTop.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "Rank", DataPropertyName = "Rank", HeaderText = "#", FillWeight = 4,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "ProductCode", DataPropertyName = "ProductCode",
                HeaderText = "Mã SP", FillWeight = 10
            },
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName", DataPropertyName = "ProductName",
                HeaderText = "Tên sản phẩm", FillWeight = 30
            },
            new DataGridViewTextBoxColumn
            {
                Name = "CategoryName", DataPropertyName = "CategoryName",
                HeaderText = "Danh mục", FillWeight = 14
            },
            new DataGridViewTextBoxColumn
            {
                Name = "Brand", DataPropertyName = "Brand",
                HeaderText = "Thương hiệu", FillWeight = 12
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalQty", DataPropertyName = "TotalQty",
                HeaderText = "SL bán", FillWeight = 8,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount", DataPropertyName = "TotalAmount",
                HeaderText = "Doanh thu", FillWeight = 14,
                DefaultCellStyle = new DataGridViewCellStyle
                    { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );

        tpTopProduct.Controls.AddRange(new Control[] { dgvTop, pnlSumTop, pnlFilterTop });

        // ── Add TabControl to form ───────────────────────────────────────────
        Controls.Add(tabReport);

        // ── EndInit / ResumeLayout ──────────────────────────────────────────
        tabReport.ResumeLayout(false);
        tpDashboard.ResumeLayout(false);
        tpImport.ResumeLayout(false); tpExport.ResumeLayout(false); tpTopProduct.ResumeLayout(false);
        pnlFilterImport.ResumeLayout(false); grpFilterImport.ResumeLayout(false);
        pnlFilterExport.ResumeLayout(false); grpFilterExport.ResumeLayout(false);
        pnlFilterTop.ResumeLayout(false);    grpFilterTop.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudKpiYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudChartYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTopN).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvImport).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvExport).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvTop).EndInit();
        pnlSumImport.ResumeLayout(false); pnlSumExport.ResumeLayout(false); pnlSumTop.ResumeLayout(false);
        ResumeLayout(false);
    }

    // ── Field declarations ───────────────────────────────────────────────────
    private TabControl tabReport;
    private TabPage tpDashboard, tpImport, tpExport, tpTopProduct;

    // Dashboard tab
    private Panel         pnlDashboard;
    private Label         lblDashMonth;
    private Label         lblKpiMonth, lblKpiYear;
    private ComboBox      cmbKpiMonth;
    private NumericUpDown nudKpiYear;
    private Button        btnRefreshKpi;
    private Panel   pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4, pnlKpi5;
    private Label   lblKpi1Title, lblKpi1Value;
    private Label   lblKpi2Title, lblKpi2Value;
    private Label   lblKpi3Title, lblKpi3Value;
    private Label   lblKpi4Title, lblKpi4Value;
    private Label   lblKpi5Title, lblKpi5Value;
    // Revenue chart
    private Label          lblChartTitle;
    private Label          lblChartYear;
    private NumericUpDown  nudChartYear;
    private Button         btnLoadChart;
    private SimpleBarChart pnlRevenueChart;

    // Import tab
    private Panel pnlFilterImport;        private GroupBox grpFilterImport;
    private Label lblFromImport;          private DateTimePicker dtpkFromImport;
    private Label lblToImport;            private DateTimePicker dtpkToImport;
    private Label lblGranularityImport;   private ComboBox cmbGranularityImport;
    private Button btnLoadImport;
    private SimpleBarChart pnlChartImport;
    private DataGridView dgvImport;
    private Panel pnlSumImport;           private Label lblSumImport;

    // Export tab
    private Panel pnlFilterExport;        private GroupBox grpFilterExport;
    private Label lblFromExport;          private DateTimePicker dtpkFromExport;
    private Label lblToExport;            private DateTimePicker dtpkToExport;
    private Label lblGranularityExport;   private ComboBox cmbGranularityExport;
    private Button btnLoadExport;
    private SimpleBarChart pnlChartExport;
    private DataGridView dgvExport;
    private Panel pnlSumExport;           private Label lblSumExport;

    // Top Product tab
    private Panel pnlFilterTop;           private GroupBox grpFilterTop;
    private Label lblFromTop;             private DateTimePicker dtpkFromTop;
    private Label lblToTop;               private DateTimePicker dtpkToTop;
    private Label lblCategoryTop;         private ComboBox cmbCategoryTop;
    private Label lblTopN;                private NumericUpDown nudTopN;
    private Button btnLoadTop;
    private DataGridView dgvTop;
    private Panel pnlSumTop;              private Label lblSumTop;
}
