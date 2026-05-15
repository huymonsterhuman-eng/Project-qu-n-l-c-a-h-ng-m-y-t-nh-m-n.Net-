using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmSupplierDetail : Form
{
    private readonly SupplierBLL _supplierBLL = new();
    private readonly int _supplierID;

    public frmSupplierDetail(int supplierID)
    {
        _supplierID = supplierID;
        InitializeComponent();
    }

    private void frmSupplierDetail_Load(object sender, EventArgs e)
    {
        if (_supplierID == 0)
        {
            lblTitle.Text = "Thêm Nhà Cung Cấp";
        }
        else
        {
            lblTitle.Text = "Sửa Nhà Cung Cấp";
            LoadSupplier();
        }
    }

    private void LoadSupplier()
    {
        try
        {
            var sup = _supplierBLL.GetByID(_supplierID);
            if (sup == null) { Close(); return; }
            txtName.Text    = sup.Name;
            txtPhone.Text   = sup.Phone    ?? "";
            txtEmail.Text   = sup.Email    ?? "";
            txtAddress.Text = sup.Address  ?? "";
            txtContact.Text = sup.ContactPerson ?? "";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        var sup = new Supplier
        {
            SupplierID    = _supplierID,
            Name          = txtName.Text.Trim(),
            Phone         = string.IsNullOrWhiteSpace(txtPhone.Text)   ? null : txtPhone.Text.Trim(),
            Email         = string.IsNullOrWhiteSpace(txtEmail.Text)   ? null : txtEmail.Text.Trim(),
            Address       = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
            ContactPerson = string.IsNullOrWhiteSpace(txtContact.Text) ? null : txtContact.Text.Trim(),
            IsActive      = true
        };
        try
        {
            if (_supplierID == 0)
                _supplierBLL.Add(sup);
            else
                _supplierBLL.Update(sup);

            MessageBox.Show(_supplierID == 0 ? "Thêm nhà cung cấp thành công!" : "Cập nhật thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
