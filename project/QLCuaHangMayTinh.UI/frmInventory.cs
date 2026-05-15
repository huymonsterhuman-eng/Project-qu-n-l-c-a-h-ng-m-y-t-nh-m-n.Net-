using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmInventory : Form
{
    private readonly ProductBLL        _productBLL = new();
    private readonly CategoryBLL       _categoryBLL = new();
    private readonly InventoryBatchBLL _batchBLL = new();
    private List<StockReportItem> _allItems = new();

    public frmInventory() { InitializeComponent(); }

    private void frmInventory_Load(object sender, EventArgs e)
    {
        LoadCategories();
        LoadData();
    }

    private void LoadCategories()
    {
        try
        {
            var cats = _categoryBLL.GetAll();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("-- Tất cả --");
            foreach (var c in cats)
                cmbCategory.Items.Add(c.Name);
            cmbCategory.SelectedIndex = 0;
        }
        catch { cmbCategory.SelectedIndex = 0; }
    }

    private void LoadData()
    {
        try
        {
            _allItems = _productBLL.GetStockReport();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        var filtered = _allItems.AsEnumerable();

        string keyword = txtSearch.Text.Trim().ToLower();
        if (!string.IsNullOrEmpty(keyword))
            filtered = filtered.Where(i =>
                i.ProductCode.ToLower().Contains(keyword) ||
                i.ProductName.ToLower().Contains(keyword) ||
                (i.Brand?.ToLower().Contains(keyword) ?? false));

        string cat = cmbCategory.SelectedItem?.ToString() ?? "";
        if (cat != "-- Tất cả --" && !string.IsNullOrEmpty(cat))
            filtered = filtered.Where(i => i.Category == cat);

        string status = cmbStatus.SelectedItem?.ToString() ?? "";
        filtered = status switch
        {
            "Còn hàng" => filtered.Where(i => i.StockQty > i.MinStockQty),
            "Sắp hết"  => filtered.Where(i => i.StockQty > 0 && i.StockQty <= i.MinStockQty),
            "Hết hàng" => filtered.Where(i => i.StockQty == 0),
            _          => filtered
        };

        dgvStock.DataSource = filtered.ToList();
        ConfigureStockColumns();
        lblCount.Text = $"Hiển thị: {dgvStock.RowCount} sản phẩm";
        HighlightRows();
        ClearBatchDetail();
    }

    private void ConfigureStockColumns()
    {
        // (name, headerText, visible, format, alignment)
        SetCol("ProductID",    null,             false);
        SetCol("ProductCode",  "Mã SP");
        SetCol("ProductName",  "Tên sản phẩm");
        SetCol("Brand",        "Thương hiệu");
        SetCol("Category",     "Danh mục");
        SetCol("StockQty",     "Tồn kho",        true,  "",    DataGridViewContentAlignment.MiddleCenter);
        SetCol("MinStockQty",  null,             false);
        SetCol("CostPrice",    "Giá vốn",        true,  "N0",  DataGridViewContentAlignment.MiddleRight);
        SetCol("SellPrice",    "Giá bán",        true,  "N0",  DataGridViewContentAlignment.MiddleRight);
        SetCol("AvailableQty", null,             false);
        SetCol("StockStatus",  "Trạng thái");
    }

    private void SetCol(string name, string? header, bool visible = true,
        string format = "", DataGridViewContentAlignment align = DataGridViewContentAlignment.NotSet)
    {
        var col = dgvStock.Columns[name];
        if (col == null) return;
        col.Visible = visible;
        if (header != null) col.HeaderText = header;
        if (format != "") col.DefaultCellStyle.Format = format;
        if (align != DataGridViewContentAlignment.NotSet)
            col.DefaultCellStyle.Alignment = align;
    }

    private void HighlightRows()
    {
        foreach (DataGridViewRow row in dgvStock.Rows)
        {
            if (row.DataBoundItem is not StockReportItem item) continue;
            row.DefaultCellStyle.BackColor = item.StockQty == 0
                ? Color.FromArgb(255, 235, 238)
                : item.StockQty <= item.MinStockQty
                    ? Color.FromArgb(255, 249, 196)
                    : Color.White;
        }
    }

    private void LoadBatchDetail(StockReportItem item)
    {
        try
        {
            var batches = _batchBLL.GetByProduct(item.ProductID);
            dgvBatch.DataSource = batches;
            grpBatchDetail.Text = $"Chi tiết lô hàng:  {item.ProductCode} — {item.ProductName}";

            // Tô màu đỏ những lô đã hết
            foreach (DataGridViewRow row in dgvBatch.Rows)
            {
                if (row.DataBoundItem is BatchDetail b && b.RemainingQty == 0)
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(183, 28, 28);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải lô hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearBatchDetail()
    {
        dgvBatch.DataSource = null;
        grpBatchDetail.Text = "Chi tiết lô hàng  ←  chọn sản phẩm ở trên";
    }

    private void dgvStock_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvStock.CurrentRow?.DataBoundItem is StockReportItem item)
            LoadBatchDetail(item);
        else
            ClearBatchDetail();
    }

    private void dgvBatch_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value == null) return;
        string colName = dgvBatch.Columns[e.ColumnIndex].Name;
        if (colName == "colImportDate" && e.Value is DateTime dt)
            e.Value = dt.ToString("dd/MM/yyyy");
        else if (colName == "colUnitPrice" && e.Value is decimal price)
            e.Value = price.ToString("N0") + " ₫";
    }

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbCategory.SelectedIndex = 0;
        cmbStatus.SelectedIndex = 0;
        ApplyFilter();
    }
    private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

    private void dgvStock_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
}
