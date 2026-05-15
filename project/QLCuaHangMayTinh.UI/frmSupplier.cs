using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmSupplier : Form
{
    private readonly SupplierBLL     _supplierBLL = new();
    private readonly ImportOrderBLL  _importBLL   = new();
    private List<Supplier> _suppliers = new();

    public frmSupplier() { InitializeComponent(); }

    private void frmSupplier_Load(object sender, EventArgs e)
    {
        LoadSuppliers();
        btnDelete.Visible = SessionManager.IsAdmin;
    }

    private void LoadSuppliers()
    {
        try
        {
            _suppliers = _supplierBLL.GetAll();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        string keyword = txtSearch.Text.Trim().ToLower();
        var filtered = string.IsNullOrEmpty(keyword)
            ? _suppliers
            : _suppliers.Where(s =>
                s.Name.ToLower().Contains(keyword) ||
                (s.Phone?.ToLower().Contains(keyword) ?? false) ||
                (s.Email?.ToLower().Contains(keyword) ?? false)).ToList();

        dgvSuppliers.DataSource = filtered;
        lblCount.Text = $"{dgvSuppliers.RowCount} NCC";
        dgvHistory.DataSource = null;
    }

    private void dgvSuppliers_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvSuppliers.SelectedRows.Count == 0) return;
        if (dgvSuppliers.SelectedRows[0].DataBoundItem is not Supplier sup) return;
        LoadHistory(sup.SupplierID);
    }

    private void LoadHistory(int supplierID)
    {
        try
        {
            var orders = _importBLL.GetBySupplierID(supplierID);
            dgvHistory.DataSource = orders;
            HighlightHistory();
        }
        catch { dgvHistory.DataSource = null; }
    }

    private void HighlightHistory()
    {
        foreach (DataGridViewRow row in dgvHistory.Rows)
        {
            if (row.DataBoundItem is not ImportOrder o) continue;
            row.DefaultCellStyle.BackColor = o.Status switch
            {
                "Confirmed" => Color.FromArgb(232, 245, 233),
                "Cancelled" => Color.FromArgb(245, 245, 245),
                _           => Color.White
            };
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new frmSupplierDetail(0);
        if (dlg.ShowDialog() == DialogResult.OK) LoadSuppliers();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var sup = GetSelected();
        if (sup == null) { Warn("Vui lòng chọn nhà cung cấp."); return; }
        using var dlg = new frmSupplierDetail(sup.SupplierID);
        if (dlg.ShowDialog() == DialogResult.OK) LoadSuppliers();
    }

    private void btnDeactivate_Click(object sender, EventArgs e)
    {
        var sup = GetSelected();
        if (sup == null) { Warn("Vui lòng chọn nhà cung cấp."); return; }
        string action = sup.IsActive ? "vô hiệu hóa" : "kích hoạt";
        if (MessageBox.Show($"Bạn có muốn {action} '{sup.Name}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _supplierBLL.SetActive(sup.SupplierID, !sup.IsActive);
            LoadSuppliers();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var sup = GetSelected();
        if (sup == null) { Warn("Vui lòng chọn nhà cung cấp cần xóa."); return; }

        var confirm = MessageBox.Show(
            $"Bạn có chắc muốn XÓA VĨNH VIỄN nhà cung cấp '{sup.Name}'?\n" +
            "Hành động này không thể hoàn tác!",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _supplierBLL.Delete(sup.SupplierID);
            MessageBox.Show("Đã xóa nhà cung cấp thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadSuppliers();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Không thể xóa",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)  { txtSearch.Clear(); ApplyFilter(); }

    private Supplier? GetSelected() =>
        dgvSuppliers.SelectedRows.Count > 0 ? dgvSuppliers.SelectedRows[0].DataBoundItem as Supplier : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
