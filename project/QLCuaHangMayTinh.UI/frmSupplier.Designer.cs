namespace QLCuaHangMayTinh.UI;

partial class frmSupplier
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        splitMain      = new SplitContainer();
        pnlTopLeft     = new Panel();
        grpFilter      = new GroupBox();
        txtSearch      = new TextBox();
        lblSearch      = new Label();
        btnSearch      = new Button();
        btnReset       = new Button();
        dgvSuppliers   = new DataGridView();
        pnlActLeft     = new Panel();
        btnAdd         = new Button();
        btnEdit        = new Button();
        btnDeactivate  = new Button();
        btnDelete      = new Button();
        lblTitle2      = new Label();
        dgvHistory     = new DataGridView();
        lblCount       = new Label();

        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout(); splitMain.Panel2.SuspendLayout();
        pnlTopLeft.SuspendLayout(); grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
        pnlActLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize  = new Size(1100, 620);
        BackColor   = Color.FromArgb(245, 245, 245);
        Font        = f; Text = "Quản lý Nhà Cung Cấp";
        Load       += new EventHandler(frmSupplier_Load);

        // SplitContainer
        splitMain.Dock = DockStyle.Fill; splitMain.SplitterDistance = 520;
        splitMain.Panel1.BackColor = Color.FromArgb(245, 245, 245);
        splitMain.Panel2.BackColor = Color.FromArgb(245, 245, 245);

        // Left panel top
        pnlTopLeft.Dock = DockStyle.Top; pnlTopLeft.Height = 70;
        pnlTopLeft.Controls.Add(grpFilter);
        grpFilter.Text = "Tìm kiếm"; grpFilter.Dock = DockStyle.Fill;

        lblSearch.Text = "Tìm:"; lblSearch.Size = new Size(36, 24);
        lblSearch.Location = new Point(8, 28); lblSearch.Font = f;
        txtSearch.Size = new Size(200, 26); txtSearch.Location = new Point(48, 26);
        txtSearch.Font = f; txtSearch.PlaceholderText = "Tên / SĐT / Email";

        btnSearch.Text = "Lọc"; btnSearch.Size = new Size(60, 26);
        btnSearch.Location = new Point(258, 26);
        btnSearch.BackColor = Color.FromArgb(33, 150, 243); btnSearch.ForeColor = Color.White;
        btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Cursor = Cursors.Hand; btnSearch.Click += new EventHandler(btnSearch_Click);

        btnReset.Text = "Xoá"; btnReset.Size = new Size(50, 26);
        btnReset.Location = new Point(326, 26);
        btnReset.BackColor = Color.FromArgb(158, 158, 158); btnReset.ForeColor = Color.White;
        btnReset.FlatStyle = FlatStyle.Flat; btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Cursor = Cursors.Hand; btnReset.Click += new EventHandler(btnReset_Click);

        grpFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch, btnReset });

        // DataGridView suppliers
        dgvSuppliers.Dock = DockStyle.Fill; dgvSuppliers.ReadOnly = true;
        dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSuppliers.MultiSelect = false; dgvSuppliers.AllowUserToAddRows = false;
        dgvSuppliers.AllowUserToDeleteRows = false; dgvSuppliers.AutoGenerateColumns = false;
        dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSuppliers.BackgroundColor = Color.White; dgvSuppliers.BorderStyle = BorderStyle.None;
        dgvSuppliers.RowHeadersVisible = false; dgvSuppliers.Font = new Font("Segoe UI", 9F);
        dgvSuppliers.ColumnHeadersHeight = 32; dgvSuppliers.RowTemplate.Height = 28;
        dgvSuppliers.SelectionChanged += new EventHandler(dgvSuppliers_SelectionChanged);

        dgvSuppliers.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Name",          DataPropertyName = "Name",          HeaderText = "Tên NCC",       FillWeight = 30 },
            new DataGridViewTextBoxColumn { Name = "Phone",         DataPropertyName = "Phone",         HeaderText = "SĐT",           Width = 110, FillWeight = 14 },
            new DataGridViewTextBoxColumn { Name = "Email",         DataPropertyName = "Email",         HeaderText = "Email",         FillWeight = 22 },
            new DataGridViewTextBoxColumn { Name = "ContactPerson", DataPropertyName = "ContactPerson", HeaderText = "Người liên hệ", FillWeight = 20 },
            new DataGridViewCheckBoxColumn { Name = "IsActive",     DataPropertyName = "IsActive",      HeaderText = "Hoạt động",     Width = 80, FillWeight = 10 }
        );

        // Bottom action bar (left panel)
        pnlActLeft.Dock = DockStyle.Bottom; pnlActLeft.Height = 48;
        pnlActLeft.BackColor = Color.White;

        btnAdd.Text = "+ Thêm NCC"; btnAdd.Size = new Size(110, 32); btnAdd.Location = new Point(8, 8);
        btnAdd.BackColor = Color.FromArgb(33, 150, 243); btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Font = new Font("Segoe UI", 9.5F); btnAdd.Cursor = Cursors.Hand;
        btnAdd.Click += new EventHandler(btnAdd_Click);

        btnEdit.Text = "✎ Sửa"; btnEdit.Size = new Size(110, 32); btnEdit.Location = new Point(126, 8);
        btnEdit.BackColor = Color.FromArgb(255, 152, 0); btnEdit.ForeColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.Font = new Font("Segoe UI", 9.5F); btnEdit.Cursor = Cursors.Hand;
        btnEdit.Click += new EventHandler(btnEdit_Click);

        btnDeactivate.Text = "⊘ Vô hiệu"; btnDeactivate.Size = new Size(110, 32); btnDeactivate.Location = new Point(244, 8);
        btnDeactivate.BackColor = Color.FromArgb(244, 67, 54); btnDeactivate.ForeColor = Color.White;
        btnDeactivate.FlatStyle = FlatStyle.Flat; btnDeactivate.FlatAppearance.BorderSize = 0;
        btnDeactivate.Font = new Font("Segoe UI", 9.5F); btnDeactivate.Cursor = Cursors.Hand;
        btnDeactivate.Click += new EventHandler(btnDeactivate_Click);

        btnDelete.Text = "✖ Xóa"; btnDelete.Size = new Size(100, 32); btnDelete.Location = new Point(362, 8);
        btnDelete.BackColor = Color.FromArgb(183, 28, 28); btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Font = new Font("Segoe UI", 9.5F); btnDelete.Cursor = Cursors.Hand;
        btnDelete.Click += new EventHandler(btnDelete_Click);

        lblCount.Text = ""; lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray; lblCount.Size = new Size(52, 32);
        lblCount.Location = new Point(470, 8);

        pnlActLeft.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate, btnDelete, lblCount });

        splitMain.Panel1.Controls.AddRange(new Control[] { dgvSuppliers, pnlActLeft, pnlTopLeft });

        // Right panel — import history
        lblTitle2.Text = "Lịch sử nhập kho theo NCC";
        lblTitle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitle2.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle2.Dock = DockStyle.Top; lblTitle2.Height = 36;
        lblTitle2.Padding = new Padding(8, 8, 0, 0);

        dgvHistory.Dock = DockStyle.Fill; dgvHistory.ReadOnly = true;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.MultiSelect = false; dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false; dgvHistory.AutoGenerateColumns = false;
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistory.BackgroundColor = Color.White; dgvHistory.BorderStyle = BorderStyle.None;
        dgvHistory.RowHeadersVisible = false; dgvHistory.Font = new Font("Segoe UI", 9F);
        dgvHistory.ColumnHeadersHeight = 32; dgvHistory.RowTemplate.Height = 28;

        dgvHistory.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "ImportCode",        DataPropertyName = "ImportCode",        HeaderText = "Mã phiếu",   Width = 130, FillWeight = 18 },
            new DataGridViewTextBoxColumn { Name = "CreatedByFullName", DataPropertyName = "CreatedByFullName", HeaderText = "Người tạo",  FillWeight = 22 },
            new DataGridViewTextBoxColumn
            {
                Name = "ImportDate", DataPropertyName = "ImportDate", HeaderText = "Ngày nhập", Width = 130, FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount", DataPropertyName = "TotalAmount", HeaderText = "Tổng tiền", Width = 130, FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Trạng thái", Width = 100, FillWeight = 14 }
        );

        splitMain.Panel2.Controls.AddRange(new Control[] { dgvHistory, lblTitle2 });

        Controls.Add(splitMain);

        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.Panel1.ResumeLayout(false); splitMain.Panel2.ResumeLayout(false);
        pnlTopLeft.ResumeLayout(false); grpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
        pnlActLeft.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        ResumeLayout(false);
    }

    private SplitContainer splitMain;
    private Panel pnlTopLeft;  private GroupBox grpFilter;
    private Label lblSearch;   private TextBox txtSearch;
    private Button btnSearch, btnReset;
    private DataGridView dgvSuppliers;
    private Panel pnlActLeft;
    private Button btnAdd, btnEdit, btnDeactivate, btnDelete;
    private Label lblCount;
    private Label lblTitle2;
    private DataGridView dgvHistory;
}
