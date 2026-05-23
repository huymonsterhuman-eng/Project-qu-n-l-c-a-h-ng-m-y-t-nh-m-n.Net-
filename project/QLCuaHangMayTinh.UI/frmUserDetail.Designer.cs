namespace QLCuaHangMayTinh.UI;

partial class frmUserDetail
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle    = new Label();
        lblUsername = new Label(); txtUsername = new TextBox();
        lblFullName = new Label(); txtFullName = new TextBox();
        lblRole     = new Label(); cmbRole     = new ComboBox();
        lblPassword = new Label(); txtPassword = new TextBox();
        lblPwdHint  = new Label();
        pnlBottom   = new Panel();
        btnSave     = new Button();
        btnCancel   = new Button();

        pnlBottom.SuspendLayout();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(460, 320); FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Người Dùng"; BackColor = Color.FromArgb(245, 245, 245);
        Font = f; Load += new EventHandler(frmUserDetail_Load);

        lblTitle.Text = "Thêm Người Dùng";
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Dock = DockStyle.Top; lblTitle.Height = 44;
        lblTitle.Padding = new Padding(16, 10, 0, 0);

        lblUsername.Text = "Tài khoản (*):"; lblUsername.Size = new Size(110, 24); lblUsername.Location = new Point(20, 58); lblUsername.Font = f;
        txtUsername.Size = new Size(280, 28); txtUsername.Location = new Point(138, 56); txtUsername.Font = f;
        Controls.Add(lblUsername); Controls.Add(txtUsername);

        lblFullName.Text = "Họ tên (*):"; lblFullName.Size = new Size(110, 24); lblFullName.Location = new Point(20, 96); lblFullName.Font = f;
        txtFullName.Size = new Size(280, 28); txtFullName.Location = new Point(138, 94); txtFullName.Font = f;
        Controls.Add(lblFullName); Controls.Add(txtFullName);

        lblRole.Text = "Vai trò (*):"; lblRole.Size = new Size(110, 24); lblRole.Location = new Point(20, 134); lblRole.Font = f;
        cmbRole.Size = new Size(280, 28); cmbRole.Location = new Point(138, 132); cmbRole.Font = f;
        Controls.Add(lblRole); Controls.Add(cmbRole);

        lblPassword.Text = "Mật khẩu (*):"; lblPassword.Size = new Size(110, 24); lblPassword.Location = new Point(20, 172); lblPassword.Font = f;
        txtPassword.Size = new Size(280, 28); txtPassword.Location = new Point(138, 170); txtPassword.Font = f;
        Controls.Add(lblPassword); Controls.Add(txtPassword);

        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
        cmbRole.SelectedIndex = 0;
        txtPassword.PasswordChar = '●';

        lblPwdHint.Text = "Ít nhất 6 ký tự";
        lblPwdHint.Size = new Size(200, 18); lblPwdHint.Location = new Point(138, 202);
        lblPwdHint.Font = new Font("Segoe UI", 8.5F); lblPwdHint.ForeColor = Color.Gray;
        Controls.Add(lblPwdHint);

        pnlBottom.Dock = DockStyle.Bottom; pnlBottom.Height = 52;
        pnlBottom.BackColor = Color.White;

        btnSave.Text = "💾 Lưu"; btnSave.Size = new Size(100, 34);
        btnSave.Location = new Point(238, 9);
        btnSave.BackColor = Color.FromArgb(33, 150, 243); btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font = new Font("Segoe UI", 10F); btnSave.Cursor = Cursors.Hand;
        btnSave.Click += new EventHandler(btnSave_Click);

        btnCancel.Text = "Huỷ"; btnCancel.Size = new Size(80, 34);
        btnCancel.Location = new Point(346, 9);
        btnCancel.BackColor = Color.FromArgb(158, 158, 158); btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font = new Font("Segoe UI", 10F); btnCancel.Cursor = Cursors.Hand;
        btnCancel.Click += new EventHandler(btnCancel_Click);

        pnlBottom.Controls.AddRange(new Control[] { btnSave, btnCancel });

        Controls.Add(lblTitle); Controls.Add(pnlBottom);

        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label lblTitle;
    private Label lblUsername; private TextBox txtUsername;
    private Label lblFullName; private TextBox txtFullName;
    private Label lblRole;     private ComboBox cmbRole;
    private Label lblPassword; private TextBox txtPassword;
    private Label lblPwdHint;
    private Panel pnlBottom;
    private Button btnSave, btnCancel;
}
