using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmCategoryDetail : Form
{
    private readonly CategoryBLL _categoryBLL = new();
    private readonly Category? _existing;

    public frmCategoryDetail(Category? existing)
    {
        _existing = existing;
        InitializeComponent();
    }

    private void frmCategoryDetail_Load(object sender, EventArgs e)
    {
        if (_existing == null)
        {
            lblTitle.Text = "Thêm Danh Mục";
        }
        else
        {
            lblTitle.Text     = "Sửa Danh Mục";
            txtName.Text      = _existing.Name;
            txtDescription.Text = _existing.Description ?? "";
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        var cat = new Category
        {
            CategoryID  = _existing?.CategoryID ?? 0,
            Name        = txtName.Text.Trim(),
            Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
        };
        try
        {
            if (_existing == null)
                _categoryBLL.Add(cat);
            else
                _categoryBLL.Update(cat);

            MessageBox.Show(_existing == null ? "Thêm danh mục thành công!" : "Cập nhật thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
