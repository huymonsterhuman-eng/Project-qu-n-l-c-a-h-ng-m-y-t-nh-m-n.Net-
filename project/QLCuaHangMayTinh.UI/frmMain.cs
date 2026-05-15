namespace QLCuaHangMayTinh.UI;

public partial class frmMain : Form
{
    private Form? _activeChild;

    public frmMain()
    {
        InitializeComponent();
    }

    private void frmMain_Load(object sender, EventArgs e)
    {
        var user = SessionManager.CurrentUser!;
        lblUserName.Text = user.FullName;
        lblUserRole.Text = user.Role == "Admin" ? "Quản trị viên" : "Nhân viên";

        // Ẩn menu chỉ dành cho Admin
        if (!SessionManager.IsAdmin)
        {
            btnCategory.Visible    = false;
            btnSupplier.Visible    = false;
            btnReport.Visible      = false;
            btnUserManage.Visible  = false;
        }

        ShowDashboard();
    }

    private void ShowDashboard()
    {
        ClearContent();
        var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 245, 245) };

        var lbl = new Label
        {
            Text      = $"Chào mừng, {SessionManager.CurrentUser!.FullName}!",
            Font      = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 95),
            AutoSize  = true,
            Location  = new Point(40, 40)
        };

        var lblSub = new Label
        {
            Text      = "Chọn chức năng từ menu bên trái để bắt đầu.",
            Font      = new Font("Segoe UI", 11F),
            ForeColor = Color.Gray,
            AutoSize  = true,
            Location  = new Point(40, 90)
        };

        pnl.Controls.Add(lbl);
        pnl.Controls.Add(lblSub);
        pnlContent.Controls.Add(pnl);
    }

    private void LoadForm(Form form)
    {
        ClearContent();
        _activeChild = form;
        form.TopLevel        = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock            = DockStyle.Fill;
        pnlContent.Controls.Add(form);
        form.Show();
    }

    private void ClearContent()
    {
        _activeChild?.Close();
        pnlContent.Controls.Clear();
    }

    // --- Sidebar button events ---

    private void btnDashboard_Click(object sender, EventArgs e)  => ShowDashboard();
    private void btnProduct_Click(object sender, EventArgs e)     => LoadForm(new frmProduct());
    private void btnCategory_Click(object sender, EventArgs e)    => LoadForm(new frmCategory());
    private void btnSupplier_Click(object sender, EventArgs e)    => LoadForm(new frmSupplier());
    private void btnImport_Click(object sender, EventArgs e)      => LoadForm(new frmImportOrder());
    private void btnExport_Click(object sender, EventArgs e)      => LoadForm(new frmExportOrder());
    private void btnOrder_Click(object sender, EventArgs e)       => LoadForm(new frmOrder());
    private void btnInventory_Click(object sender, EventArgs e)   => LoadForm(new frmInventory());
    private void btnReport_Click(object sender, EventArgs e)      => LoadForm(new frmReport());
    private void btnUserManage_Click(object sender, EventArgs e)  => LoadForm(new frmUserManagement());

    private void btnLogout_Click(object sender, EventArgs e)
    {
        var result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes) return;

        SessionManager.CurrentUser = null;
        new frmLogin().Show();
        this.Close();
    }

    private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (SessionManager.CurrentUser == null)
            return;
        Application.Exit();
    }
}
