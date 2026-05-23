namespace QLCuaHangMayTinh.UI;

partial class frmProductDetail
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
        lblLockedNote    = new Label();
        tabDetail        = new TabControl();
        tpGeneral        = new TabPage();
        tpSpecs          = new TabPage();
        pnlBottom        = new Panel();
        btnSave          = new Button();
        btnCancel        = new Button();

        // Tab 1 controls
        lblProductCode   = new Label(); txtProductCode   = new TextBox();
        lblName          = new Label(); txtName          = new TextBox();
        lblBrand         = new Label(); txtBrand         = new TextBox();
        lblCategory      = new Label(); cmbCategory      = new ComboBox();
        lblUnit          = new Label(); txtUnit          = new TextBox();
        lblCostPrice     = new Label(); nudCostPrice     = new NumericUpDown();
        lblSellPrice     = new Label(); nudSellPrice     = new NumericUpDown();
        lblMinStockQty   = new Label(); nudMinStockQty   = new NumericUpDown();
        lblDescription   = new Label(); txtDescription   = new TextBox();
        lblImagePath     = new Label(); txtImagePath     = new TextBox();
        btnBrowseImage   = new Button();
        chkIsActive      = new CheckBox();

        // Tab 2 controls
        pnlCPU           = new Panel(); lblCPU     = new Label(); txtCPU     = new TextBox();
        pnlRAM           = new Panel(); lblRAM     = new Label(); txtRAM     = new TextBox();
        pnlStorage       = new Panel(); lblStorage = new Label(); txtStorage = new TextBox();
        pnlGPU           = new Panel(); lblGPU     = new Label(); txtGPU     = new TextBox();
        pnlScreen        = new Panel(); lblScreen  = new Label(); nudScreenSize = new NumericUpDown();
        pnlBattery       = new Panel(); lblBattery = new Label(); nudBatteryWhr = new NumericUpDown();
        pnlOS            = new Panel(); lblOS      = new Label(); txtOperatingSystem = new TextBox();
        lblExtraSpecs    = new Label(); txtExtraSpecs = new TextBox();

        tabDetail.SuspendLayout();
        tpGeneral.SuspendLayout();
        tpSpecs.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCostPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSellPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudMinStockQty).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudScreenSize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudBatteryWhr).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        var fieldFont  = new Font("Segoe UI", 10F);
        var labelColor = Color.FromArgb(60, 60, 60);

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize      = new Size(820, 590);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        StartPosition   = FormStartPosition.CenterParent;
        Text            = "Chi tiết sản phẩm";
        BackColor       = Color.FromArgb(245, 245, 245);
        Font            = fieldFont;
        Load           += new EventHandler(frmProductDetail_Load);

        // lblTitle
        lblTitle.Text      = "Thêm Sản Phẩm Mới";
        lblTitle.Font      = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Dock      = DockStyle.Top;
        lblTitle.Height    = 46;
        lblTitle.Padding   = new Padding(12, 10, 0, 0);

        // tabDetail
        tabDetail.Dock     = DockStyle.Fill;
        tabDetail.Font     = new Font("Segoe UI", 10F);
        tabDetail.TabPages.Add(tpGeneral);
        tabDetail.TabPages.Add(tpSpecs);

        // --- Tab 1: Thông tin chung ---
        tpGeneral.Text    = "Thông tin chung";
        tpGeneral.Padding = new Padding(12);
        tpGeneral.BackColor = Color.White;

        lblProductCode.Text = "Mã sản phẩm (*)"; lblProductCode.Size = new Size(140, 24); lblProductCode.Location = new Point(12, 16); lblProductCode.Font = new Font("Segoe UI", 10F); lblProductCode.ForeColor = labelColor;
        txtProductCode.Size = new Size(260, 28); txtProductCode.Location = new Point(156, 14); txtProductCode.Font = fieldFont;
        tpGeneral.Controls.Add(lblProductCode); tpGeneral.Controls.Add(txtProductCode);

        lblName.Text = "Tên sản phẩm (*)"; lblName.Size = new Size(140, 24); lblName.Location = new Point(12, 52); lblName.Font = new Font("Segoe UI", 10F); lblName.ForeColor = labelColor;
        txtName.Size = new Size(260, 28); txtName.Location = new Point(156, 50); txtName.Font = fieldFont;
        tpGeneral.Controls.Add(lblName); tpGeneral.Controls.Add(txtName);

        lblBrand.Text = "Thương hiệu"; lblBrand.Size = new Size(140, 24); lblBrand.Location = new Point(12, 88); lblBrand.Font = new Font("Segoe UI", 10F); lblBrand.ForeColor = labelColor;
        txtBrand.Size = new Size(260, 28); txtBrand.Location = new Point(156, 86); txtBrand.Font = fieldFont;
        tpGeneral.Controls.Add(lblBrand); tpGeneral.Controls.Add(txtBrand);

        lblCategory.Text      = "Danh mục (*)";
        lblCategory.Size      = new Size(140, 24);
        lblCategory.Location  = new Point(12, 124);
        lblCategory.Font      = fieldFont;
        lblCategory.ForeColor = labelColor;
        cmbCategory.Size          = new Size(260, 28);
        cmbCategory.Location      = new Point(156, 122);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font          = fieldFont;
        cmbCategory.SelectedIndexChanged += new EventHandler(cmbCategory_SelectedIndexChanged);
        tpGeneral.Controls.Add(lblCategory);
        tpGeneral.Controls.Add(cmbCategory);

        lblUnit.Text = "Đơn vị tính"; lblUnit.Size = new Size(140, 24); lblUnit.Location = new Point(12, 160); lblUnit.Font = new Font("Segoe UI", 10F); lblUnit.ForeColor = labelColor;
        txtUnit.Size = new Size(260, 28); txtUnit.Location = new Point(156, 158); txtUnit.Font = fieldFont;
        tpGeneral.Controls.Add(lblUnit); tpGeneral.Controls.Add(txtUnit);
        txtUnit.Text = "Cái";

        nudCostPrice.Maximum  = 999999999;
        nudCostPrice.ThousandsSeparator = true;
        nudSellPrice.Maximum  = 999999999;
        nudSellPrice.ThousandsSeparator = true;
        nudMinStockQty.Maximum = 9999;

        lblCostPrice.Text = "Giá vốn (đ)"; lblCostPrice.Size = new Size(140, 24); lblCostPrice.Location = new Point(440, 16); lblCostPrice.Font = new Font("Segoe UI", 10F); lblCostPrice.ForeColor = labelColor;
        nudCostPrice.Size = new Size(200, 28); nudCostPrice.Location = new Point(584, 14); nudCostPrice.Font = fieldFont;
        tpGeneral.Controls.Add(lblCostPrice); tpGeneral.Controls.Add(nudCostPrice);

        lblSellPrice.Text = "Giá bán (đ)"; lblSellPrice.Size = new Size(140, 24); lblSellPrice.Location = new Point(440, 52); lblSellPrice.Font = new Font("Segoe UI", 10F); lblSellPrice.ForeColor = labelColor;
        nudSellPrice.Size = new Size(200, 28); nudSellPrice.Location = new Point(584, 50); nudSellPrice.Font = fieldFont;
        tpGeneral.Controls.Add(lblSellPrice); tpGeneral.Controls.Add(nudSellPrice);

        lblMinStockQty.Text = "Tồn kho tối thiểu"; lblMinStockQty.Size = new Size(140, 24); lblMinStockQty.Location = new Point(440, 88); lblMinStockQty.Font = new Font("Segoe UI", 10F); lblMinStockQty.ForeColor = labelColor;
        nudMinStockQty.Size = new Size(200, 28); nudMinStockQty.Location = new Point(584, 86); nudMinStockQty.Font = fieldFont;
        tpGeneral.Controls.Add(lblMinStockQty); tpGeneral.Controls.Add(nudMinStockQty);

        chkIsActive.Text     = "Đang hoạt động";
        chkIsActive.Location = new Point(584, 124);
        chkIsActive.Size     = new Size(160, 24);
        chkIsActive.Font     = fieldFont;
        tpGeneral.Controls.Add(chkIsActive);

        lblDescription.Text     = "Mô tả sản phẩm:";
        lblDescription.Font     = fieldFont;
        lblDescription.ForeColor = labelColor;
        lblDescription.Location = new Point(12, 202);
        lblDescription.Size     = new Size(140, 24);
        txtDescription.Location = new Point(12, 228);
        txtDescription.Size     = new Size(520, 72);
        txtDescription.Multiline   = true;
        txtDescription.ScrollBars  = ScrollBars.Vertical;
        txtDescription.Font        = fieldFont;

        lblImagePath.Text     = "Đường dẫn ảnh:";
        lblImagePath.Font     = fieldFont;
        lblImagePath.ForeColor = labelColor;
        lblImagePath.Location = new Point(12, 312);
        lblImagePath.Size     = new Size(140, 24);
        txtImagePath.Location = new Point(12, 336);
        txtImagePath.Size     = new Size(400, 28);
        txtImagePath.Font     = fieldFont;

        btnBrowseImage.Text      = "Chọn ảnh...";
        btnBrowseImage.Location  = new Point(420, 336);
        btnBrowseImage.Size      = new Size(110, 28);
        btnBrowseImage.BackColor = Color.FromArgb(96, 125, 139);
        btnBrowseImage.ForeColor = Color.White;
        btnBrowseImage.FlatStyle = FlatStyle.Flat;
        btnBrowseImage.FlatAppearance.BorderSize = 0;
        btnBrowseImage.Cursor    = Cursors.Hand;
        btnBrowseImage.Font      = fieldFont;
        btnBrowseImage.Click    += new EventHandler(btnBrowseImage_Click);

        lblLockedNote.Text      = "⚠ Mã sản phẩm và Danh mục không thể thay đổi vì sản phẩm đã có giao dịch.";
        lblLockedNote.Location  = new Point(12, 376);
        lblLockedNote.Size      = new Size(760, 24);
        lblLockedNote.Font      = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblLockedNote.ForeColor = Color.FromArgb(183, 28, 28);
        lblLockedNote.Visible   = false;

        tpGeneral.Controls.AddRange(new Control[] {
            lblDescription, txtDescription, lblImagePath, txtImagePath, btnBrowseImage, lblLockedNote
        });

        // --- Tab 2: Thông số kỹ thuật ---
        tpSpecs.Text      = "Thông số kỹ thuật";
        tpSpecs.BackColor = Color.White;
        tpSpecs.Padding   = new Padding(12);

        pnlCPU.Location = new Point(12, 14); pnlCPU.Size = new Size(760, 32); pnlCPU.BackColor = Color.White;
        lblCPU.Text = "CPU:"; lblCPU.Size = new Size(140, 26); lblCPU.Location = new Point(0, 4); lblCPU.Font = fieldFont; lblCPU.ForeColor = labelColor;
        txtCPU.Size = new Size(400, 26); txtCPU.Location = new Point(144, 3); txtCPU.Font = fieldFont;
        pnlCPU.Controls.Add(lblCPU); pnlCPU.Controls.Add(txtCPU);

        pnlRAM.Location = new Point(12, 50); pnlRAM.Size = new Size(760, 32); pnlRAM.BackColor = Color.White;
        lblRAM.Text = "RAM:"; lblRAM.Size = new Size(140, 26); lblRAM.Location = new Point(0, 4); lblRAM.Font = fieldFont; lblRAM.ForeColor = labelColor;
        txtRAM.Size = new Size(400, 26); txtRAM.Location = new Point(144, 3); txtRAM.Font = fieldFont;
        pnlRAM.Controls.Add(lblRAM); pnlRAM.Controls.Add(txtRAM);

        pnlStorage.Location = new Point(12, 86); pnlStorage.Size = new Size(760, 32); pnlStorage.BackColor = Color.White;
        lblStorage.Text = "Bộ nhớ lưu trữ:"; lblStorage.Size = new Size(140, 26); lblStorage.Location = new Point(0, 4); lblStorage.Font = fieldFont; lblStorage.ForeColor = labelColor;
        txtStorage.Size = new Size(400, 26); txtStorage.Location = new Point(144, 3); txtStorage.Font = fieldFont;
        pnlStorage.Controls.Add(lblStorage); pnlStorage.Controls.Add(txtStorage);

        pnlGPU.Location = new Point(12, 122); pnlGPU.Size = new Size(760, 32); pnlGPU.BackColor = Color.White;
        lblGPU.Text = "GPU:"; lblGPU.Size = new Size(140, 26); lblGPU.Location = new Point(0, 4); lblGPU.Font = fieldFont; lblGPU.ForeColor = labelColor;
        txtGPU.Size = new Size(400, 26); txtGPU.Location = new Point(144, 3); txtGPU.Font = fieldFont;
        pnlGPU.Controls.Add(lblGPU); pnlGPU.Controls.Add(txtGPU);

        nudScreenSize.DecimalPlaces = 1;
        nudScreenSize.Maximum       = 100;
        nudScreenSize.Increment     = 0.1m;
        pnlScreen.Location = new Point(12, 158); pnlScreen.Size = new Size(760, 32); pnlScreen.BackColor = Color.White;
        lblScreen.Text = "Kích thước màn (inch):"; lblScreen.Size = new Size(140, 26); lblScreen.Location = new Point(0, 4); lblScreen.Font = fieldFont; lblScreen.ForeColor = labelColor;
        nudScreenSize.Size = new Size(400, 26); nudScreenSize.Location = new Point(144, 3); nudScreenSize.Font = fieldFont;
        pnlScreen.Controls.Add(lblScreen); pnlScreen.Controls.Add(nudScreenSize);

        nudBatteryWhr.Maximum = 9999;
        pnlBattery.Location = new Point(12, 194); pnlBattery.Size = new Size(760, 32); pnlBattery.BackColor = Color.White;
        lblBattery.Text = "Pin (Whr):"; lblBattery.Size = new Size(140, 26); lblBattery.Location = new Point(0, 4); lblBattery.Font = fieldFont; lblBattery.ForeColor = labelColor;
        nudBatteryWhr.Size = new Size(400, 26); nudBatteryWhr.Location = new Point(144, 3); nudBatteryWhr.Font = fieldFont;
        pnlBattery.Controls.Add(lblBattery); pnlBattery.Controls.Add(nudBatteryWhr);

        pnlOS.Location = new Point(12, 230); pnlOS.Size = new Size(760, 32); pnlOS.BackColor = Color.White;
        lblOS.Text = "Hệ điều hành:"; lblOS.Size = new Size(140, 26); lblOS.Location = new Point(0, 4); lblOS.Font = fieldFont; lblOS.ForeColor = labelColor;
        txtOperatingSystem.Size = new Size(400, 26); txtOperatingSystem.Location = new Point(144, 3); txtOperatingSystem.Font = fieldFont;
        pnlOS.Controls.Add(lblOS); pnlOS.Controls.Add(txtOperatingSystem);

        lblExtraSpecs.Text      = "Ghi chú thêm:";
        lblExtraSpecs.Font      = fieldFont;
        lblExtraSpecs.ForeColor = labelColor;
        lblExtraSpecs.Location  = new Point(12, 270);
        lblExtraSpecs.Size      = new Size(140, 24);

        txtExtraSpecs.Location    = new Point(156, 266);
        txtExtraSpecs.Size        = new Size(580, 72);
        txtExtraSpecs.Multiline   = true;
        txtExtraSpecs.ScrollBars  = ScrollBars.Vertical;
        txtExtraSpecs.Font        = fieldFont;

        tpSpecs.Controls.AddRange(new Control[] {
            pnlCPU, pnlRAM, pnlStorage, pnlGPU, pnlScreen, pnlBattery, pnlOS,
            lblExtraSpecs, txtExtraSpecs
        });

        // --- Bottom panel ---
        pnlBottom.Dock      = DockStyle.Bottom;
        pnlBottom.Height    = 54;
        pnlBottom.BackColor = Color.White;

        btnSave.Text      = "💾 Lưu";
        btnSave.Size      = new Size(110, 36);
        btnSave.Location  = new Point(580, 9);
        btnSave.BackColor = Color.FromArgb(76, 175, 80);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Cursor    = Cursors.Hand;
        btnSave.Click    += new EventHandler(btnSave_Click);

        btnCancel.Text      = "Huỷ";
        btnCancel.Size      = new Size(90, 36);
        btnCancel.Location  = new Point(700, 9);
        btnCancel.BackColor = Color.FromArgb(158, 158, 158);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Font      = new Font("Segoe UI", 10F);
        btnCancel.Cursor    = Cursors.Hand;
        btnCancel.Click    += new EventHandler(btnCancel_Click);

        pnlBottom.Controls.AddRange(new Control[] { btnSave, btnCancel });

        Controls.Add(tabDetail);
        Controls.Add(pnlBottom);
        Controls.Add(lblTitle);

        tabDetail.ResumeLayout(false);
        tpGeneral.ResumeLayout(false);
        tpSpecs.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudCostPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSellPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudMinStockQty).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudScreenSize).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudBatteryWhr).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    // Tab 1
    private Label          lblTitle;
    private TabControl     tabDetail;
    private TabPage        tpGeneral, tpSpecs;
    private Label          lblProductCode, lblName, lblBrand, lblCategory, lblUnit;
    private Label          lblCostPrice, lblSellPrice, lblMinStockQty, lblDescription, lblImagePath;
    private Label          lblLockedNote;
    private TextBox        txtProductCode, txtName, txtBrand, txtUnit, txtDescription, txtImagePath;
    private ComboBox       cmbCategory;
    private NumericUpDown  nudCostPrice, nudSellPrice, nudMinStockQty;
    private CheckBox       chkIsActive;
    private Button         btnBrowseImage;
    // Tab 2
    private Panel          pnlCPU, pnlRAM, pnlStorage, pnlGPU, pnlScreen, pnlBattery, pnlOS;
    private Label          lblCPU, lblRAM, lblStorage, lblGPU, lblScreen, lblBattery, lblOS;
    private TextBox        txtCPU, txtRAM, txtStorage, txtGPU, txtOperatingSystem;
    private NumericUpDown  nudScreenSize, nudBatteryWhr;
    private Label          lblExtraSpecs;
    private TextBox        txtExtraSpecs;
    // Bottom
    private Panel          pnlBottom;
    private Button         btnSave, btnCancel;
}
