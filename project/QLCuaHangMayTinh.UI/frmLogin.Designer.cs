namespace QLCuaHangMayTinh.UI;

partial class frmLogin
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle      = new Label();
        lblUsername   = new Label();
        lblPassword   = new Label();
        txtUsername   = new TextBox();
        txtPassword   = new TextBox();
        btnLogin      = new Button();
        btnExit       = new Button();
        pnlMain       = new Panel();
        lblAppName    = new Label();

        pnlMain.SuspendLayout();
        SuspendLayout();

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize      = new Size(420, 340);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        StartPosition   = FormStartPosition.CenterScreen;
        Text            = "Đăng Nhập — QL Cửa Hàng Máy Tính";
        BackColor       = Color.FromArgb(245, 245, 245);
        Font            = new Font("Segoe UI", 10F);

        // lblAppName
        lblAppName.Text      = "QUẢN LÝ CỬA HÀNG MÁY TÍNH";
        lblAppName.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAppName.ForeColor = Color.FromArgb(30, 58, 95);
        lblAppName.TextAlign = ContentAlignment.MiddleCenter;
        lblAppName.Size      = new Size(380, 36);
        lblAppName.Location  = new Point(20, 24);

        // lblTitle
        lblTitle.Text      = "Vui lòng đăng nhập để tiếp tục";
        lblTitle.Font      = new Font("Segoe UI", 9.5F);
        lblTitle.ForeColor = Color.Gray;
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Size      = new Size(380, 24);
        lblTitle.Location  = new Point(20, 60);

        // pnlMain
        pnlMain.BackColor = Color.White;
        pnlMain.Size      = new Size(360, 200);
        pnlMain.Location  = new Point(30, 96);
        pnlMain.Padding   = new Padding(20);

        // lblUsername
        lblUsername.Text     = "Tên đăng nhập:";
        lblUsername.Font     = new Font("Segoe UI", 10F);
        lblUsername.Size     = new Size(130, 24);
        lblUsername.Location = new Point(20, 20);

        // txtUsername
        txtUsername.Size       = new Size(300, 30);
        txtUsername.Location   = new Point(20, 46);
        txtUsername.Font       = new Font("Segoe UI", 10F);
        txtUsername.KeyDown   += new KeyEventHandler(txtUsername_KeyDown);

        // lblPassword
        lblPassword.Text     = "Mật khẩu:";
        lblPassword.Font     = new Font("Segoe UI", 10F);
        lblPassword.Size     = new Size(130, 24);
        lblPassword.Location = new Point(20, 86);

        // txtPassword
        txtPassword.Size         = new Size(300, 30);
        txtPassword.Location     = new Point(20, 112);
        txtPassword.Font         = new Font("Segoe UI", 10F);
        txtPassword.PasswordChar = '●';
        txtPassword.KeyDown     += new KeyEventHandler(txtPassword_KeyDown);

        // btnLogin
        btnLogin.Text      = "Đăng Nhập";
        btnLogin.Size      = new Size(140, 36);
        btnLogin.Location  = new Point(20, 156);
        btnLogin.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.BackColor = Color.FromArgb(33, 150, 243);
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Cursor    = Cursors.Hand;
        btnLogin.Click    += new EventHandler(btnLogin_Click);

        // btnExit
        btnExit.Text      = "Thoát";
        btnExit.Size      = new Size(100, 36);
        btnExit.Location  = new Point(180, 156);
        btnExit.Font      = new Font("Segoe UI", 10F);
        btnExit.BackColor = Color.FromArgb(158, 158, 158);
        btnExit.ForeColor = Color.White;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.Cursor    = Cursors.Hand;
        btnExit.Click    += new EventHandler(btnExit_Click);

        pnlMain.Controls.AddRange(new Control[] {
            lblUsername, txtUsername, lblPassword, txtPassword, btnLogin, btnExit
        });

        Controls.AddRange(new Control[] { lblAppName, lblTitle, pnlMain });

        pnlMain.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label   lblTitle;
    private Label   lblAppName;
    private Label   lblUsername;
    private Label   lblPassword;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button  btnLogin;
    private Button  btnExit;
    private Panel   pnlMain;
}
