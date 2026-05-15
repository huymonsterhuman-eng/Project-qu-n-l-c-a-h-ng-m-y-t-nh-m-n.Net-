using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmOrder : Form
{
    private readonly SalesOrderBLL _orderBLL = new();
    private List<SalesOrder> _orders = new();

    public frmOrder() { InitializeComponent(); }

    private void frmOrder_Load(object sender, EventArgs e) => LoadOrders();

    private void LoadOrders()
    {
        try
        {
            _orders = _orderBLL.GetAll();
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
            filtered = filtered.Where(o => o.OrderDate.Date >= dtpkFrom.Value.Date);
        if (chkToDate.Checked)
            filtered = filtered.Where(o => o.OrderDate.Date <= dtpkTo.Value.Date);

        string status = cmbStatus.SelectedItem?.ToString() ?? "";
        if (status != "-- Tất cả --")
            filtered = filtered.Where(o => o.Status == status);

        dgvOrders.DataSource = filtered.ToList();
        lblCount.Text = $"Hiển thị: {dgvOrders.RowCount} đơn";
        HighlightRows();
    }

    private void HighlightRows()
    {
        foreach (DataGridViewRow row in dgvOrders.Rows)
        {
            if (row.DataBoundItem is not SalesOrder o) continue;
            row.DefaultCellStyle.BackColor = o.Status switch
            {
                "Confirmed" => Color.FromArgb(232, 245, 233),
                "Cancelled" => Color.FromArgb(245, 245, 245),
                _           => Color.White
            };
        }
    }

    private void btnNew_Click(object sender, EventArgs e)
    {
        if (new frmOrderDetail(0).ShowDialog() == DialogResult.OK)
            LoadOrders();
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn đơn hàng."); return; }
        new frmOrderDetail(order.OrderID).ShowDialog();
        LoadOrders();
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn đơn hàng."); return; }
        if (order.Status != "Pending") { Warn("Chỉ xác nhận được đơn hàng đang chờ duyệt."); return; }

        if (MessageBox.Show($"Xác nhận đơn hàng '{order.OrderCode}'?\nTồn kho sẽ được trừ.", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _orderBLL.ConfirmOrder(order.OrderID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Xác nhận đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn đơn hàng."); return; }
        if (order.Status != "Pending") { Warn("Chỉ huỷ được đơn hàng đang chờ duyệt."); return; }

        if (MessageBox.Show($"Huỷ đơn hàng '{order.OrderCode}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _orderBLL.Cancel(order.OrderID);
            MessageBox.Show("Đã huỷ đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn đơn hàng."); return; }
        if (order.Status != "Pending") { Warn("Chỉ được xóa đơn hàng đang ở trạng thái Pending."); return; }

        if (MessageBox.Show(
            $"Xóa vĩnh viễn đơn hàng '{order.OrderCode}'?\nHành động này không thể hoàn tác.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _orderBLL.Delete(order.OrderID);
            MessageBox.Show("Đã xóa đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void chkFromDate_CheckedChanged(object sender, EventArgs e) => dtpkFrom.Enabled = chkFromDate.Checked;
    private void chkToDate_CheckedChanged(object sender, EventArgs e)   => dtpkTo.Enabled   = chkToDate.Checked;
    private void btnSearch_Click(object sender, EventArgs e)             => ApplyFilter();
    private void btnRefresh_Click(object sender, EventArgs e)            => LoadOrders();

    private void btnReset_Click(object sender, EventArgs e)
    {
        chkFromDate.Checked = chkToDate.Checked = false;
        cmbStatus.SelectedIndex = 0;
        ApplyFilter();
    }

    private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnView_Click(sender, EventArgs.Empty);
    }

    private SalesOrder? GetSelected() =>
        dgvOrders.SelectedRows.Count > 0 ? dgvOrders.SelectedRows[0].DataBoundItem as SalesOrder : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
