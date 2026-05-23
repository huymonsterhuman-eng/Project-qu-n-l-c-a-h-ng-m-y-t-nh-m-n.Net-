namespace QLCuaHangMayTinh.UI;

partial class frmProduct
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop        = new Panel();
        grpFilter     = new GroupBox();
        lblSearch     = new Label();
        txtSearch     = new TextBox();
        lblCategory   = new Label();
        cmbCategory   = new ComboBox();
        btnSearch        = new Button();
        btnReset         = new Button();
        chkShowInactive  = new CheckBox();
        dgvProducts      = new DataGridView();
        pnlBottom     = new Panel();
        btnAdd        = new Button();
        btnEdit       = new Button();
        btnDeactivate = new Button();
        btnDelete     = new Button();
        btnRefresh    = new Button();
        lblCount      = new Label();

        pnlTop.SuspendLayout();
        grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize  = new Size(980, 620);
        BackColor   = Color.FromArgb(245, 245, 245);
        Font        = new Font("Segoe UI", 10F);
        Text        = "Quản lý Sản phẩm";
        Load       += new EventHandler(frmProduct_Load);

        // pnlTop
        pnlTop.Dock    = DockStyle.Top;
        pnlTop.Height  = 72;
        pnlTop.Padding = new Padding(8, 4, 8, 4);
        pnlTop.Controls.Add(grpFilter);

        // grpFilter
        grpFilter.Text    = "Tìm kiếm & Lọc";
        grpFilter.Dock    = DockStyle.Fill;
        grpFilter.Padding = new Padding(8, 4, 8, 4);
        grpFilter.Font    = new Font("Segoe UI", 9.5F);

        lblSearch.Text     = "Tìm kiếm:";
        lblSearch.Size     = new Size(70, 24);
        lblSearch.Location = new Point(10, 26);
        lblSearch.TextAlign = ContentAlignment.MiddleLeft;

        txtSearch.Size     = new Size(220, 28);
        txtSearch.Location = new Point(84, 24);
        txtSearch.Font     = new Font("Segoe UI", 10F);
        txtSearch.KeyDown += new KeyEventHandler(txtSearch_KeyDown);

        lblCategory.Text     = "Danh mục:";
        lblCategory.Size     = new Size(74, 24);
        lblCategory.Location = new Point(316, 26);
        lblCategory.TextAlign = ContentAlignment.MiddleLeft;

        cmbCategory.Size          = new Size(180, 28);
        cmbCategory.Location      = new Point(394, 24);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font          = new Font("Segoe UI", 10F);

        btnSearch.Text      = "Tìm kiếm";
        btnSearch.Size      = new Size(90, 28);
        btnSearch.Location  = new Point(586, 24);
        btnSearch.BackColor = Color.FromArgb(33, 150, 243);
        btnSearch.ForeColor = Color.White;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Cursor    = Cursors.Hand;
        btnSearch.Click    += new EventHandler(btnSearch_Click);

        btnReset.Text      = "Đặt lại";
        btnReset.Size      = new Size(80, 28);
        btnReset.Location  = new Point(684, 24);
        btnReset.BackColor = Color.FromArgb(158, 158, 158);
        btnReset.ForeColor = Color.White;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Cursor    = Cursors.Hand;
        btnReset.Click    += new EventHandler(btnReset_Click);

        chkShowInactive.Text             = "Hiển thị SP ngưng KD";
        chkShowInactive.Font             = new Font("Segoe UI", 9.5F);
        chkShowInactive.Location         = new Point(774, 27);
        chkShowInactive.AutoSize         = true;
        chkShowInactive.Checked          = false;
        chkShowInactive.CheckedChanged  += new EventHandler(chkShowInactive_CheckedChanged);

        grpFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblCategory, cmbCategory, btnSearch, btnReset, chkShowInactive });

        // dgvProducts
        dgvProducts.Dock                  = DockStyle.Fill;
        dgvProducts.ReadOnly              = true;
        dgvProducts.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.MultiSelect           = false;
        dgvProducts.AllowUserToAddRows    = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.AutoGenerateColumns   = false;
        dgvProducts.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.BackgroundColor       = Color.White;
        dgvProducts.BorderStyle           = BorderStyle.None;
        dgvProducts.RowHeadersVisible     = false;
        dgvProducts.Font                  = new Font("Segoe UI", 9F);
        dgvProducts.ColumnHeadersHeight   = 32;
        dgvProducts.RowTemplate.Height    = 28;
        dgvProducts.CellDoubleClick      += new DataGridViewCellEventHandler(dgvProducts_CellDoubleClick);
        dgvProducts.SelectionChanged     += new EventHandler(dgvProducts_SelectionChanged);

        // DataGridView columns
        dgvProducts.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "ProductCode",  DataPropertyName = "ProductCode",  HeaderText = "Mã SP",         Width = 100, FillWeight = 10 },
            new DataGridViewTextBoxColumn { Name = "Name",         DataPropertyName = "Name",         HeaderText = "Tên sản phẩm",  FillWeight = 30 },
            new DataGridViewTextBoxColumn { Name = "Brand",        DataPropertyName = "Brand",        HeaderText = "Thương hiệu",   Width = 120, FillWeight = 12 },
            new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Danh mục",      Width = 130, FillWeight = 14 },
            new DataGridViewTextBoxColumn { Name = "Unit",         DataPropertyName = "Unit",         HeaderText = "ĐVT",           Width = 60,  FillWeight = 6 },
            new DataGridViewTextBoxColumn
            {
                Name = "SellPrice", DataPropertyName = "SellPrice", HeaderText = "Giá bán", Width = 130, FillWeight = 13,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "StockQty", DataPropertyName = "StockQty", HeaderText = "Tồn kho", Width = 80, FillWeight = 8,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewCheckBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Hoạt động", Width = 80, FillWeight = 8 }
        );

        // pnlBottom
        pnlBottom.Dock    = DockStyle.Bottom;
        pnlBottom.Height  = 52;
        pnlBottom.Padding = new Padding(8, 8, 8, 8);
        pnlBottom.BackColor = Color.White;

        btnAdd.Text      = "+ Thêm";
        btnAdd.Size      = new Size(90, 34);
        btnAdd.Location  = new Point(8, 9);
        btnAdd.BackColor = Color.FromArgb(33, 150, 243);
        btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.Cursor    = Cursors.Hand;
        btnAdd.Click    += new EventHandler(btnAdd_Click);

        btnEdit.Text      = "✏ Sửa";
        btnEdit.Size      = new Size(90, 34);
        btnEdit.Location  = new Point(106, 9);
        btnEdit.BackColor = Color.FromArgb(255, 152, 0);
        btnEdit.ForeColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.Font      = new Font("Segoe UI", 10F);
        btnEdit.Cursor    = Cursors.Hand;
        btnEdit.Click    += new EventHandler(btnEdit_Click);

        btnDeactivate.Text      = "⊘ Vô hiệu";
        btnDeactivate.Size      = new Size(100, 34);
        btnDeactivate.Location  = new Point(204, 9);
        btnDeactivate.BackColor = Color.FromArgb(244, 67, 54);
        btnDeactivate.ForeColor = Color.White;
        btnDeactivate.FlatStyle = FlatStyle.Flat;
        btnDeactivate.FlatAppearance.BorderSize = 0;
        btnDeactivate.Font      = new Font("Segoe UI", 10F);
        btnDeactivate.Cursor    = Cursors.Hand;
        btnDeactivate.Click    += new EventHandler(btnDeactivate_Click);

        btnDelete.Text      = "🗑 Xóa";
        btnDelete.Size      = new Size(90, 34);
        btnDelete.Location  = new Point(312, 9);
        btnDelete.BackColor = Color.FromArgb(183, 28, 28);
        btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Font      = new Font("Segoe UI", 10F);
        btnDelete.Cursor    = Cursors.Hand;
        btnDelete.Click    += new EventHandler(btnDelete_Click);

        lblCount.Text      = "";
        lblCount.Font      = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray;
        lblCount.Size      = new Size(200, 34);
        lblCount.Location  = new Point(410, 14);
        lblCount.TextAlign = ContentAlignment.MiddleLeft;

        btnRefresh.Text      = "↻ Làm mới";
        btnRefresh.Size      = new Size(100, 34);
        btnRefresh.Location  = new Point(860, 9);
        btnRefresh.BackColor = Color.FromArgb(96, 125, 139);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Font      = new Font("Segoe UI", 10F);
        btnRefresh.Cursor    = Cursors.Hand;
        btnRefresh.Click    += new EventHandler(btnRefresh_Click);

        pnlBottom.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate, btnDelete, lblCount, btnRefresh });

        Controls.Add(dgvProducts);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);

        pnlTop.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel          pnlTop;
    private GroupBox       grpFilter;
    private Label          lblSearch;
    private TextBox        txtSearch;
    private Label          lblCategory;
    private ComboBox       cmbCategory;
    private Button         btnSearch;
    private Button         btnReset;
    private CheckBox       chkShowInactive;
    private DataGridView   dgvProducts;
    private Panel          pnlBottom;
    private Button         btnAdd;
    private Button         btnEdit;
    private Button         btnDeactivate;
    private Button         btnDelete;
    private Button         btnRefresh;
    private Label          lblCount;
}
