using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmOrderDetail : Form
{
    private readonly SalesOrderBLL _orderBLL   = new();
    private readonly ProductBLL    _productBLL = new();
    private readonly int _orderID;
    private readonly List<SalesOrderDetail> _details = new();
    private List<Product> _products = new();
    private int     _selectedAvailableQty = 0;
    private decimal _currentUnitPrice     = 0;

    public frmOrderDetail(int orderID)
    {
        _orderID = orderID;
        InitializeComponent();
    }

    private void frmOrderDetail_Load(object sender, EventArgs e)
    {
        LoadProducts();
        if (_orderID == 0)
        {
            lblTitle.Text = "Tạo Đơn Hàng Mới";
            SetNewMode();
        }
        else
        {
            LoadExistingOrder();
        }
    }

    private void LoadProducts()
    {
        try
        {
            _products = _productBLL.GetAll();
            cmbProduct.DataSource    = _products;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember   = "ProductID";
            cmbProduct.Format       += (s, e) =>
            {
                if (e.ListItem is Product p) e.Value = $"{p.ProductCode} — {p.Name}";
            };
        }
        catch { }
    }

    private void SetNewMode()
    {
        pnlAddItem.Visible       = true;
        btnSave.Visible          = true;
        btnConfirmOrder.Visible  = false;
        btnCancelOrder.Text      = "Hủy";
        btnCancelOrder.Visible   = true;
        txtCustomerName.ReadOnly    = false;
        txtCustomerPhone.ReadOnly   = false;
        txtCustomerAddress.ReadOnly = false;
        txtNote.ReadOnly            = false;
        cmbPaymentMethod.Enabled    = true;
    }

    private void LoadExistingOrder()
    {
        try
        {
            var order = _orderBLL.GetByID(_orderID);
            if (order == null) { Close(); return; }

            lblTitle.Text = $"Đơn hàng: {order.OrderCode}";
            lblOrderInfo.Text =
                $"Ngày: {order.OrderDate:dd/MM/yyyy HH:mm}   |   " +
                $"Người tạo: {order.CreatedByFullName}   |   " +
                $"Trạng thái: {order.Status}";
            lblOrderInfo.Visible = true;

            txtCustomerName.Text    = order.CustomerName    ?? "";
            txtCustomerPhone.Text   = order.CustomerPhone   ?? "";
            txtCustomerAddress.Text = order.CustomerAddress ?? "";
            txtNote.Text            = order.Note            ?? "";

            int payIdx = cmbPaymentMethod.Items.IndexOf(order.PaymentMethod);
            cmbPaymentMethod.SelectedIndex = payIdx >= 0 ? payIdx : 0;

            txtCustomerName.ReadOnly    = true;
            txtCustomerPhone.ReadOnly   = true;
            txtCustomerAddress.ReadOnly = true;
            txtNote.ReadOnly            = true;
            cmbPaymentMethod.Enabled    = false;

            var details = _orderBLL.GetDetails(_orderID);
            foreach (var d in details) _details.Add(d);
            RefreshGrid();

            bool isPending = order.Status == "Pending";
            pnlAddItem.Visible      = isPending;
            btnSave.Visible         = false;
            btnConfirmOrder.Visible = isPending;
            btnCancelOrder.Visible  = isPending;

            UpdateTotal();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product p) return;

        _currentUnitPrice = p.SellPrice;
        txtUnitPrice.Text = p.SellPrice.ToString("N0") + " đ";
        lblStock.Text      = $"Tồn kho: {p.StockQty} {p.Unit}";
        lblStock.ForeColor = p.StockQty == 0 ? Color.Red
                           : p.StockQty <= p.MinStockQty ? Color.DarkOrange
                           : Color.DarkGreen;

        try
        {
            _selectedAvailableQty = _orderBLL.GetAvailableQty(p.ProductID);
            lblAvailable.Text      = $"Khả dụng: {_selectedAvailableQty} {p.Unit}";
            lblAvailable.ForeColor = _selectedAvailableQty == 0
                ? Color.Red
                : Color.FromArgb(21, 101, 192);
        }
        catch { _selectedAvailableQty = p.StockQty; lblAvailable.Text = "Khả dụng: —"; }

        ValidateStock();
    }

    private void nudQuantity_ValueChanged(object sender, EventArgs e) => ValidateStock();

    private void ValidateStock()
    {
        if (cmbProduct.SelectedItem is not Product) return;
        int qty = (int)nudQuantity.Value;
        if (qty > _selectedAvailableQty)
        {
            lblStockWarning.Text    = $"⚠ Vượt tồn khả dụng! (tối đa {_selectedAvailableQty})";
            lblStockWarning.Visible = true;
            btnAddItem.Enabled      = false;
        }
        else
        {
            lblStockWarning.Visible = false;
            btnAddItem.Enabled      = true;
        }
    }

    private void btnAddItem_Click(object sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product product) return;

        int     qty   = (int)nudQuantity.Value;
        decimal price = _currentUnitPrice;

        if (qty <= 0)  { Warn("Số lượng phải lớn hơn 0."); return; }
        if (qty > _selectedAvailableQty) { Warn($"Tồn khả dụng chỉ còn {_selectedAvailableQty}."); return; }
        if (price <= 0) { Warn("Đơn giá phải lớn hơn 0."); return; }

        var existing = _details.FirstOrDefault(d => d.ProductID == product.ProductID);
        if (existing != null)
        {
            int newQty = existing.Quantity + qty;
            if (newQty > _selectedAvailableQty) { Warn($"Tổng số lượng vượt tồn khả dụng ({_selectedAvailableQty})."); return; }
            existing.Quantity  = newQty;
            existing.UnitPrice = price;
            existing.SubTotal  = newQty * price;
        }
        else
        {
            _details.Add(new SalesOrderDetail
            {
                ProductID   = product.ProductID,
                ProductName = product.Name,
                ProductCode = product.ProductCode,
                Quantity    = qty,
                UnitPrice   = price,
                SubTotal    = qty * price
            });
        }
        RefreshGrid();
        UpdateTotal();
        nudQuantity.Value       = 1;
        lblStockWarning.Visible = false;
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (dgvDetails.SelectedRows.Count == 0) return;
        if (dgvDetails.SelectedRows[0].DataBoundItem is SalesOrderDetail detail)
        {
            _details.Remove(detail);
            RefreshGrid();
            UpdateTotal();
        }
    }

    private void RefreshGrid()
    {
        dgvDetails.DataSource = null;
        dgvDetails.DataSource = _details.ToList();
    }

    private void UpdateTotal()
    {
        decimal total = _details.Sum(d => d.SubTotal);
        lblTotal.Text = $"Tổng tiền:  {total:N0} đ";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
        {
            Warn("Vui lòng nhập tên khách hàng.");
            txtCustomerName.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
        {
            Warn("Vui lòng nhập số điện thoại khách hàng.");
            txtCustomerPhone.Focus();
            return;
        }
        if (_details.Count == 0) { Warn("Đơn hàng phải có ít nhất 1 sản phẩm."); return; }
        try
        {
            var order = new SalesOrder
            {
                UserID          = SessionManager.CurrentUser!.UserID,
                CustomerName    = Nz(txtCustomerName.Text),
                CustomerPhone   = Nz(txtCustomerPhone.Text),
                CustomerAddress = Nz(txtCustomerAddress.Text),
                PaymentMethod   = cmbPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                Note            = Nz(txtNote.Text)
            };
            _orderBLL.CreateOrder(order, _details);
            MessageBox.Show("Tạo đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnConfirmOrder_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Xác nhận đơn hàng? Tồn kho sẽ được trừ.", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _orderBLL.ConfirmOrder(_orderID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Xác nhận đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        if (_orderID == 0) { Close(); return; }

        if (MessageBox.Show("Huỷ đơn hàng này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _orderBLL.Cancel(_orderID);
            MessageBox.Show("Đã huỷ đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private static string? Nz(string text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
