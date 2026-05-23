namespace QLCuaHangMayTinh.UI;

partial class frmCategoryDetail
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle       = new Label();
        lblName        = new Label();
        txtName        = new TextBox();
        lblDesc        = new Label();
        txtDescription = new TextBox();
        btnSave        = new Button();
        btnCancel      = new Button();

        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize   = new Size(420, 260);
        BackColor    = Color.FromArgb(245, 245, 245);
        Font         = f;
        Text         = "Chi Tiết Danh Mục";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox  = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Load        += new EventHandler(frmCategoryDetail_Load);

        lblTitle.Text      = "Thêm Danh Mục";
        lblTitle.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Size      = new Size(380, 32);
        lblTitle.Location  = new Point(20, 16);

        lblName.Text     = "Tên danh mục *";
        lblName.Size     = new Size(130, 22); lblName.Location = new Point(20, 64);
        txtName.Size     = new Size(260, 26); txtName.Location = new Point(160, 62);
        txtName.Font     = f;

        lblDesc.Text     = "Mô tả";
        lblDesc.Size     = new Size(130, 22); lblDesc.Location = new Point(20, 104);
        txtDescription.Size      = new Size(260, 60);
        txtDescription.Location  = new Point(160, 102);
        txtDescription.Font      = f;
        txtDescription.Multiline = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;

        btnSave.Text      = "Lưu";
        btnSave.Size      = new Size(100, 34); btnSave.Location = new Point(160, 186);
        btnSave.BackColor = Color.FromArgb(33, 150, 243); btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Cursor    = Cursors.Hand; btnSave.Click += new EventHandler(btnSave_Click);

        btnCancel.Text      = "Hủy";
        btnCancel.Size      = new Size(100, 34); btnCancel.Location = new Point(272, 186);
        btnCancel.BackColor = Color.FromArgb(158, 158, 158); btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font      = new Font("Segoe UI", 10F);
        btnCancel.Cursor    = Cursors.Hand; btnCancel.Click += new EventHandler(btnCancel_Click);

        Controls.AddRange(new Control[] { lblTitle, lblName, txtName, lblDesc, txtDescription, btnSave, btnCancel });

        ResumeLayout(false);
    }

    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private Label lblDesc;
    private TextBox txtDescription;
    private Button btnSave;
    private Button btnCancel;
}
