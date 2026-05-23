namespace QLCuaHangMayTinh.UI;

partial class frmResetPassword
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
        lblInfo     = new Label();
        lblNew      = new Label(); txtNew     = new TextBox();
        lblConfirm  = new Label(); txtConfirm = new TextBox();
        pnlBottom   = new Panel();
        btnSave     = new Button();
        btnCancel   = new Button();

        pnlBottom.SuspendLayout();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(420, 270); FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đặt Lại Mật Khẩu"; BackColor = Color.FromArgb(245, 245, 245);
        Font = f;

        lblTitle.Text = "Đặt Lại Mật Khẩu";
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Dock = DockStyle.Top; lblTitle.Height = 44;
        lblTitle.Padding = new Padding(16, 10, 0, 0);

        lblInfo.Text = ""; lblInfo.Dock = DockStyle.Top; lblInfo.Height = 26;
        lblInfo.Font = new Font("Segoe UI", 9.5F);
        lblInfo.ForeColor = Color.FromArgb(96, 125, 139);
        lblInfo.Padding = new Padding(16, 4, 0, 0);

        lblNew.Text = "Mật khẩu mới (*):"; lblNew.Size = new Size(120, 24);
        lblNew.Location = new Point(20, 88); lblNew.Font = f;
        txtNew.Size = new Size(250, 28); txtNew.Location = new Point(148, 86);
        txtNew.Font = f; txtNew.PasswordChar = '●';
        Controls.Add(lblNew); Controls.Add(txtNew);

        lblConfirm.Text = "Xác nhận (*):"; lblConfirm.Size = new Size(120, 24);
        lblConfirm.Location = new Point(20, 128); lblConfirm.Font = f;
        txtConfirm.Size = new Size(250, 28); txtConfirm.Location = new Point(148, 126);
        txtConfirm.Font = f; txtConfirm.PasswordChar = '●';
        Controls.Add(lblConfirm); Controls.Add(txtConfirm);

        pnlBottom.Dock = DockStyle.Bottom; pnlBottom.Height = 52;
        pnlBottom.BackColor = Color.White;

        btnSave.Text = "💾 Lưu"; btnSave.Size = new Size(100, 34);
        btnSave.Location = new Point(210, 9);
        btnSave.BackColor = Color.FromArgb(33, 150, 243); btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font = new Font("Segoe UI", 10F); btnSave.Cursor = Cursors.Hand;
        btnSave.Click += new EventHandler(btnSave_Click);

        btnCancel.Text = "Huỷ"; btnCancel.Size = new Size(80, 34);
        btnCancel.Location = new Point(318, 9);
        btnCancel.BackColor = Color.FromArgb(158, 158, 158); btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font = new Font("Segoe UI", 10F); btnCancel.Cursor = Cursors.Hand;
        btnCancel.Click += new EventHandler(btnCancel_Click);

        pnlBottom.Controls.AddRange(new Control[] { btnSave, btnCancel });

        Controls.Add(lblTitle); Controls.Add(lblInfo); Controls.Add(pnlBottom);

        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label lblTitle, lblInfo;
    private Label lblNew;     private TextBox txtNew;
    private Label lblConfirm; private TextBox txtConfirm;
    private Panel pnlBottom;
    private Button btnSave, btnCancel;
}
