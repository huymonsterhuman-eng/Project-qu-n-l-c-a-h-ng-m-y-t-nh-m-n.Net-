namespace QLCuaHangMayTinh.UI;

partial class frmCategory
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
        lblSearch = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnReset = new Button();
        dgvCategories = new DataGridView();
        pnlBottom = new Panel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        lblCount = new Label();
        pnlTop.SuspendLayout();
        grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(grpFilter);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(700, 70);
        pnlTop.TabIndex = 2;
        // 
        // grpFilter
        // 
        grpFilter.Controls.Add(lblSearch);
        grpFilter.Controls.Add(txtSearch);
        grpFilter.Controls.Add(btnSearch);
        grpFilter.Controls.Add(btnReset);
        grpFilter.Dock = DockStyle.Fill;
        grpFilter.Location = new Point(0, 0);
        grpFilter.Name = "grpFilter";
        grpFilter.Size = new Size(700, 70);
        grpFilter.TabIndex = 0;
        grpFilter.TabStop = false;
        grpFilter.Text = "Tìm kiếm";
        grpFilter.Enter += grpFilter_Enter;
        // 
        // lblSearch
        // 
        lblSearch.Font = new Font("Segoe UI", 10F);
        lblSearch.Location = new Point(8, 28);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(36, 24);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Tìm:";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(48, 26);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Tên / Mô tả";
        txtSearch.Size = new Size(220, 25);
        txtSearch.TabIndex = 1;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(33, 150, 243);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(278, 26);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(60, 26);
        btnSearch.TabIndex = 2;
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
        btnReset.Location = new Point(346, 26);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(50, 26);
        btnReset.TabIndex = 3;
        btnReset.Text = "Xoá";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        // 
        // dgvCategories
        // 
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.BorderStyle = BorderStyle.None;
        dgvCategories.ColumnHeadersHeight = 32;
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.Font = new Font("Segoe UI", 9F);
        dgvCategories.Location = new Point(0, 70);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.RowTemplate.Height = 28;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(700, 362);
        dgvCategories.TabIndex = 0;
        // 
        // pnlBottom
        // 
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(btnAdd);
        pnlBottom.Controls.Add(btnEdit);
        pnlBottom.Controls.Add(btnDelete);
        pnlBottom.Controls.Add(lblCount);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 432);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(700, 48);
        pnlBottom.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(33, 150, 243);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(8, 8);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(110, 32);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "+ Thêm";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = Color.FromArgb(255, 152, 0);
        btnEdit.Cursor = Cursors.Hand;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Segoe UI", 9.5F);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(126, 8);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(110, 32);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "✎ Sửa";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(244, 67, 54);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(244, 8);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(110, 32);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "✖ Xóa";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // lblCount
        // 
        lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray;
        lblCount.Location = new Point(362, 8);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(130, 32);
        lblCount.TabIndex = 3;
        // 
        // frmCategory
        // 
        BackColor = Color.FromArgb(245, 245, 245);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(700, 480);
        Controls.Add(dgvCategories);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 10F);
        Name = "frmCategory";
        Text = "Quản lý Danh Mục";
        Load += frmCategory_Load;
        pnlTop.ResumeLayout(false);
        grpFilter.ResumeLayout(false);
        grpFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private GroupBox grpFilter;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch, btnReset;
    private DataGridView dgvCategories;
    private Panel pnlBottom;
    private Button btnAdd, btnEdit, btnDelete;
    private Label lblCount;
}
