using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmProductDetail : Form
{
    private readonly ProductBLL  _productBLL  = new();
    private readonly CategoryBLL _categoryBLL = new();
    private readonly int _productID;
    private Product?     _product;
    private ProductSpec? _spec;
    private bool _autoCode = true;

    private static readonly Dictionary<string, string> _prefixMap = new()
    {
        { "Laptop",       "LTP" },
        { "Desktop",      "DSK" },
        { "Màn hình",     "MON" },
        { "Linh kiện",    "CMP" },
        { "Ngoại vi",     "PHR" },
        { "Mạng",         "NET" },
        { "Nguồn & Case", "PSU" },
    };

    public frmProductDetail(int productID)
    {
        _productID = productID;
        InitializeComponent();
    }

    private void frmProductDetail_Load(object sender, EventArgs e)
    {
        LoadCategories();

        if (_productID > 0)
        {
            lblTitle.Text = "Sửa Sản Phẩm";
            LoadProduct();
        }
        else
        {
            lblTitle.Text = "Thêm Sản Phẩm Mới";
            chkIsActive.Checked = true;
            _spec = new ProductSpec();
        }

        UpdateSpecVisibility();

        // Wire sau khi mọi control đã khởi tạo xong
        txtProductCode.TextChanged += txtProductCode_TextChanged;
    }

    private void LoadCategories()
    {
        try
        {
            var cats = _categoryBLL.GetAll();
            cmbCategory.DataSource    = cats;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember   = "CategoryID";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadProduct()
    {
        try
        {
            _product = _productBLL.GetByID(_productID);
            if (_product == null) { MessageBox.Show("Không tìm thấy sản phẩm.", "Lỗi"); Close(); return; }

            txtProductCode.Text   = _product.ProductCode;
            txtName.Text          = _product.Name;
            txtBrand.Text         = _product.Brand ?? "";
            cmbCategory.SelectedValue = _product.CategoryID;
            txtUnit.Text          = _product.Unit;
            nudCostPrice.Value    = _product.CostPrice;
            nudSellPrice.Value    = _product.SellPrice;
            nudMinStockQty.Value  = _product.MinStockQty;
            txtDescription.Text   = _product.Description ?? "";
            chkIsActive.Checked   = _product.IsActive;
            txtImagePath.Text     = _product.ImagePath ?? "";

            _spec = _productBLL.GetSpec(_productID) ?? new ProductSpec { ProductID = _productID };
            LoadSpec();

            bool hasOrders = _productBLL.IsReferencedInOrders(_productID);
            if (hasOrders)
            {
                txtProductCode.ReadOnly  = true;
                txtProductCode.BackColor = SystemColors.Control;
                cmbCategory.Enabled      = false;
                lblLockedNote.Visible    = true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSpec()
    {
        if (_spec == null) return;
        txtCPU.Text             = _spec.CPU ?? "";
        txtRAM.Text             = _spec.RAM ?? "";
        txtStorage.Text         = _spec.Storage ?? "";
        txtGPU.Text             = _spec.GPU ?? "";
        nudScreenSize.Value     = _spec.ScreenSize.HasValue ? (decimal)_spec.ScreenSize : 0;
        nudBatteryWhr.Value     = _spec.BatteryWhr.HasValue ? _spec.BatteryWhr.Value : 0;
        txtOperatingSystem.Text = _spec.OperatingSystem ?? "";
        txtExtraSpecs.Text      = _spec.ExtraSpecs ?? "";
        UpdateSpecVisibility();
    }

    private void UpdateSpecVisibility()
    {
        string cat = cmbCategory.Text;

        bool showCPU     = cat is "Laptop" or "Desktop" or "Linh kiện";
        bool showRAM     = cat is "Laptop" or "Desktop" or "Linh kiện";
        bool showStorage = cat is "Laptop" or "Desktop" or "Linh kiện";
        bool showGPU     = cat is "Laptop" or "Desktop" or "Linh kiện";
        bool showScreen  = cat is "Laptop" or "Màn hình";
        bool showBattery = cat == "Laptop";
        bool showOS      = cat is "Laptop" or "Desktop";

        pnlCPU.Visible     = showCPU;
        pnlRAM.Visible     = showRAM;
        pnlStorage.Visible = showStorage;
        pnlGPU.Visible     = showGPU;
        pnlScreen.Visible  = showScreen;
        pnlBattery.Visible = showBattery;
        pnlOS.Visible      = showOS;
    }

    private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateSpecVisibility();
        if (_productID == 0 && _autoCode)
            GenerateProductCode();
    }

    private void txtProductCode_TextChanged(object sender, EventArgs e)
    {
        // Người dùng tự nhập → tắt auto-gen
        if (!_autoCode) return;
        string cat = cmbCategory.Text;
        if (_prefixMap.TryGetValue(cat, out var prefix) &&
            txtProductCode.Text.StartsWith(prefix + "-"))
            return; // vẫn là mã tự sinh, không tắt
        _autoCode = false;
    }

    private void GenerateProductCode()
    {
        string cat = cmbCategory.Text;
        if (!_prefixMap.TryGetValue(cat, out var prefix)) return;
        try
        {
            txtProductCode.Text = _productBLL.GetNextCode(prefix);
        }
        catch
        {
            txtProductCode.Text = $"{prefix}-001";
        }
    }

    private void btnBrowseImage_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*",
            Title  = "Chọn ảnh sản phẩm"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
            txtImagePath.Text = dlg.FileName;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var product = new Product
            {
                ProductID   = _productID,
                ProductCode = txtProductCode.Text.Trim(),
                Name        = txtName.Text.Trim(),
                Brand       = string.IsNullOrWhiteSpace(txtBrand.Text) ? null : txtBrand.Text.Trim(),
                CategoryID  = (int)(cmbCategory.SelectedValue ?? 0),
                Unit        = txtUnit.Text.Trim(),
                CostPrice   = nudCostPrice.Value,
                SellPrice   = nudSellPrice.Value,
                MinStockQty = (int)nudMinStockQty.Value,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                IsActive    = chkIsActive.Checked,
                ImagePath   = string.IsNullOrWhiteSpace(txtImagePath.Text) ? null : txtImagePath.Text.Trim()
            };

            var spec = new ProductSpec
            {
                ProductID       = _productID,
                ProductType     = cmbCategory.Text,
                CPU             = NullIfEmpty(txtCPU.Text),
                RAM             = NullIfEmpty(txtRAM.Text),
                Storage         = NullIfEmpty(txtStorage.Text),
                GPU             = NullIfEmpty(txtGPU.Text),
                ScreenSize      = nudScreenSize.Value > 0 ? nudScreenSize.Value : null,
                BatteryWhr      = nudBatteryWhr.Value > 0 ? (int?)nudBatteryWhr.Value : null,
                OperatingSystem = NullIfEmpty(txtOperatingSystem.Text),
                ExtraSpecs      = NullIfEmpty(txtExtraSpecs.Text)
            };

            if (_productID == 0)
                _productBLL.Add(product, spec);
            else
                _productBLL.Update(product, spec);

            MessageBox.Show(
                _productID == 0 ? "Thêm sản phẩm thành công!" : "Cập nhật sản phẩm thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static string? NullIfEmpty(string s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
