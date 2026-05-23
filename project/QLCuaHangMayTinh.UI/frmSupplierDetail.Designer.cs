namespace QLCuaHangMayTinh.UI;

partial class frmSupplierDetail
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle         = new Label();
        lblName          = new Label(); txtName          = new TextBox();
        lblPhone         = new Label(); txtPhone         = new TextBox();
        lblEmail         = new Label(); txtEmail         = new TextBox();
        lblAddress       = new Label(); txtAddress       = new TextBox();
        lblContact       = new Label(); txtContact       = new TextBox();
        pnlBottom        = new Panel();
        btnSave          = new Button();
        btnCancel        = new Button();

        pnlBottom.SuspendLayout();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize = new Size(500, 360); FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông tin Nhà Cung Cấp"; BackColor = Color.FromArgb(245, 245, 245);
        Font = f; Load += new EventHandler(frmSupplierDetail_Load);

        lblTitle.Text = "Thêm Nhà Cung Cấp";
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Dock = DockStyle.Top; lblTitle.Height = 44;
        lblTitle.Padding = new Padding(16, 10, 0, 0);

        lblName.Text = "Tên NCC (*)"; lblName.Size = new Size(120, 24); lblName.Location = new Point(20, 58); lblName.Font = f;
        txtName.Size = new Size(320, 28); txtName.Location = new Point(148, 56); txtName.Font = f;
        Controls.Add(lblName); Controls.Add(txtName);

        lblPhone.Text = "Điện thoại:"; lblPhone.Size = new Size(120, 24); lblPhone.Location = new Point(20, 96); lblPhone.Font = f;
        txtPhone.Size = new Size(320, 28); txtPhone.Location = new Point(148, 94); txtPhone.Font = f;
        Controls.Add(lblPhone); Controls.Add(txtPhone);

        lblEmail.Text = "Email:"; lblEmail.Size = new Size(120, 24); lblEmail.Location = new Point(20, 134); lblEmail.Font = f;
        txtEmail.Size = new Size(320, 28); txtEmail.Location = new Point(148, 132); txtEmail.Font = f;
        Controls.Add(lblEmail); Controls.Add(txtEmail);

        lblAddress.Text = "Địa chỉ:"; lblAddress.Size = new Size(120, 24); lblAddress.Location = new Point(20, 172); lblAddress.Font = f;
        txtAddress.Size = new Size(320, 28); txtAddress.Location = new Point(148, 170); txtAddress.Font = f;
        Controls.Add(lblAddress); Controls.Add(txtAddress);

        lblContact.Text = "Người liên hệ:"; lblContact.Size = new Size(120, 24); lblContact.Location = new Point(20, 210); lblContact.Font = f;
        txtContact.Size = new Size(320, 28); txtContact.Location = new Point(148, 208); txtContact.Font = f;
        Controls.Add(lblContact); Controls.Add(txtContact);

        pnlBottom.Dock = DockStyle.Bottom; pnlBottom.Height = 52;
        pnlBottom.BackColor = Color.White;

        btnSave.Text = "💾 Lưu"; btnSave.Size = new Size(100, 34);
        btnSave.Location = new Point(278, 9);
        btnSave.BackColor = Color.FromArgb(33, 150, 243); btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font = new Font("Segoe UI", 10F); btnSave.Cursor = Cursors.Hand;
        btnSave.Click += new EventHandler(btnSave_Click);

        btnCancel.Text = "Huỷ"; btnCancel.Size = new Size(80, 34);
        btnCancel.Location = new Point(386, 9);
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
    private Label lblName;    private TextBox txtName;
    private Label lblPhone;   private TextBox txtPhone;
    private Label lblEmail;   private TextBox txtEmail;
    private Label lblAddress; private TextBox txtAddress;
    private Label lblContact; private TextBox txtContact;
    private Panel pnlBottom;
    private Button btnSave, btnCancel;
}
