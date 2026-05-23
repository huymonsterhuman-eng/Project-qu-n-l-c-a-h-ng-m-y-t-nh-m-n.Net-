namespace QLCuaHangMayTinh.UI;

partial class frmInventory
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop          = new Panel();
        grpFilter       = new GroupBox();
        lblSearch       = new Label();
        txtSearch       = new TextBox();
        lblCategory     = new Label();
        cmbCategory     = new ComboBox();
        lblStatus       = new Label();
        cmbStatus       = new ComboBox();
        btnSearch       = new Button();
        btnReset        = new Button();
        dgvStock        = new DataGridView();
        pnlBatchDetail  = new Panel();
        grpBatchDetail  = new GroupBox();
        dgvBatch        = new DataGridView();
        colImportCode   = new DataGridViewTextBoxColumn();
        colImportDate   = new DataGridViewTextBoxColumn();
        colOriginalQty  = new DataGridViewTextBoxColumn();
        colRemainingQty = new DataGridViewTextBoxColumn();
        colUnitPrice    = new DataGridViewTextBoxColumn();
        pnlBottom       = new Panel();
        lblCount        = new Label();
        btnRefresh      = new Button();

        pnlTop.SuspendLayout();
        grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
        pnlBatchDetail.SuspendLayout();
        grpBatchDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBatch).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.Controls.Add(grpFilter);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(8, 4, 8, 4);
        pnlTop.Size = new Size(980, 80);
        pnlTop.TabIndex = 2;
        //
        // grpFilter
        //
        grpFilter.Controls.Add(lblSearch);
        grpFilter.Controls.Add(txtSearch);
        grpFilter.Controls.Add(lblCategory);
        grpFilter.Controls.Add(cmbCategory);
        grpFilter.Controls.Add(lblStatus);
        grpFilter.Controls.Add(cmbStatus);
        grpFilter.Controls.Add(btnSearch);
        grpFilter.Controls.Add(btnReset);
        grpFilter.Dock = DockStyle.Fill;
        grpFilter.Location = new Point(8, 4);
        grpFilter.Name = "grpFilter";
        grpFilter.Padding = new Padding(6, 2, 6, 2);
        grpFilter.Size = new Size(964, 72);
        grpFilter.TabIndex = 0;
        grpFilter.TabStop = false;
        grpFilter.Text = "Lọc tồn kho";
        //
        // lblSearch
        //
        lblSearch.Font = new Font("Segoe UI", 10F);
        lblSearch.Location = new Point(10, 30);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(36, 24);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Tìm:";
        //
        // txtSearch
        //
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(50, 28);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Mã / Tên / Thương hiệu";
        txtSearch.Size = new Size(180, 25);
        txtSearch.TabIndex = 1;
        //
        // lblCategory
        //
        lblCategory.Font = new Font("Segoe UI", 10F);
        lblCategory.Location = new Point(244, 30);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(74, 24);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Danh mục:";
        //
        // cmbCategory
        //
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 10F);
        cmbCategory.Location = new Point(322, 28);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(160, 25);
        cmbCategory.TabIndex = 3;
        //
        // lblStatus
        //
        lblStatus.Font = new Font("Segoe UI", 10F);
        lblStatus.Location = new Point(498, 30);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(80, 24);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Trạng thái:";
        //
        // cmbStatus
        //
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Font = new Font("Segoe UI", 10F);
        cmbStatus.Items.AddRange(new object[] { "-- Tất cả --", "Còn hàng", "Sắp hết", "Hết hàng" });
        cmbStatus.Location = new Point(582, 28);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(130, 25);
        cmbStatus.TabIndex = 5;
        //
        // btnSearch
        //
        btnSearch.BackColor = Color.FromArgb(33, 150, 243);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(724, 28);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(70, 26);
        btnSearch.TabIndex = 6;
        btnSearch.Text = "Lọc";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;
        //
        // btnReset
        //
        btnReset.BackColor = Color.FromArgb(158, 158, 158);
        btnReset.Cursor = Cursors.Hand;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.ForeColor = Color.White;
        btnReset.Location = new Point(802, 28);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(60, 26);
        btnReset.TabIndex = 7;
        btnReset.Text = "Xoá";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        //
        // dgvStock
        //
        dgvStock.AllowUserToAddRows = false;
        dgvStock.AllowUserToDeleteRows = false;
        dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStock.BackgroundColor = Color.White;
        dgvStock.BorderStyle = BorderStyle.None;
        dgvStock.ColumnHeadersHeight = 32;
        dgvStock.Dock = DockStyle.Fill;
        dgvStock.Font = new Font("Segoe UI", 9F);
        dgvStock.MultiSelect = false;
        dgvStock.Name = "dgvStock";
        dgvStock.ReadOnly = true;
        dgvStock.RowHeadersVisible = false;
        dgvStock.RowTemplate.Height = 28;
        dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStock.TabIndex = 0;
        dgvStock.CellContentClick += dgvStock_CellContentClick;
        dgvStock.SelectionChanged += dgvStock_SelectionChanged;
        //
        // pnlBatchDetail
        //
        pnlBatchDetail.Controls.Add(grpBatchDetail);
        pnlBatchDetail.Dock = DockStyle.Bottom;
        pnlBatchDetail.Name = "pnlBatchDetail";
        pnlBatchDetail.Padding = new Padding(8, 4, 8, 4);
        pnlBatchDetail.Size = new Size(980, 190);
        pnlBatchDetail.TabIndex = 3;
        //
        // grpBatchDetail
        //
        grpBatchDetail.Controls.Add(dgvBatch);
        grpBatchDetail.Dock = DockStyle.Fill;
        grpBatchDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpBatchDetail.Name = "grpBatchDetail";
        grpBatchDetail.Padding = new Padding(4, 2, 4, 4);
        grpBatchDetail.TabStop = false;
        grpBatchDetail.Text = "Chi tiết lô hàng  ←  chọn sản phẩm ở trên";
        //
        // dgvBatch
        //
        dgvBatch.AllowUserToAddRows = false;
        dgvBatch.AllowUserToDeleteRows = false;
        dgvBatch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBatch.BackgroundColor = Color.White;
        dgvBatch.BorderStyle = BorderStyle.None;
        dgvBatch.ColumnHeadersHeight = 28;
        dgvBatch.Columns.AddRange(new DataGridViewColumn[]
        {
            colImportCode, colImportDate, colOriginalQty, colRemainingQty, colUnitPrice
        });
        dgvBatch.AutoGenerateColumns = false;
        dgvBatch.Dock = DockStyle.Fill;
        dgvBatch.Font = new Font("Segoe UI", 9F);
        dgvBatch.MultiSelect = false;
        dgvBatch.Name = "dgvBatch";
        dgvBatch.ReadOnly = true;
        dgvBatch.RowHeadersVisible = false;
        dgvBatch.RowTemplate.Height = 26;
        dgvBatch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBatch.TabIndex = 0;
        dgvBatch.CellFormatting += dgvBatch_CellFormatting;
        //
        // colImportCode
        //
        colImportCode.DataPropertyName = "ImportCode";
        colImportCode.FillWeight = 20;
        colImportCode.HeaderText = "Mã phiếu nhập";
        colImportCode.Name = "colImportCode";
        colImportCode.ReadOnly = true;
        //
        // colImportDate
        //
        colImportDate.DataPropertyName = "ImportDate";
        colImportDate.FillWeight = 18;
        colImportDate.HeaderText = "Ngày nhập";
        colImportDate.Name = "colImportDate";
        colImportDate.ReadOnly = true;
        //
        // colOriginalQty
        //
        colOriginalQty.DataPropertyName = "OriginalQty";
        colOriginalQty.FillWeight = 16;
        colOriginalQty.HeaderText = "SL ban đầu";
        colOriginalQty.Name = "colOriginalQty";
        colOriginalQty.ReadOnly = true;
        colOriginalQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        //
        // colRemainingQty
        //
        colRemainingQty.DataPropertyName = "RemainingQty";
        colRemainingQty.FillWeight = 16;
        colRemainingQty.HeaderText = "SL còn lại";
        colRemainingQty.Name = "colRemainingQty";
        colRemainingQty.ReadOnly = true;
        colRemainingQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        //
        // colUnitPrice
        //
        colUnitPrice.DataPropertyName = "UnitPrice";
        colUnitPrice.FillWeight = 20;
        colUnitPrice.HeaderText = "Giá nhập";
        colUnitPrice.Name = "colUnitPrice";
        colUnitPrice.ReadOnly = true;
        colUnitPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        //
        // pnlBottom
        //
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(lblCount);
        pnlBottom.Controls.Add(btnRefresh);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(980, 40);
        pnlBottom.TabIndex = 1;
        //
        // lblCount
        //
        lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray;
        lblCount.Location = new Point(12, 5);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(300, 30);
        lblCount.TabIndex = 0;
        //
        // btnRefresh
        //
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.FromArgb(96, 125, 139);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(872, 6);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 28);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "↻ Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        //
        // frmInventory
        //
        BackColor = Color.FromArgb(245, 245, 245);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(980, 800);
        Controls.Add(dgvStock);
        Controls.Add(pnlBatchDetail);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 10F);
        Name = "frmInventory";
        Text = "Tồn Kho";
        Load += frmInventory_Load;
        pnlTop.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        grpFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
        pnlBatchDetail.ResumeLayout(false);
        grpBatchDetail.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBatch).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel    pnlTop;        private GroupBox grpFilter;
    private Label    lblSearch;     private TextBox  txtSearch;
    private Label    lblCategory;   private ComboBox cmbCategory;
    private Label    lblStatus;     private ComboBox cmbStatus;
    private Button   btnSearch,     btnReset;
    private DataGridView dgvStock;
    private Panel    pnlBatchDetail;
    private GroupBox grpBatchDetail;
    private DataGridView dgvBatch;
    private DataGridViewTextBoxColumn colImportCode;
    private DataGridViewTextBoxColumn colImportDate;
    private DataGridViewTextBoxColumn colOriginalQty;
    private DataGridViewTextBoxColumn colRemainingQty;
    private DataGridViewTextBoxColumn colUnitPrice;
    private Panel    pnlBottom;
    private Label    lblCount;
    private Button   btnRefresh;
}
