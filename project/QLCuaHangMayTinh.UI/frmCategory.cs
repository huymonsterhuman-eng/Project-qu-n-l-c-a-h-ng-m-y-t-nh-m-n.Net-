using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmCategory : Form
{
    private readonly CategoryBLL _categoryBLL = new();
    private List<Category> _categories = new();

    public frmCategory() { InitializeComponent(); }

    private void frmCategory_Load(object sender, EventArgs e) => LoadCategories();

    private void LoadCategories()
    {
        try
        {
            _categories = _categoryBLL.GetAll();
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
            ? _categories
            : _categories.Where(c => c.Name.ToLower().Contains(keyword) ||
                (c.Description?.ToLower().Contains(keyword) ?? false)).ToList();

        dgvCategories.DataSource = filtered;
        lblCount.Text = $"{filtered.Count} danh mục";
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new frmCategoryDetail(null);
        if (dlg.ShowDialog() == DialogResult.OK) LoadCategories();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var cat = GetSelected();
        if (cat == null) { Warn("Vui lòng chọn danh mục."); return; }
        using var dlg = new frmCategoryDetail(cat);
        if (dlg.ShowDialog() == DialogResult.OK) LoadCategories();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var cat = GetSelected();
        if (cat == null) { Warn("Vui lòng chọn danh mục."); return; }
        if (MessageBox.Show($"Xóa danh mục '{cat.Name}'?\n(Không thể xóa nếu đang có sản phẩm.)",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _categoryBLL.Delete(cat.CategoryID);
            LoadCategories();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e) { txtSearch.Clear(); ApplyFilter(); }

    private Category? GetSelected() =>
        dgvCategories.SelectedRows.Count > 0 ? dgvCategories.SelectedRows[0].DataBoundItem as Category : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void grpFilter_Enter(object sender, EventArgs e)
    {

    }
}
