using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmExportOrder : Form
{
    private readonly ExportOrderBLL _exportBLL = new();
    private List<ExportOrder> _orders = new();

    public frmExportOrder() { InitializeComponent(); }

    private void frmExportOrder_Load(object sender, EventArgs e) => LoadOrders();

    private void LoadOrders()
    {
        try
        {
            _orders = _exportBLL.GetAll();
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
            filtered = filtered.Where(o => o.ExportDate.Date >= dtpkFrom.Value.Date);
        if (chkToDate.Checked)
            filtered = filtered.Where(o => o.ExportDate.Date <= dtpkTo.Value.Date);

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
            if (row.DataBoundItem is not ExportOrder o) continue;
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
        if (new frmExportOrderDetail(0).ShowDialog() == DialogResult.OK)
            LoadOrders();
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu xuất."); return; }
        new frmExportOrderDetail(order.ExportID).ShowDialog();
        LoadOrders();
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu xuất."); return; }
        if (order.Status != "Pending") { Warn("Chỉ xác nhận được phiếu đang chờ duyệt."); return; }

        if (MessageBox.Show($"Xác nhận xuất kho phiếu '{order.ExportCode}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _exportBLL.ConfirmExport(order.ExportID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu xuất."); return; }
        if (order.Status != "Pending") { Warn("Chỉ huỷ được phiếu đang chờ duyệt."); return; }

        if (MessageBox.Show($"Huỷ phiếu xuất '{order.ExportCode}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _exportBLL.Cancel(order.ExportID);
            MessageBox.Show("Đã huỷ phiếu xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var order = GetSelected();
        if (order == null) { Warn("Vui lòng chọn phiếu xuất."); return; }
        if (order.Status != "Pending") { Warn("Chỉ được xóa phiếu xuất đang ở trạng thái Pending."); return; }

        if (MessageBox.Show(
            $"Xóa vĩnh viễn phiếu xuất '{order.ExportCode}'?\nHành động này không thể hoàn tác.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _exportBLL.Delete(order.ExportID);
            MessageBox.Show("Đã xóa phiếu xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void chkFromDate_CheckedChanged(object sender, EventArgs e) => dtpkFrom.Enabled = chkFromDate.Checked;
    private void chkToDate_CheckedChanged(object sender, EventArgs e)   => dtpkTo.Enabled   = chkToDate.Checked;

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)
    {
        chkFromDate.Checked = chkToDate.Checked = false;
        cmbStatus.SelectedIndex = 0;
        ApplyFilter();
    }
    private void btnRefresh_Click(object sender, EventArgs e) => LoadOrders();

    private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnView_Click(sender, EventArgs.Empty);
    }

    private ExportOrder? GetSelected() =>
        dgvOrders.SelectedRows.Count > 0 ? dgvOrders.SelectedRows[0].DataBoundItem as ExportOrder : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
