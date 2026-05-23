namespace QLCuaHangMayTinh.UI;

partial class frmOrderDetail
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
        lblOrderInfo     = new Label();
        grpHeader        = new GroupBox();
        lblCustName      = new Label(); txtCustomerName    = new TextBox();
        lblCustPhone     = new Label(); txtCustomerPhone   = new TextBox();
        lblCustAddress   = new Label(); txtCustomerAddress = new TextBox();
        lblPayment       = new Label(); cmbPaymentMethod   = new ComboBox();
        lblNoteLbl       = new Label(); txtNote            = new TextBox();
        pnlAddItem       = new Panel();
        lblAddProduct    = new Label(); cmbProduct         = new ComboBox();
        lblStock         = new Label();
        lblAvailable     = new Label();
        lblQty           = new Label(); nudQuantity        = new NumericUpDown();
        lblPrice         = new Label(); txtUnitPrice       = new TextBox();
        btnAddItem       = new Button();
        lblStockWarning  = new Label();
        dgvDetails       = new DataGridView();
        pnlBottom        = new Panel();
        lblTotal         = new Label();
        btnRemoveItem    = new Button();
        btnSave          = new Button();
        btnConfirmOrder  = new Button();
        btnCancelOrder   = new Button();
        btnClose         = new Button();

        grpHeader.SuspendLayout(); pnlAddItem.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        var f = new Font("Segoe UI", 10F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize        = new Size(940, 600);
        AutoScroll        = true;
        FormBorderStyle   = FormBorderStyle.FixedSingle;
        MaximizeBox       = false; MinimizeBox = false;
        StartPosition     = FormStartPosition.CenterScreen;
        Text              = "Chi tiết Đơn Hàng";
        BackColor         = Color.FromArgb(245, 245, 245);
        Font              = f;
        Load             += new EventHandler(frmOrderDetail_Load);

        // Title
        lblTitle.Text      = "Tạo Đơn Hàng Mới";
        lblTitle.Font      = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
        lblTitle.Dock      = DockStyle.Top; lblTitle.Height = 44;
        lblTitle.Padding   = new Padding(12, 10, 0, 0);

        // Order info bar (view mode)
        lblOrderInfo.Text      = "";
        lblOrderInfo.Dock      = DockStyle.Top; lblOrderInfo.Height = 28;
        lblOrderInfo.Font      = new Font("Segoe UI", 9F);
        lblOrderInfo.ForeColor = Color.FromArgb(30, 58, 95);
        lblOrderInfo.Padding   = new Padding(12, 4, 0, 0);
        lblOrderInfo.BackColor = Color.FromArgb(255, 243, 224);
        lblOrderInfo.Visible   = false;

        // Header group — 2 rows
        grpHeader.Text      = "Thông tin khách hàng";
        grpHeader.Dock      = DockStyle.Top; grpHeader.Height = 110;
        grpHeader.Padding   = new Padding(8, 4, 8, 4);
        grpHeader.BackColor = Color.White;

        // Row 1: Tên KH | SĐT | Phương thức thanh toán
        lblCustName.Text     = "Tên KH:";      lblCustName.Size     = new Size(64, 24); lblCustName.Location  = new Point(10, 28);  lblCustName.Font  = f;
        txtCustomerName.Size = new Size(170, 28); txtCustomerName.Location  = new Point(78, 26);  txtCustomerName.Font  = f;

        lblCustPhone.Text     = "Điện thoại:"; lblCustPhone.Size     = new Size(80, 24); lblCustPhone.Location = new Point(260, 28); lblCustPhone.Font = f;
        txtCustomerPhone.Size = new Size(140, 28); txtCustomerPhone.Location = new Point(344, 26); txtCustomerPhone.Font = f;

        lblPayment.Text      = "Thanh toán:";  lblPayment.Size      = new Size(84, 24); lblPayment.Location   = new Point(496, 28); lblPayment.Font   = f;
        cmbPaymentMethod.Size = new Size(140, 28); cmbPaymentMethod.Location = new Point(584, 26); cmbPaymentMethod.Font = f;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "COD" });
        cmbPaymentMethod.SelectedIndex = 0;

        // Row 2: Địa chỉ | Ghi chú
        lblCustAddress.Text     = "Địa chỉ:";   lblCustAddress.Size     = new Size(64, 24); lblCustAddress.Location  = new Point(10, 66);  lblCustAddress.Font  = f;
        txtCustomerAddress.Size = new Size(350, 28); txtCustomerAddress.Location  = new Point(78, 64);  txtCustomerAddress.Font  = f;

        lblNoteLbl.Text   = "Ghi chú:"; lblNoteLbl.Size   = new Size(60, 24); lblNoteLbl.Location  = new Point(440, 66); lblNoteLbl.Font  = f;
        txtNote.Size      = new Size(430, 28); txtNote.Location  = new Point(504, 64); txtNote.Font  = f;

        grpHeader.Controls.AddRange(new Control[] {
            lblCustName, txtCustomerName, lblCustPhone, txtCustomerPhone,
            lblPayment, cmbPaymentMethod,
            lblCustAddress, txtCustomerAddress, lblNoteLbl, txtNote
        });

        // Add item panel
        pnlAddItem.Dock      = DockStyle.Top; pnlAddItem.Height = 72;
        pnlAddItem.BackColor = Color.FromArgb(255, 243, 224);
        pnlAddItem.Padding   = new Padding(8, 4, 8, 4);

        lblAddProduct.Text     = "Sản phẩm:"; lblAddProduct.Size     = new Size(76, 24);
        lblAddProduct.Location = new Point(10, 10); lblAddProduct.Font = f;

        cmbProduct.Size          = new Size(280, 28); cmbProduct.Location = new Point(90, 8);
        cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList; cmbProduct.Font = f;
        cmbProduct.SelectedIndexChanged += new EventHandler(cmbProduct_SelectedIndexChanged);

        lblStock.Text      = "Tồn kho: —"; lblStock.Size      = new Size(155, 22);
        lblStock.Location  = new Point(90, 38); lblStock.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStock.ForeColor = Color.Gray;

        lblAvailable.Text      = "Khả dụng: —"; lblAvailable.Size      = new Size(155, 22);
        lblAvailable.Location  = new Point(252, 38); lblAvailable.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAvailable.ForeColor = Color.FromArgb(21, 101, 192);

        lblQty.Text     = "Số lượng:"; lblQty.Size     = new Size(72, 24);
        lblQty.Location = new Point(420, 10); lblQty.Font = f;

        nudQuantity.Size     = new Size(70, 28); nudQuantity.Location = new Point(496, 8);
        nudQuantity.Minimum  = 1; nudQuantity.Maximum = 99999; nudQuantity.Value = 1;
        nudQuantity.Font     = f;
        nudQuantity.ValueChanged += new EventHandler(nudQuantity_ValueChanged);

        lblPrice.Text     = "Giá bán:"; lblPrice.Size     = new Size(66, 24);
        lblPrice.Location = new Point(578, 10); lblPrice.Font = f;

        txtUnitPrice.Size      = new Size(130, 28); txtUnitPrice.Location  = new Point(648, 8);
        txtUnitPrice.ReadOnly  = true;
        txtUnitPrice.BackColor = Color.White;
        txtUnitPrice.Font      = f;
        txtUnitPrice.TextAlign = HorizontalAlignment.Right;
        txtUnitPrice.Text      = "0 đ";

        btnAddItem.Text      = "+ Thêm"; btnAddItem.Size      = new Size(80, 28);
        btnAddItem.Location  = new Point(790, 8);
        btnAddItem.BackColor = Color.FromArgb(255, 152, 0); btnAddItem.ForeColor = Color.White;
        btnAddItem.FlatStyle = FlatStyle.Flat; btnAddItem.FlatAppearance.BorderSize = 0;
        btnAddItem.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddItem.Cursor    = Cursors.Hand; btnAddItem.Click += new EventHandler(btnAddItem_Click);

        lblStockWarning.Text      = ""; lblStockWarning.Size      = new Size(310, 22);
        lblStockWarning.Location  = new Point(420, 40);
        lblStockWarning.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStockWarning.ForeColor = Color.Red; lblStockWarning.Visible = false;

        pnlAddItem.Controls.AddRange(new Control[] {
            lblAddProduct, cmbProduct, lblStock, lblAvailable,
            lblQty, nudQuantity, lblPrice, txtUnitPrice, btnAddItem, lblStockWarning
        });

        // DataGridView
        dgvDetails.Dock                  = DockStyle.Fill;
        dgvDetails.ReadOnly              = true;
        dgvDetails.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        dgvDetails.MultiSelect           = false;
        dgvDetails.AllowUserToAddRows    = false;
        dgvDetails.AllowUserToDeleteRows = false;
        dgvDetails.AutoGenerateColumns   = false;
        dgvDetails.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDetails.BackgroundColor       = Color.White;
        dgvDetails.BorderStyle           = BorderStyle.None;
        dgvDetails.RowHeadersVisible     = false;
        dgvDetails.Font                  = new Font("Segoe UI", 9F);
        dgvDetails.ColumnHeadersHeight   = 32;
        dgvDetails.RowTemplate.Height    = 28;

        dgvDetails.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "ProductCode", DataPropertyName = "ProductCode", HeaderText = "Mã SP",         FillWeight = 12 },
            new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 36 },
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "Số lượng", FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice", DataPropertyName = "UnitPrice", HeaderText = "Đơn giá", FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "SubTotal", DataPropertyName = "SubTotal", HeaderText = "Thành tiền", FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );

        // Bottom panel
        pnlBottom.Dock      = DockStyle.Bottom; pnlBottom.Height = 54;
        pnlBottom.BackColor = Color.White;

        lblTotal.Text      = "Tổng tiền:  0 đ";
        lblTotal.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTotal.ForeColor = Color.FromArgb(30, 58, 95);
        lblTotal.Size      = new Size(300, 34); lblTotal.Location = new Point(12, 10);
        lblTotal.TextAlign = ContentAlignment.MiddleLeft;

        btnRemoveItem.Text      = "✕ Xóa dòng"; btnRemoveItem.Size      = new Size(100, 34); btnRemoveItem.Location = new Point(320, 10);
        btnRemoveItem.BackColor = Color.FromArgb(244, 67, 54); btnRemoveItem.ForeColor = Color.White;
        btnRemoveItem.FlatStyle = FlatStyle.Flat; btnRemoveItem.FlatAppearance.BorderSize = 0;
        btnRemoveItem.Font      = new Font("Segoe UI", 9.5F); btnRemoveItem.Cursor = Cursors.Hand;
        btnRemoveItem.Click    += new EventHandler(btnRemoveItem_Click);

        btnSave.Text      = "💾 Lưu đơn"; btnSave.Size      = new Size(120, 34); btnSave.Location = new Point(430, 10);
        btnSave.BackColor = Color.FromArgb(255, 152, 0); btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Font      = new Font("Segoe UI", 9.5F); btnSave.Cursor = Cursors.Hand;
        btnSave.Click    += new EventHandler(btnSave_Click);

        btnConfirmOrder.Text      = "✓ Xác nhận đơn"; btnConfirmOrder.Size      = new Size(140, 34); btnConfirmOrder.Location = new Point(430, 10);
        btnConfirmOrder.BackColor = Color.FromArgb(76, 175, 80); btnConfirmOrder.ForeColor = Color.White;
        btnConfirmOrder.FlatStyle = FlatStyle.Flat; btnConfirmOrder.FlatAppearance.BorderSize = 0;
        btnConfirmOrder.Font      = new Font("Segoe UI", 9.5F); btnConfirmOrder.Cursor = Cursors.Hand;
        btnConfirmOrder.Click    += new EventHandler(btnConfirmOrder_Click);

        btnCancelOrder.Text      = "✕ Huỷ đơn"; btnCancelOrder.Size      = new Size(110, 34); btnCancelOrder.Location = new Point(582, 10);
        btnCancelOrder.BackColor = Color.FromArgb(244, 67, 54); btnCancelOrder.ForeColor = Color.White;
        btnCancelOrder.FlatStyle = FlatStyle.Flat; btnCancelOrder.FlatAppearance.BorderSize = 0;
        btnCancelOrder.Font      = new Font("Segoe UI", 9.5F); btnCancelOrder.Cursor = Cursors.Hand;
        btnCancelOrder.Click    += new EventHandler(btnCancelOrder_Click);

        btnClose.Text      = "Đóng"; btnClose.Size      = new Size(80, 34); btnClose.Location = new Point(704, 10);
        btnClose.BackColor = Color.FromArgb(158, 158, 158); btnClose.ForeColor = Color.White;
        btnClose.FlatStyle = FlatStyle.Flat; btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Font      = new Font("Segoe UI", 9.5F); btnClose.Cursor = Cursors.Hand;
        btnClose.Click    += new EventHandler(btnClose_Click);

        pnlBottom.Controls.AddRange(new Control[] {
            lblTotal, btnRemoveItem, btnSave, btnConfirmOrder, btnCancelOrder, btnClose
        });

        Controls.Add(dgvDetails); Controls.Add(pnlBottom); Controls.Add(pnlAddItem);
        Controls.Add(grpHeader); Controls.Add(lblOrderInfo); Controls.Add(lblTitle);

        grpHeader.ResumeLayout(false); pnlAddItem.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label    lblTitle, lblOrderInfo;
    private GroupBox grpHeader;
    private Label    lblCustName;    private TextBox  txtCustomerName;
    private Label    lblCustPhone;   private TextBox  txtCustomerPhone;
    private Label    lblCustAddress; private TextBox  txtCustomerAddress;
    private Label    lblPayment;     private ComboBox cmbPaymentMethod;
    private Label    lblNoteLbl;     private TextBox  txtNote;
    private Panel    pnlAddItem;
    private Label    lblAddProduct;  private ComboBox      cmbProduct;
    private Label    lblStock, lblAvailable, lblStockWarning;
    private Label    lblQty;         private NumericUpDown nudQuantity;
    private Label    lblPrice;       private TextBox       txtUnitPrice;
    private Button   btnAddItem;
    private DataGridView dgvDetails;
    private Panel    pnlBottom;
    private Label    lblTotal;
    private Button   btnRemoveItem, btnSave, btnConfirmOrder, btnCancelOrder, btnClose;
}
