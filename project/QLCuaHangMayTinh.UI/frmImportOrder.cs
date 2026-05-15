using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmImportOrder : Form
{
    private readonly ImportOrderBLL _importBLL = new();
    private readonly SupplierBLL _supplierBLL = new();
    private List<ImportOrder> _orders = new();

    public frmImportOrder() { InitializeComponent(); }

    private void frmImportOrder_Load(object sender, EventArgs e)
    {
        LoadSuppliers();
        LoadOrders();
    }

    private void LoadSuppliers()
    {
        try
        {
            var items = new List<Supplier> { new() { SupplierID = 0, Name = "-- Tất cả NCC --" } };
            items.AddRange(_supplierBLL.GetAll());
            cmbSupplier.DataSource = items;
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.SelectedIndex = 0;
        }
        catch { }
    }

    private void LoadOrders()
    {
        try
        {
            _orders = _importBLL.GetAll();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        var filtered = _orders.AsEnumerable();

        if (chkFromDate.Checked)
            filtered = filtered.Where(o => o.ImportDate.Date >= dtpkFrom.Value.Date);
        if (chkToDate.Checked)
            filtered = filtered.Where(o => o.ImportDate.Date <= dtpkTo.Value.Date);

        int supplierID = (int)(cmbSupplier.SelectedValue ?? 0);
        if (supplierID > 0)
            filtered = filtered.Where(o => o.SupplierID == supplierID);

        string status = cmbStatus.SelectedItem?.ToString() ?? "";
        if (status != "-- Tất cả --")
            filtered = filtered.Where(o => o.Status == status);

        dgvOrders.DataSource = filtered.ToList();
        lblCount.Text = $"Hiển thị: {dgvOrders.RowCount} phiếu";
        HighlightRows();
    }

    private void HighlightRows()
    {
        foreach (DataGridViewRow row in dgvOrders.Rows)
        {
            if (row.DataBoundItem is not ImportOrder o) continue;
            row.DefaultCellStyle.BackColor = o.Status switch
            {
                "Confirmed" => Color.FromArgb(232, 245, 233),
                "Cancelled" => Color.FromArgb(245, 245, 245),
                _ => Color.White
            };
        }
    }

    private void btnNew_Click(object sender, EventArgs e)
    {
        if (new frmImportOrderDetail(0).ShowDialog() == DialogResult.OK)
            LoadOrders();
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu nhập."); return; }
        new frmImportOrderDetail(order.ImportID).ShowDialog();
        LoadOrders();
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu nhập."); return; }
        if (order.Status != "Pending") { Warn("Chỉ xác nhận được phiếu đang chờ duyệt."); return; }

        if (MessageBox.Show($"Xác nhận nhập kho phiếu '{order.ImportCode}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _importBLL.ConfirmImport(order.ImportID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu nhập."); return; }
        if (order.Status != "Pending") { Warn("Chỉ huỷ được phiếu đang chờ duyệt."); return; }

        if (MessageBox.Show($"Huỷ phiếu nhập '{order.ImportCode}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _importBLL.Cancel(order.ImportID);
            MessageBox.Show("Đã huỷ phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu nhập."); return; }
        if (order.Status != "Pending") { Warn("Chỉ được xóa phiếu nhập đang ở trạng thái Pending."); return; }

        if (MessageBox.Show(
            $"Xóa vĩnh viễn phiếu nhập '{order.ImportCode}'?\nHành động này không thể hoàn tác.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _importBLL.Delete(order.ImportID);
            MessageBox.Show("Đã xóa phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void chkFromDate_CheckedChanged(object sender, EventArgs e) => dtpkFrom.Enabled = chkFromDate.Checked;
    private void chkToDate_CheckedChanged(object sender, EventArgs e) => dtpkTo.Enabled = chkToDate.Checked;

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)
    {
        chkFromDate.Checked = chkToDate.Checked = false;
        cmbSupplier.SelectedIndex = 0;
        cmbStatus.SelectedIndex = 0;
        ApplyFilter();
    }
    private void btnRefresh_Click(object sender, EventArgs e) => LoadOrders();

    private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnView_Click(sender, EventArgs.Empty);
    }

    private ImportOrder? GetSelected() =>
        dgvOrders.SelectedRows.Count > 0 ? dgvOrders.SelectedRows[0].DataBoundItem as ImportOrder : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void dtpkTo_ValueChanged(object sender, EventArgs e)
    {

    }
}
