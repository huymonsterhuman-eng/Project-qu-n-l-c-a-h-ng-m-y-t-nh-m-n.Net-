using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmProduct : Form
{
    private readonly ProductBLL  _productBLL  = new();
    private readonly CategoryBLL _categoryBLL = new();
    private List<Product> _products = new();

    public frmProduct()
    {
        InitializeComponent();
    }

    private void frmProduct_Load(object sender, EventArgs e)
    {
        LoadCategories();
        LoadProducts();

        bool isAdmin = SessionManager.IsAdmin;
        btnAdd.Visible        = isAdmin;
        btnEdit.Visible       = isAdmin;
        btnDeactivate.Visible = isAdmin;
        btnDelete.Visible     = isAdmin;
    }

    private void LoadCategories()
    {
        try
        {
            var items = new List<Category> { new() { CategoryID = 0, Name = "-- Tất cả danh mục --" } };
            items.AddRange(_categoryBLL.GetAll());
            cmbCategory.DataSource    = items;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember   = "CategoryID";
            cmbCategory.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadProducts()
    {
        try
        {
            _products = _productBLL.GetAll(chkShowInactive.Checked);
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        string search    = txtSearch.Text.Trim().ToLower();
        int    catID     = (int)(cmbCategory.SelectedValue ?? 0);

        var filtered = _products.AsEnumerable();

        if (!string.IsNullOrEmpty(search))
            filtered = filtered.Where(p =>
                p.Name.ToLower().Contains(search) ||
                p.ProductCode.ToLower().Contains(search) ||
                (p.Brand?.ToLower().Contains(search) ?? false));

        if (catID > 0)
            filtered = filtered.Where(p => p.CategoryID == catID);

        dgvProducts.DataSource = filtered.ToList();
        HighlightStockRows();
        lblCount.Text = $"Hiển thị: {dgvProducts.RowCount} sản phẩm";
    }

    private void HighlightStockRows()
    {
        foreach (DataGridViewRow row in dgvProducts.Rows)
        {
            if (row.DataBoundItem is not Product p) continue;
            if (!p.IsActive)
                row.DefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224); // xám — ngưng KD
            else if (p.StockQty == 0)
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238); // đỏ nhạt — hết hàng
            else if (p.StockQty <= p.MinStockQty)
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 196); // vàng nhạt — sắp hết
            else
                row.DefaultCellStyle.BackColor = Color.White;
        }
    }

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbCategory.SelectedIndex = 0;
        chkShowInactive.Checked = false;
        ApplyFilter();
    }

    private void chkShowInactive_CheckedChanged(object sender, EventArgs e) => LoadProducts();

    private void dgvProducts_SelectionChanged(object sender, EventArgs e)
    {
        if (!SessionManager.IsAdmin) return;
        var product = GetSelectedProduct();
        btnDeactivate.Text = product == null || product.IsActive ? "⊘ Vô hiệu" : "✓ Kích hoạt";
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadProducts();

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var form = new frmProductDetail(0);
        if (form.ShowDialog() == DialogResult.OK)
            LoadProducts();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var product = GetSelectedProduct();
        if (product == null)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var form = new frmProductDetail(product.ProductID);
        if (form.ShowDialog() == DialogResult.OK)
            LoadProducts();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var product = GetSelectedProduct();
        if (product == null)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Bạn có chắc muốn XÓA VĨNH VIỄN sản phẩm '{product.Name}'?\n" +
            "Hành động này không thể hoàn tác!",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _productBLL.Delete(product.ProductID);
            MessageBox.Show("Đã xóa sản phẩm thành công.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Không thể xóa",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDeactivate_Click(object sender, EventArgs e)
    {
        var product = GetSelectedProduct();
        if (product == null)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string action = product.IsActive ? "vô hiệu hóa" : "kích hoạt lại";
        var confirm = MessageBox.Show($"Bạn có muốn {action} sản phẩm '{product.Name}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;
        try
        {
            _productBLL.SetActive(product.ProductID, !product.IsActive);
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (SessionManager.IsAdmin) btnEdit_Click(sender, EventArgs.Empty);
    }

    private void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) ApplyFilter();
    }

    private Product? GetSelectedProduct()
    {
        if (dgvProducts.SelectedRows.Count == 0) return null;
        return dgvProducts.SelectedRows[0].DataBoundItem as Product;
    }
}
