using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmExportOrderDetail : Form
{
    private readonly ExportOrderBLL _exportBLL  = new();
    private readonly ProductBLL     _productBLL = new();
    private readonly int _exportID;
    private readonly List<ExportOrderDetail> _details = new();
    private List<Product> _products = new();
    private int     _selectedAvailableQty = 0;
    private decimal _currentUnitPrice     = 0;

    public frmExportOrderDetail(int exportID)
    {
        _exportID = exportID;
        InitializeComponent();
    }

    private void frmExportOrderDetail_Load(object sender, EventArgs e)
    {
        LoadProducts();

        if (_exportID == 0)
        {
            lblTitle.Text = "Tạo Phiếu Xuất Kho Mới";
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
        pnlAddItem.Visible      = true;
        btnSave.Visible         = true;
        btnConfirmOrder.Visible = false;
        btnCancelOrder.Text     = "Hủy";
        btnCancelOrder.Visible  = true;
        txtCustomerName.ReadOnly  = false;
        txtCustomerPhone.ReadOnly = false;
        txtNote.ReadOnly          = false;
    }

    private void LoadExistingOrder()
    {
        try
        {
            var order = _exportBLL.GetByID(_exportID);
            if (order == null) { Close(); return; }

            lblTitle.Text = $"Phiếu Xuất: {order.ExportCode}";
            lblOrderInfo.Text =
                $"Ngày: {order.ExportDate:dd/MM/yyyy HH:mm}   |   " +
                $"Người tạo: {order.CreatedByFullName}   |   " +
                $"Trạng thái: {order.Status}";
            lblOrderInfo.Visible = true;

            txtCustomerName.Text  = order.CustomerName ?? "";
            txtCustomerPhone.Text = order.CustomerPhone ?? "";
            txtNote.Text          = order.Note ?? "";
            txtCustomerName.ReadOnly = txtCustomerPhone.ReadOnly = txtNote.ReadOnly = true;

            var details = _exportBLL.GetDetails(_exportID);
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
            _selectedAvailableQty  = _exportBLL.GetAvailableQty(p.ProductID);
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

        if (qty <= 0)   { Warn("Số lượng phải lớn hơn 0."); return; }
        if (qty > _selectedAvailableQty) { Warn($"Tồn khả dụng chỉ còn {_selectedAvailableQty}."); return; }
        if (price <= 0) { Warn("Đơn giá phải lớn hơn 0."); return; }

        var existing = _details.FirstOrDefault(d => d.ProductID == product.ProductID);
        if (existing != null)
        {
            int newQty = existing.Quantity + qty;
            if (newQty > _selectedAvailableQty) { Warn($"Tổng số lượng vượt tồn khả dụng ({_selectedAvailableQty})."); return; }
            existing.Quantity = newQty;
            existing.UnitPrice = price;
            existing.SubTotal  = newQty * price;
        }
        else
        {
            _details.Add(new ExportOrderDetail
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
        nudQuantity.Value = 1;
        lblStockWarning.Visible = false;
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (dgvDetails.SelectedRows.Count == 0) return;
        if (dgvDetails.SelectedRows[0].DataBoundItem is ExportOrderDetail detail)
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
        if (_details.Count == 0) { Warn("Phiếu xuất phải có ít nhất 1 sản phẩm."); return; }
        try
        {
            var order = new ExportOrder
            {
                UserID        = SessionManager.CurrentUser!.UserID,
                CustomerName  = txtCustomerName.Text.Trim(),
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Note          = string.IsNullOrWhiteSpace(txtNote.Text)          ? null : txtNote.Text.Trim()
            };
            _exportBLL.CreateOrder(order, _details);
            MessageBox.Show("Tạo phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnConfirmOrder_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Xác nhận xuất kho? Tồn kho sẽ được trừ.", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _exportBLL.ConfirmExport(_exportID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        if (_exportID == 0) { Close(); return; }

        if (MessageBox.Show("Huỷ phiếu xuất này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _exportBLL.Cancel(_exportID);
            MessageBox.Show("Đã huỷ phiếu xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
