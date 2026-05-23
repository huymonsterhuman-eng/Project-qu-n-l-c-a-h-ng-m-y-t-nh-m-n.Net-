namespace QLCuaHangMayTinh.UI;

partial class frmUserManagement
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop       = new Panel();
        grpFilter    = new GroupBox();
        lblSearch    = new Label();
        txtSearch    = new TextBox();
        lblRole      = new Label();
        cmbRole      = new ComboBox();
        btnSearch    = new Button();
        btnReset     = new Button();
        dgvUsers     = new DataGridView();
        pnlBottom    = new Panel();
        btnAdd       = new Button();
        btnEdit      = new Button();
        btnToggle    = new Button();
        btnResetPwd  = new Button();
        btnDelete    = new Button();
        lblCount     = new Label();
        btnRefresh   = new Button();

        pnlTop.SuspendLayout(); grpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize  = new Size(980, 580);
        BackColor   = Color.FromArgb(245, 245, 245);
        Font        = f; Text = "Quản lý Người Dùng";
        Load       += new EventHandler(frmUserManagement_Load);

        pnlTop.Dock = DockStyle.Top; pnlTop.Height = 72;
        pnlTop.Padding = new Padding(8, 4, 8, 4);
        pnlTop.Controls.Add(grpFilter);

        grpFilter.Text = "Tìm kiếm"; grpFilter.Dock = DockStyle.Fill;
        grpFilter.Padding = new Padding(6, 2, 6, 2);

        lblSearch.Text = "Tìm:"; lblSearch.Size = new Size(36, 24);
        lblSearch.Location = new Point(8, 28); lblSearch.Font = f;
        txtSearch.Size = new Size(200, 26); txtSearch.Location = new Point(48, 26);
        txtSearch.Font = f; txtSearch.PlaceholderText = "Username / Họ tên";

        lblRole.Text = "Role:"; lblRole.Size = new Size(42, 24);
        lblRole.Location = new Point(260, 28); lblRole.Font = f;
        cmbRole.Items.AddRange(new object[] { "-- Tất cả --", "Admin", "Staff" });
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Size = new Size(110, 26); cmbRole.Location = new Point(306, 26);
        cmbRole.SelectedIndex = 0; cmbRole.Font = f;

        btnSearch.Text = "Lọc"; btnSearch.Size = new Size(60, 26);
        btnSearch.Location = new Point(428, 26);
        btnSearch.BackColor = Color.FromArgb(33, 150, 243); btnSearch.ForeColor = Color.White;
        btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Cursor = Cursors.Hand; btnSearch.Click += new EventHandler(btnSearch_Click);

        btnReset.Text = "Xoá"; btnReset.Size = new Size(50, 26);
        btnReset.Location = new Point(496, 26);
        btnReset.BackColor = Color.FromArgb(158, 158, 158); btnReset.ForeColor = Color.White;
        btnReset.FlatStyle = FlatStyle.Flat; btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Cursor = Cursors.Hand; btnReset.Click += new EventHandler(btnReset_Click);

        grpFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblRole, cmbRole, btnSearch, btnReset });

        dgvUsers.Dock = DockStyle.Fill; dgvUsers.ReadOnly = true;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.MultiSelect = false; dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false; dgvUsers.AutoGenerateColumns = false;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = Color.White; dgvUsers.BorderStyle = BorderStyle.None;
        dgvUsers.RowHeadersVisible = false; dgvUsers.Font = new Font("Segoe UI", 9F);
        dgvUsers.ColumnHeadersHeight = 32; dgvUsers.RowTemplate.Height = 28;

        dgvUsers.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Username", DataPropertyName = "Username", HeaderText = "Tài khoản",   Width = 130, FillWeight = 15 },
            new DataGridViewTextBoxColumn { Name = "FullName", DataPropertyName = "FullName", HeaderText = "Họ tên",      FillWeight = 30 },
            new DataGridViewTextBoxColumn { Name = "Role",     DataPropertyName = "Role",     HeaderText = "Vai trò",     Width = 100, FillWeight = 12 },
            new DataGridViewCheckBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Hoạt động",  Width = 90,  FillWeight = 10 },
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt", DataPropertyName = "CreatedAt", HeaderText = "Ngày tạo", Width = 130, FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            }
        );

        pnlBottom.Dock = DockStyle.Bottom; pnlBottom.Height = 52;
        pnlBottom.BackColor = Color.White;

        btnAdd.Text = "+ Thêm user"; btnAdd.Size = new Size(110, 34); btnAdd.Location = new Point(8, 9);
        btnAdd.BackColor = Color.FromArgb(33, 150, 243); btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat; btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Font = new Font("Segoe UI", 9.5F); btnAdd.Cursor = Cursors.Hand;
        btnAdd.Click += new EventHandler(btnAdd_Click);

        btnEdit.Text = "✎ Sửa"; btnEdit.Size = new Size(110, 34); btnEdit.Location = new Point(126, 9);
        btnEdit.BackColor = Color.FromArgb(255, 152, 0); btnEdit.ForeColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat; btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.Font = new Font("Segoe UI", 9.5F); btnEdit.Cursor = Cursors.Hand;
        btnEdit.Click += new EventHandler(btnEdit_Click);

        btnToggle.Text = "⊘ Đổi trạng thái"; btnToggle.Size = new Size(110, 34); btnToggle.Location = new Point(244, 9);
        btnToggle.BackColor = Color.FromArgb(244, 67, 54); btnToggle.ForeColor = Color.White;
        btnToggle.FlatStyle = FlatStyle.Flat; btnToggle.FlatAppearance.BorderSize = 0;
        btnToggle.Font = new Font("Segoe UI", 9.5F); btnToggle.Cursor = Cursors.Hand;
        btnToggle.Click += new EventHandler(btnToggle_Click);

        btnResetPwd.Text = "🔑 Đặt lại MK"; btnResetPwd.Size = new Size(110, 34); btnResetPwd.Location = new Point(362, 9);
        btnResetPwd.BackColor = Color.FromArgb(96, 125, 139); btnResetPwd.ForeColor = Color.White;
        btnResetPwd.FlatStyle = FlatStyle.Flat; btnResetPwd.FlatAppearance.BorderSize = 0;
        btnResetPwd.Font = new Font("Segoe UI", 9.5F); btnResetPwd.Cursor = Cursors.Hand;
        btnResetPwd.Click += new EventHandler(btnResetPwd_Click);

        btnDelete.Text = "🗑 Xóa"; btnDelete.Size = new Size(100, 34); btnDelete.Location = new Point(480, 9);
        btnDelete.BackColor = Color.FromArgb(211, 47, 47); btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat; btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Font = new Font("Segoe UI", 9.5F); btnDelete.Cursor = Cursors.Hand;
        btnDelete.Click += new EventHandler(btnDelete_Click);

        lblCount.Text = ""; lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray; lblCount.Size = new Size(150, 34);
        lblCount.Location = new Point(590, 17);

        btnRefresh.Text = "↻ Làm mới"; btnRefresh.Size = new Size(100, 34);
        btnRefresh.Location = new Point(872, 9);
        btnRefresh.BackColor = Color.FromArgb(96, 125, 139); btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat; btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Font = new Font("Segoe UI", 9.5F); btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.Click += new EventHandler(btnRefresh_Click);

        pnlBottom.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnToggle, btnResetPwd, btnDelete, lblCount, btnRefresh });

        Controls.Add(dgvUsers); Controls.Add(pnlBottom); Controls.Add(pnlTop);

        pnlTop.ResumeLayout(false); grpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlTop; private GroupBox grpFilter;
    private Label lblSearch; private TextBox txtSearch;
    private Label lblRole;   private ComboBox cmbRole;
    private Button btnSearch, btnReset;
    private DataGridView dgvUsers;
    private Panel pnlBottom;
    private Button btnAdd, btnEdit, btnToggle, btnResetPwd, btnDelete, btnRefresh;
    private Label lblCount;
}
