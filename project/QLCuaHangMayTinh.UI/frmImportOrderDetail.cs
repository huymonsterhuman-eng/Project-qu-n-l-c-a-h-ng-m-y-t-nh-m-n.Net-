using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmImportOrderDetail : Form
{
    private readonly ImportOrderBLL _importBLL   = new();
    private readonly SupplierBLL    _supplierBLL = new();
    private readonly ProductBLL     _productBLL  = new();
    private readonly int _importID;
    private readonly List<ImportOrderDetail> _details = new();
    private List<Product> _products = new();

    public frmImportOrderDetail(int importID)
    {
        _importID = importID;
        InitializeComponent();
    }

    private void frmImportOrderDetail_Load(object sender, EventArgs e)
    {
        LoadSuppliers();
        LoadProducts();

        if (_importID == 0)
        {
            lblTitle.Text = "Tạo Phiếu Nhập Kho Mới";
            SetNewMode();
        }
        else
        {
            LoadExistingOrder();
        }
    }

    private void LoadSuppliers()
    {
        try
        {
            var items = _supplierBLL.GetAll();
            cmbSupplier.DataSource    = items;
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember   = "SupplierID";
        }
        catch { }
    }

    private void LoadProducts()
    {
        try
        {
            _products = _productBLL.GetAll();
            cmbProduct.DataSource     = _products;
            cmbProduct.DisplayMember  = "Name";
            cmbProduct.ValueMember    = "ProductID";
            cmbProduct.Format        += (s, e) =>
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
        cmbSupplier.Enabled     = true;
        txtNote.ReadOnly        = false;
    }

    private void LoadExistingOrder()
    {
        try
        {
            var order = _importBLL.GetByID(_importID);
            if (order == null) { Close(); return; }

            lblTitle.Text = $"Phiếu Nhập: {order.ImportCode}";
            lblOrderInfo.Text =
                $"NCC: {order.SupplierName}   |   " +
                $"Ngày: {order.ImportDate:dd/MM/yyyy HH:mm}   |   " +
                $"Người tạo: {order.CreatedByFullName}   |   " +
                $"Trạng thái: {order.Status}";
            lblOrderInfo.Visible   = true;
            lblOrderInfo.BackColor = order.Status switch
            {
                "Confirmed" => Color.FromArgb(200, 230, 201),
                "Cancelled" => Color.FromArgb(238, 238, 238),
                _           => Color.FromArgb(227, 242, 253)
            };

            cmbSupplier.SelectedValue = order.SupplierID;
            cmbSupplier.Enabled       = false;
            txtNote.Text              = order.Note ?? "";
            txtNote.ReadOnly          = true;

            var details = _importBLL.GetDetails(_importID);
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

    private void btnAddItem_Click(object sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product product) return;

        int     qty   = (int)nudQuantity.Value;
        decimal price = nudUnitPrice.Value;

        if (qty <= 0)   { Warn("Số lượng phải lớn hơn 0."); return; }
        if (price <= 0) { Warn("Đơn giá phải lớn hơn 0."); return; }

        var existing = _details.FirstOrDefault(d => d.ProductID == product.ProductID);
        if (existing != null)
        {
            existing.Quantity  += qty;
            existing.UnitPrice  = price;
            existing.SubTotal   = existing.Quantity * price;
        }
        else
        {
            _details.Add(new ImportOrderDetail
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
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (dgvDetails.SelectedRows.Count == 0) return;
        if (dgvDetails.SelectedRows[0].DataBoundItem is ImportOrderDetail detail)
        {
            _details.Remove(detail);
            RefreshGrid();
            UpdateTotal();
        }
    }

    private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product p) return;

        nudUnitPrice.Value = p.CostPrice > 0 ? p.CostPrice : 0;

        if (p.StockQty == 0)
        {
            lblStockInfo.Text      = $"⚠ Hết hàng  |  Tồn: 0  |  Tối thiểu: {p.MinStockQty}";
            lblStockInfo.ForeColor = Color.FromArgb(183, 28, 28);
        }
        else if (p.StockQty <= p.MinStockQty)
        {
            lblStockInfo.Text      = $"⚠ Sắp hết  |  Tồn: {p.StockQty}  |  Tối thiểu: {p.MinStockQty}";
            lblStockInfo.ForeColor = Color.FromArgb(230, 81, 0);
        }
        else
        {
            lblStockInfo.Text      = $"✓ Còn hàng  |  Tồn: {p.StockQty}  |  Tối thiểu: {p.MinStockQty}";
            lblStockInfo.ForeColor = Color.FromArgb(27, 94, 32);
        }
    }

    private void HighlightDetailsRows()
    {
        foreach (DataGridViewRow row in dgvDetails.Rows)
        {
            if (row.DataBoundItem is not ImportOrderDetail d) continue;
            var product = _products.FirstOrDefault(p => p.ProductID == d.ProductID);
            if (product == null) { row.DefaultCellStyle.BackColor = Color.White; continue; }

            row.DefaultCellStyle.BackColor = product.StockQty == 0
                ? Color.FromArgb(255, 235, 238)
                : product.StockQty <= product.MinStockQty
                    ? Color.FromArgb(255, 249, 196)
                    : Color.White;
        }
    }

    private void RefreshGrid()
    {
        dgvDetails.DataSource = null;
        dgvDetails.DataSource = _details.ToList();
        HighlightDetailsRows();
    }

    private void UpdateTotal()
    {
        decimal total = _details.Sum(d => d.SubTotal);
        lblTotal.Text = $"Tổng tiền:  {total:N0} đ";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (cmbSupplier.SelectedItem is not Supplier supplier) { Warn("Vui lòng chọn nhà cung cấp."); return; }
        if (_details.Count == 0) { Warn("Phiếu nhập phải có ít nhất 1 sản phẩm."); return; }
        try
        {
            var order = new ImportOrder
            {
                SupplierID = supplier.SupplierID,
                UserID     = SessionManager.CurrentUser!.UserID,
                Note       = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()
            };
            _importBLL.CreateOrder(order, _details);
            MessageBox.Show("Tạo phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnConfirmOrder_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Xác nhận nhập kho? Tồn kho sẽ được cập nhật.", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _importBLL.ConfirmImport(_importID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        if (_importID == 0) { Close(); return; }

        if (MessageBox.Show("Huỷ phiếu nhập này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _importBLL.Cancel(_importID);
            MessageBox.Show("Đã huỷ phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
