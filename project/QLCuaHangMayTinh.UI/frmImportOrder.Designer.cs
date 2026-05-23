namespace QLCuaHangMayTinh.UI;

partial class frmImportOrder
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        grpFilter = new GroupBox();
        chkFromDate = new CheckBox();
        dtpkFrom = new DateTimePicker();
        chkToDate = new CheckBox();
        dtpkTo = new DateTimePicker();
        lblSupplier = new Label();
        cmbSupplier = new ComboBox();
        lblStatus = new Label();
        cmbStatus = new ComboBox();
        btnSearch = new Button();
        btnReset = new Button();
        dgvOrders = new DataGridView();
        pnlBottom = new Panel();
        btnNew = new Button();
        btnView = new Button();
        btnConfirm = new Button();
        btnCancelOrder = new Button();
        btnDelete = new Button();
        lblCount = new Label();
        btnRefresh = new Button();
        pnlTop.SuspendLayout();
        grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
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
        pnlTop.Size = new Size(1039, 80);
        pnlTop.TabIndex = 2;
        // 
        // grpFilter
        // 
        grpFilter.Controls.Add(chkFromDate);
        grpFilter.Controls.Add(dtpkFrom);
        grpFilter.Controls.Add(chkToDate);
        grpFilter.Controls.Add(dtpkTo);
        grpFilter.Controls.Add(lblSupplier);
        grpFilter.Controls.Add(cmbSupplier);
        grpFilter.Controls.Add(lblStatus);
        grpFilter.Controls.Add(cmbStatus);
        grpFilter.Controls.Add(btnSearch);
        grpFilter.Controls.Add(btnReset);
        grpFilter.Dock = DockStyle.Fill;
        grpFilter.Location = new Point(8, 4);
        grpFilter.Name = "grpFilter";
        grpFilter.Padding = new Padding(6, 2, 6, 2);
        grpFilter.Size = new Size(1023, 72);
        grpFilter.TabIndex = 0;
        grpFilter.TabStop = false;
        grpFilter.Text = "Lọc phiếu nhập";
        // 
        // chkFromDate
        // 
        chkFromDate.Font = new Font("Segoe UI", 10F);
        chkFromDate.Location = new Point(10, 28);
        chkFromDate.Name = "chkFromDate";
        chkFromDate.Size = new Size(78, 24);
        chkFromDate.TabIndex = 0;
        chkFromDate.Text = "Từ ngày";
        chkFromDate.CheckedChanged += chkFromDate_CheckedChanged;
        // 
        // dtpkFrom
        // 
        dtpkFrom.Enabled = false;
        dtpkFrom.Font         = new Font("Segoe UI", 10F);
        dtpkFrom.Format       = DateTimePickerFormat.Custom;
        dtpkFrom.CustomFormat = "dd/MM/yyyy";
        dtpkFrom.Location     = new Point(92, 26);
        dtpkFrom.Name = "dtpkFrom";
        dtpkFrom.Size = new Size(130, 25);
        dtpkFrom.TabIndex = 1;
        // 
        // chkToDate
        // 
        chkToDate.Font = new Font("Segoe UI", 10F);
        chkToDate.Location = new Point(234, 28);
        chkToDate.Name = "chkToDate";
        chkToDate.Size = new Size(91, 24);
        chkToDate.TabIndex = 2;
        chkToDate.Text = "Đến ngày";
        chkToDate.CheckedChanged += chkToDate_CheckedChanged;
        // 
        // dtpkTo
        // 
        dtpkTo.Enabled = false;
        dtpkTo.Font         = new Font("Segoe UI", 10F);
        dtpkTo.Format       = DateTimePickerFormat.Custom;
        dtpkTo.CustomFormat = "dd/MM/yyyy";
        dtpkTo.Location     = new Point(331, 26);
        dtpkTo.Name = "dtpkTo";
        dtpkTo.Size = new Size(119, 25);
        dtpkTo.TabIndex = 3;
        dtpkTo.ValueChanged += dtpkTo_ValueChanged;
        // 
        // lblSupplier
        // 
        lblSupplier.Font = new Font("Segoe UI", 10F);
        lblSupplier.Location = new Point(462, 30);
        lblSupplier.Name = "lblSupplier";
        lblSupplier.Size = new Size(40, 24);
        lblSupplier.TabIndex = 4;
        lblSupplier.Text = "NCC:";
        // 
        // cmbSupplier
        // 
        cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSupplier.Font = new Font("Segoe UI", 10F);
        cmbSupplier.Location = new Point(506, 28);
        cmbSupplier.Name = "cmbSupplier";
        cmbSupplier.Size = new Size(134, 25);
        cmbSupplier.TabIndex = 5;
        // 
        // lblStatus
        // 
        lblStatus.Font = new Font("Segoe UI", 10F);
        lblStatus.Location = new Point(646, 30);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(80, 24);
        lblStatus.TabIndex = 6;
        lblStatus.Text = "Trạng thái:";
        // 
        // cmbStatus
        // 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Font = new Font("Segoe UI", 10F);
        cmbStatus.Items.AddRange(new object[] { "-- Tất cả --", "Pending", "Confirmed", "Cancelled" });
        cmbStatus.SelectedIndex = 0;
        cmbStatus.Location = new Point(730, 28);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(120, 25);
        cmbStatus.TabIndex = 7;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(33, 150, 243);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(860, 28);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(70, 26);
        btnSearch.TabIndex = 8;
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
        btnReset.Location = new Point(938, 28);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(60, 26);
        btnReset.TabIndex = 9;
        btnReset.Text = "Xoá";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        // 
        // dgvOrders
        // 
        dgvOrders.AllowUserToAddRows = false;
        dgvOrders.AllowUserToDeleteRows = false;
        dgvOrders.AutoGenerateColumns = false;
        dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrders.BackgroundColor = Color.White;
        dgvOrders.BorderStyle = BorderStyle.None;
        dgvOrders.ColumnHeadersHeight = 32;
        dgvOrders.Dock = DockStyle.Fill;
        dgvOrders.Font = new Font("Segoe UI", 9F);
        dgvOrders.Location = new Point(0, 80);
        dgvOrders.MultiSelect = false;
        dgvOrders.Name = "dgvOrders";
        dgvOrders.ReadOnly = true;
        dgvOrders.RowHeadersVisible = false;
        dgvOrders.RowTemplate.Height = 28;
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrders.Size = new Size(1039, 488);
        dgvOrders.TabIndex = 0;
        dgvOrders.CellDoubleClick += dgvOrders_CellDoubleClick;
        dgvOrders.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "colCode",     DataPropertyName = "ImportCode",       HeaderText = "Mã phiếu nhập",  FillWeight = 18 },
            new DataGridViewTextBoxColumn { Name = "colSupplier", DataPropertyName = "SupplierName",     HeaderText = "Nhà cung cấp",   FillWeight = 25 },
            new DataGridViewTextBoxColumn { Name = "colDate",     DataPropertyName = "ImportDate",       HeaderText = "Ngày nhập",      FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
            new DataGridViewTextBoxColumn { Name = "colAmount",   DataPropertyName = "TotalAmount",      HeaderText = "Tổng tiền",      FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "colStatus",   DataPropertyName = "Status",           HeaderText = "Trạng thái",     FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } },
            new DataGridViewTextBoxColumn { Name = "colCreator",  DataPropertyName = "CreatedByFullName",HeaderText = "Người tạo",      FillWeight = 14 }
        );
        //
        // pnlBottom
        // 
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(btnNew);
        pnlBottom.Controls.Add(btnView);
        pnlBottom.Controls.Add(btnConfirm);
        pnlBottom.Controls.Add(btnCancelOrder);
        pnlBottom.Controls.Add(btnDelete);
        pnlBottom.Controls.Add(lblCount);
        pnlBottom.Controls.Add(btnRefresh);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 568);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(1039, 52);
        pnlBottom.TabIndex = 1;
        // 
        // btnNew
        // 
        btnNew.BackColor = Color.FromArgb(33, 150, 243);
        btnNew.Cursor = Cursors.Hand;
        btnNew.FlatAppearance.BorderSize = 0;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI", 9.5F);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(8, 9);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(110, 34);
        btnNew.TabIndex = 0;
        btnNew.Text = "+ Tạo phiếu";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnView
        // 
        btnView.BackColor = Color.FromArgb(96, 125, 139);
        btnView.Cursor = Cursors.Hand;
        btnView.FlatAppearance.BorderSize = 0;
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.Font = new Font("Segoe UI", 9.5F);
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(126, 9);
        btnView.Name = "btnView";
        btnView.Size = new Size(110, 34);
        btnView.TabIndex = 1;
        btnView.Text = "👁 Xem chi tiết";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;
        // 
        // btnConfirm
        // 
        btnConfirm.BackColor = Color.FromArgb(76, 175, 80);
        btnConfirm.Cursor = Cursors.Hand;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.Font = new Font("Segoe UI", 9.5F);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Location = new Point(244, 9);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(110, 34);
        btnConfirm.TabIndex = 2;
        btnConfirm.Text = "✓ Xác nhận NK";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Click += btnConfirm_Click;
        // 
        // btnCancelOrder
        // 
        btnCancelOrder.BackColor = Color.FromArgb(244, 67, 54);
        btnCancelOrder.Cursor = Cursors.Hand;
        btnCancelOrder.FlatAppearance.BorderSize = 0;
        btnCancelOrder.FlatStyle = FlatStyle.Flat;
        btnCancelOrder.Font = new Font("Segoe UI", 9.5F);
        btnCancelOrder.ForeColor = Color.White;
        btnCancelOrder.Location = new Point(362, 9);
        btnCancelOrder.Name = "btnCancelOrder";
        btnCancelOrder.Size = new Size(110, 34);
        btnCancelOrder.TabIndex = 3;
        btnCancelOrder.Text = "✕ Huỷ phiếu";
        btnCancelOrder.UseVisualStyleBackColor = false;
        btnCancelOrder.Click += btnCancelOrder_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(183, 28, 28);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(480, 9);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 34);
        btnDelete.TabIndex = 4;
        btnDelete.Text = "🗑 Xóa phiếu";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // lblCount
        // 
        lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray;
        lblCount.Location = new Point(590, 17);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(200, 34);
        lblCount.TabIndex = 5;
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
        btnRefresh.Location = new Point(1711, 9);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 34);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "↻ Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // frmImportOrder
        // 
        BackColor = Color.FromArgb(245, 245, 245);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(1039, 620);
        Controls.Add(dgvOrders);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 10F);
        Name = "frmImportOrder";
        Text = "Quản lý Phiếu Nhập Kho";
        Load += frmImportOrder_Load;
        pnlTop.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlTop; private GroupBox grpFilter;
    private CheckBox chkFromDate; private DateTimePicker dtpkFrom;
    private CheckBox chkToDate;   private DateTimePicker dtpkTo;
    private Label lblSupplier; private ComboBox cmbSupplier;
    private Label lblStatus;   private ComboBox cmbStatus;
    private Button btnSearch, btnReset;
    private DataGridView dgvOrders;
    private Panel pnlBottom;
    private Button btnNew, btnView, btnConfirm, btnCancelOrder, btnDelete, btnRefresh;
    private Label lblCount;
}
