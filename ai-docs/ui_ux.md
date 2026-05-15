# ui_ux.md — Quy Ước Giao Diện WinForms

---

## 7. Quy Ước Hiển Thị UI (WinForms)

### Màu Sắc

| Thành phần | Màu | Hex |
|---|---|---|
| Background chính | Xám nhạt | `#F5F5F5` |
| Sidebar / Panel điều hướng | Navy đậm | `#1E3A5F` |
| Text trên Sidebar | Trắng | `#FFFFFF` |
| Nút Thêm (Add) | Xanh dương | `#2196F3` |
| Nút Sửa (Edit) | Cam | `#FF9800` |
| Nút Xóa (Delete) | Đỏ | `#F44336` |
| Nút Xác nhận (Confirm) | Xanh lá | `#4CAF50` |
| Nút Huỷ (Cancel) | Xám | `#9E9E9E` |
| Highlight tồn kho thấp | Vàng nhạt | `#FFF9C4` |
| Highlight tồn kho = 0 | Đỏ nhạt | `#FFEBEE` |

---

### Typography

| Vị trí | Font | Cỡ | Style |
|---|---|---|---|
| Tiêu đề form | Segoe UI | 14pt | Bold |
| Tiêu đề nhóm | Segoe UI | 11pt | Bold |
| Label thông thường | Segoe UI | 10pt | Regular |
| Dữ liệu trong DataGridView | Segoe UI | 9pt | Regular |
| Nút bấm | Segoe UI | 10pt | Regular |

---

### Quy Tắc Đặt Tên Controls

| Loại Control | Prefix | Ví dụ |
|---|---|---|
| Button | `btn` | `btnAdd`, `btnEdit`, `btnDelete` |
| TextBox | `txt` | `txtProductName`, `txtSearch` |
| Label | `lbl` | `lblTitle`, `lblTotal` |
| DataGridView | `dgv` | `dgvProducts`, `dgvDetails` |
| ComboBox | `cmb` | `cmbCategory`, `cmbStatus` |
| DateTimePicker | `dtpk` | `dtpkFromDate`, `dtpkToDate` |
| GroupBox | `grp` | `grpFilter`, `grpSpecs` |
| TabControl | `tab` | `tabProductDetail` |
| TabPage | `tp` | `tpGeneral`, `tpSpecs` |
| NumericUpDown | `nud` | `nudQuantity`, `nudMinStock` |
| PictureBox | `pic` | `picProduct` |
| CheckBox | `chk` | `chkIsActive` |
| Panel | `pnl` | `pnlSidebar`, `pnlContent` |

---

### DataGridView — Quy Tắc Bắt Buộc

```csharp
// Thiết lập DataGridView hiển thị danh sách:
dgvProducts.ReadOnly = true;
dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
dgvProducts.MultiSelect = false;
dgvProducts.AllowUserToAddRows = false;
dgvProducts.AllowUserToDeleteRows = false;
dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

// Ẩn cột ID (không hiển thị cho user)
dgvProducts.Columns["ProductID"].Visible = false;
```

#### Highlight tồn kho thấp
```csharp
// Trong event DataBindingComplete hoặc sau khi load dữ liệu:
foreach (DataGridViewRow row in dgvProducts.Rows)
{
    int stock    = Convert.ToInt32(row.Cells["StockQty"].Value);
    int minStock = Convert.ToInt32(row.Cells["MinStockQty"].Value);

    if (stock == 0)
        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238); // Đỏ nhạt
    else if (stock <= minStock)
        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 196); // Vàng nhạt
}
```

---

### Format Hiển Thị Số Tiền (VNĐ)

```csharp
// Hiển thị giá tiền Việt Nam
lblSellPrice.Text = product.SellPrice.ToString("N0") + " đ";
// Kết quả: "15,990,000 đ"

// Trong DataGridView — format cột giá:
dgvProducts.Columns["SellPrice"].DefaultCellStyle.Format = "N0";
dgvProducts.Columns["SellPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
```

---

### Layout Form Chuẩn

```
┌─────────────────────────────────────────────────────┐
│  [Icon] Tiêu đề Form                    [_][□][X]   │
├──────────────┬──────────────────────────────────────┤
│              │  [grpFilter] Bộ lọc                  │
│  Sidebar     │  txtSearch  cmbCategory  btnSearch    │
│  (pnlSide)   │                                      │
│              │  [dgvMain] — Danh sách chính          │
│  ► Sản phẩm  │  (chiếm ~60% chiều cao)              │
│  ► Nhập kho  │                                      │
│  ► Xuất kho  ├──────────────────────────────────────┤
│  ► Tồn kho   │  [btnAdd] [btnEdit] [btnDelete]       │
│  ► Báo cáo   │                          [btnClose]   │
│              │                                      │
└──────────────┴──────────────────────────────────────┘
```

---

### frmProductDetail — Layout 2 Tab

```
┌─────────────────────────────────────────────────────┐
│  Thêm / Sửa Sản Phẩm                               │
├─────────────────────────────────────────────────────┤
│  ┌─[Thông tin chung]──┐  ┌─[Thông số kỹ thuật]──┐  │
│  │ (tab đang chọn)    │  │                       │  │
│  └────────────────────┘  └───────────────────────┘  │
│                                                     │
│  [Nội dung tab đang hiển thị]                       │
│                                                     │
│                          [btnSave]   [btnCancel]    │
└─────────────────────────────────────────────────────┘
```

**Tab "Thông tin chung"**: ProductCode, Name, Brand, cmbCategory, Unit, CostPrice, SellPrice, MinStockQty, Description (multiline), picProduct + btnBrowseImage.

**Tab "Thông số kỹ thuật"**: `cmbProductType` ở trên cùng → khi thay đổi, ẩn/hiện các `GroupBox` tương ứng (grpCPU, grpRAM, grpStorage, grpDisplay, grpGPU...) + `txtExtraSpecs` luôn hiển thị.

---

### Thông Báo Chuẩn (MessageBox)

```csharp
// Thành công
MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo",
    MessageBoxButtons.OK, MessageBoxIcon.Information);

// Lỗi
MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
    MessageBoxButtons.OK, MessageBoxIcon.Error);

// Xác nhận xóa
var result = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận",
    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
if (result == DialogResult.Yes) { /* xóa */ }

// Cảnh báo
MessageBox.Show("Tồn kho không đủ để xuất!", "Cảnh báo",
    MessageBoxButtons.OK, MessageBoxIcon.Warning);
```
