namespace QLCuaHangMayTinh.UI;

partial class frmMain
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSidebar   = new Panel();
        pnlContent   = new Panel();
        pnlUserInfo  = new Panel();
        lblAppTitle  = new Label();
        lblUserName  = new Label();
        lblUserRole  = new Label();
        btnDashboard = new Button();
        btnProduct   = new Button();
        btnCategory  = new Button();
        btnSupplier  = new Button();
        btnImport    = new Button();
        btnExport    = new Button();
        btnOrder     = new Button();
        btnInventory = new Button();
        btnReport    = new Button();
        btnUserManage = new Button();
        btnLogout    = new Button();

        pnlSidebar.SuspendLayout();
        pnlUserInfo.SuspendLayout();
        SuspendLayout();

        var sidebarColor = Color.FromArgb(30, 58, 95);
        var sidebarHover = Color.FromArgb(21, 101, 192);

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize    = new Size(1200, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Text          = "Quản Lý Cửa Hàng Máy Tính";
        Font          = new Font("Segoe UI", 10F);
        BackColor     = Color.FromArgb(245, 245, 245);
        Load         += new EventHandler(frmMain_Load);
        FormClosed   += new FormClosedEventHandler(frmMain_FormClosed);

        // pnlSidebar
        pnlSidebar.BackColor = sidebarColor;
        pnlSidebar.Dock      = DockStyle.Left;
        pnlSidebar.Width     = 210;
        pnlSidebar.Padding   = new Padding(0);

        // lblAppTitle
        lblAppTitle.Text      = "QL CỬA HÀNG\nMÁY TÍNH";
        lblAppTitle.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblAppTitle.Dock      = DockStyle.Top;
        lblAppTitle.Height    = 64;
        lblAppTitle.BackColor = Color.FromArgb(15, 40, 70);

        // pnlUserInfo
        pnlUserInfo.BackColor = Color.FromArgb(20, 50, 85);
        pnlUserInfo.Dock      = DockStyle.Top;
        pnlUserInfo.Height    = 60;
        pnlUserInfo.Padding   = new Padding(12, 8, 8, 8);

        lblUserName.Text      = "";
        lblUserName.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUserName.ForeColor = Color.White;
        lblUserName.Dock      = DockStyle.Top;
        lblUserName.Height    = 22;

        lblUserRole.Text      = "";
        lblUserRole.Font      = new Font("Segoe UI", 8.5F);
        lblUserRole.ForeColor = Color.FromArgb(180, 200, 220);
        lblUserRole.Dock      = DockStyle.Top;
        lblUserRole.Height    = 18;

        pnlUserInfo.Controls.Add(lblUserRole);
        pnlUserInfo.Controls.Add(lblUserName);

        // Sidebar nav buttons
        SetupSidebarButton(btnDashboard, "🏠  Trang chủ",     sidebarColor, sidebarHover, btnDashboard_Click);
        SetupSidebarButton(btnProduct,   "📦  Sản phẩm",      sidebarColor, sidebarHover, btnProduct_Click);
        SetupSidebarButton(btnCategory,  "📂  Danh mục",      sidebarColor, sidebarHover, btnCategory_Click);
        SetupSidebarButton(btnSupplier,  "🏭  Nhà cung cấp",  sidebarColor, sidebarHover, btnSupplier_Click);
        SetupSidebarButton(btnImport,    "📥  Nhập kho",      sidebarColor, sidebarHover, btnImport_Click);
        SetupSidebarButton(btnExport,    "📤  Xuất kho",      sidebarColor, sidebarHover, btnExport_Click);
        SetupSidebarButton(btnOrder,     "🛒  Đơn hàng",      sidebarColor, sidebarHover, btnOrder_Click);
        SetupSidebarButton(btnInventory, "📊  Tồn kho",       sidebarColor, sidebarHover, btnInventory_Click);
        SetupSidebarButton(btnReport,    "📈  Báo cáo",       sidebarColor, sidebarHover, btnReport_Click);
        SetupSidebarButton(btnUserManage,"👤  Người dùng",    sidebarColor, sidebarHover, btnUserManage_Click);

        // btnLogout — at bottom
        btnLogout.Text      = "⏻  Đăng xuất";
        btnLogout.Font      = new Font("Segoe UI", 10F);
        btnLogout.ForeColor = Color.FromArgb(255, 180, 180);
        btnLogout.BackColor = sidebarColor;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Dock      = DockStyle.Bottom;
        btnLogout.Height    = 44;
        btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        btnLogout.Padding   = new Padding(20, 0, 0, 0);
        btnLogout.Cursor    = Cursors.Hand;
        btnLogout.Click    += new EventHandler(btnLogout_Click);

        pnlSidebar.Controls.Add(btnUserManage);
        pnlSidebar.Controls.Add(btnReport);
        pnlSidebar.Controls.Add(btnInventory);
        pnlSidebar.Controls.Add(btnOrder);
        pnlSidebar.Controls.Add(btnExport);
        pnlSidebar.Controls.Add(btnImport);
        pnlSidebar.Controls.Add(btnSupplier);
        pnlSidebar.Controls.Add(btnCategory);
        pnlSidebar.Controls.Add(btnProduct);
        pnlSidebar.Controls.Add(btnDashboard);
        pnlSidebar.Controls.Add(pnlUserInfo);
        pnlSidebar.Controls.Add(lblAppTitle);
        pnlSidebar.Controls.Add(btnLogout);

        // pnlContent
        pnlContent.Dock      = DockStyle.Fill;
        pnlContent.BackColor = Color.FromArgb(245, 245, 245);
        pnlContent.Padding   = new Padding(12);

        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);

        pnlUserInfo.ResumeLayout(false);
        pnlSidebar.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void SetupSidebarButton(Button btn, string text, Color bg, Color hover, EventHandler handler)
    {
        btn.Text      = text;
        btn.Font      = new Font("Segoe UI", 10F);
        btn.ForeColor = Color.White;
        btn.BackColor = bg;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize      = 0;
        btn.FlatAppearance.MouseOverBackColor = hover;
        btn.Dock      = DockStyle.Top;
        btn.Height    = 44;
        btn.TextAlign = ContentAlignment.MiddleLeft;
        btn.Padding   = new Padding(20, 0, 0, 0);
        btn.Cursor    = Cursors.Hand;
        btn.Click    += handler;
    }

    private Panel  pnlSidebar;
    private Panel  pnlContent;
    private Panel  pnlUserInfo;
    private Label  lblAppTitle;
    private Label  lblUserName;
    private Label  lblUserRole;
    private Button btnDashboard;
    private Button btnProduct;
    private Button btnCategory;
    private Button btnSupplier;
    private Button btnImport;
    private Button btnExport;
    private Button btnOrder;
    private Button btnInventory;
    private Button btnReport;
    private Button btnUserManage;
    private Button btnLogout;
}
