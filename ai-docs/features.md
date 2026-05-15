# features.md — Chức Năng & Luồng Nghiệp Vụ

---

## 6. Các Chức Năng & Forms

### Phân Quyền

| Role | Quyền hạn |
|---|---|
| `Admin` | Toàn quyền: CRUD tất cả, quản lý user, xem báo cáo. **Không được đổi role tài khoản 'admin'** |
| `Staff` | Nhập/xuất kho, đơn hàng, xem sản phẩm, xem tồn kho. KHÔNG quản lý user, KHÔNG xem báo cáo |

---

### Danh Sách Forms

| Form | Mô tả | Quyền truy cập |
|---|---|---|
| `frmLogin` | Đăng nhập bằng username/password | Tất cả |
| `frmMain` | Dashboard — menu điều hướng chính | Tất cả |
| `frmProduct` | Danh sách sản phẩm, tìm kiếm, lọc theo danh mục | Tất cả |
| `frmProductDetail` | Thêm / sửa sản phẩm + **tab thông số kỹ thuật** | Admin |
| `frmCategory` | Quản lý danh mục sản phẩm | Admin |
| `frmSupplier` | Quản lý nhà cung cấp + lịch sử nhập theo NCC | Admin |
| `frmImportOrder` | Danh sách phiếu nhập kho, lọc theo ngày/NCC | Tất cả |
| `frmImportOrderDetail` | Tạo mới / xem chi tiết phiếu nhập | Tất cả |
| `frmExportOrder` | Danh sách phiếu xuất kho | Tất cả |
| `frmExportOrderDetail` | Tạo mới / xem chi tiết phiếu xuất. **Giá bán khóa readonly** | Tất cả |
| `frmOrder` | Danh sách đơn hàng bán | Tất cả |
| `frmOrderDetail` | Tạo mới / xem chi tiết đơn hàng. **Giá bán khóa readonly** | Tất cả |
| `frmInventory` | Xem tồn kho, highlight hàng sắp hết | Tất cả |
| `frmReport` | Báo cáo thống kê: KPI tổng quan, nhập kho, xuất kho, top sản phẩm | Admin |
| `frmUserManagement` | Quản lý tài khoản người dùng | Admin only |

---

### Chi Tiết Từng Chức Năng

#### 1. 🔐 Đăng Nhập & Phân Quyền (`frmLogin`)
- Nhập username/password → xác thực BCrypt hash.
- Lưu thông tin user hiện tại vào `SessionManager` (static class).
- Redirect sang `frmMain`; các menu chỉ hiện theo Role.

#### 2. 📦 Quản Lý Sản Phẩm (`frmProduct` + `frmProductDetail`)
- CRUD sản phẩm + danh mục.
- **`frmProductDetail` có 2 tab:**
  - **Tab "Thông tin chung"**: ProductCode, Name, Brand, Category, Unit, CostPrice, SellPrice, MinStockQty, Description, ImagePath.
  - **Tab "Thông số kỹ thuật"**: Chọn `ProductType` → hiển thị nhóm thông số tương ứng.
- Cảnh báo tồn kho khi `StockQty ≤ MinStockQty`.

#### Tab Thông Số Kỹ Thuật — Nhóm Hiển Thị Theo ProductType

| ProductType | Thông số hiện ra |
|---|---|
| `Laptop` | CPU, RAM, Storage, GPU, Screen (size/res/panel/refresh), Battery, OS, Ports, Weight, Dimensions, Warranty |
| `Desktop` | CPU, RAM, Storage, GPU, Ports, OS, Socket, PowerWatt, Warranty |
| `Monitor` | ScreenSize, Resolution, PanelType, RefreshRate, Brightness, Ports, Warranty |
| `Component` | CPU, RAM, GPU, VRAM, Socket, PowerWatt, StorageType, Warranty |
| `Peripheral` | Wireless, HasEthernet, Ports, Color, WeightKg, Warranty |
| `Network` | NetworkSpeed, WifiStandard, HasEthernet, Ports, Warranty |
| *(mọi loại)* | `ExtraSpecs` — ghi chú thêm tự do |

#### 3. 📥 Quản Lý Nhập Kho (`frmImportOrder` + `frmImportOrderDetail`)
- Tạo phiếu nhập → chọn nhà cung cấp, thêm sản phẩm + số lượng + **giá nhập tự điền từ CostPrice (có thể sửa)**.
- Tổng tiền tự tính theo `SubTotal` của từng dòng.
- Bấm **"Xác nhận nhập kho"** → gọi SP → cập nhật tồn kho + CostPrice.
- Có thể **Huỷ** (Status = Cancelled) hoặc **Xóa vĩnh viễn** phiếu nếu còn Pending.

#### 4. 📤 Quản Lý Xuất Kho (`frmExportOrder` + `frmExportOrderDetail`)
- Tạo phiếu xuất → nhập thông tin khách hàng (tên, điện thoại), chọn sản phẩm.
- **Giá bán tự điền từ SellPrice, không cho chỉnh** (TextBox readonly).
- UI kiểm tra `AvailableQty real-time` — trừ cả SalesOrders Pending khỏi tồn khả dụng.
- Bấm **"Xác nhận xuất kho"** → gọi SP → giảm tồn kho.
- Có thể **Huỷ** hoặc **Xóa vĩnh viễn** phiếu nếu còn Pending.

#### 5. 🛒 Đơn Hàng (`frmOrder` + `frmOrderDetail`)
- Module riêng biệt với Phiếu xuất — hướng khách hàng hơn.
- Tạo đơn → nhập **Tên KH (bắt buộc)**, **SĐT (bắt buộc)**, địa chỉ giao hàng, phương thức TT (Tiền mặt/Chuyển khoản/COD).
- **Giá bán tự điền từ SellPrice, không cho chỉnh** (TextBox readonly).
- Tồn khả dụng = `StockQty − pending ExportOrders − pending SalesOrders`.
- Mã đơn tự sinh: `"DH" + yyyyMMddHHmmss`.
- Bấm **"Xác nhận đơn"** → gọi `sp_ConfirmOrder` → giảm tồn kho.
- Có thể **Huỷ** hoặc **Xóa vĩnh viễn** đơn nếu còn Pending.

#### 6. 📊 Tồn Kho (`frmInventory`)
- Hiển thị từ `vw_StockReport`.
- Highlight màu vàng các dòng `StockQty ≤ MinStockQty`.
- Lọc theo danh mục, thương hiệu, trạng thái tồn kho.

#### 7. 🏭 Nhà Cung Cấp (`frmSupplier`)
- CRUD nhà cung cấp.
- Xem lịch sử nhập kho theo từng nhà cung cấp.

#### 8. 📈 Báo Cáo & Thống Kê (`frmReport`) — Admin only
Gồm **4 tab**:

| Tab | Nội dung |
|---|---|
| **📊 Tổng quan** | 5 KPI card tháng hiện tại + biểu đồ doanh thu 12 tháng (lọc năm) |
| **📥 Nhập kho** | Thống kê theo ngày hoặc tháng, khoảng ngày tùy chọn, biểu đồ cột GDI+ |
| **📤 Xuất kho** | Tương tự Nhập kho — chỉ ExportOrders |
| **🏆 Top sản phẩm** | Top N sản phẩm bán chạy = **ExportOrders + SalesOrders** Confirmed, lọc theo danh mục |

**5 KPI card (Tổng quan):**
- 💰 Doanh thu bán tháng này (ExportOrders + SalesOrders Confirmed)
- 📦 Chi phí nhập tháng này (ImportOrders Confirmed)
- 📈 Lợi nhuận ước tính (Doanh thu − Chi phí nhập)
- ⏳ Đơn hàng chờ duyệt (ExportOrders + SalesOrders Pending)
- ⚠ Sản phẩm sắp hết hàng (StockQty ≤ MinStockQty)

#### 9. 👤 Quản Lý Người Dùng (`frmUserManagement`)
- CRUD tài khoản (Admin only).
- **Không cho phép đổi Role của tài khoản có Username = 'admin'** (cả UI lẫn BLL).
- Reset mật khẩu qua `frmResetPassword`.
- Không thể vô hiệu hóa tài khoản đang đăng nhập.

---

## 8. Luồng Xử Lý Nghiệp Vụ Quan Trọng

### Luồng Nhập Kho (Import Flow)

```
[Staff/Admin]
    │
    ▼
frmImportOrderDetail — Tạo phiếu nhập mới
    │ Chọn nhà cung cấp
    │ Thêm từng dòng sản phẩm (ProductID, Quantity, UnitPrice — tự điền CostPrice)
    │ ImportOrder.Status = 'Pending'
    │
    ▼
Bấm nút "Xác nhận nhập kho"
    │
    ▼
ImportOrderBLL.ConfirmImport(importID)
    │ Validate: phiếu tồn tại và Status = 'Pending'?
    │
    ▼
ImportOrderDAL → EXEC dbo.sp_ConfirmImport @ImportID, @UserID
    │
    ▼
SQL Server — sp_ConfirmImport (trong transaction)
    ├── UPDATE ImportOrders SET Status = 'Confirmed'
    ├── UPDATE Products SET StockQty += Quantity
    └── UPDATE Products SET CostPrice = UnitPrice (giá nhập mới nhất)
    │
    ▼
UI: Reload danh sách, hiện MessageBox "Nhập kho thành công!"
```

### Luồng Xuất Kho (Export Flow)

```
[Staff/Admin]
    │
    ▼
frmExportOrderDetail — Tạo phiếu xuất mới
    │ Nhập thông tin khách hàng
    │ Thêm sản phẩm → giá = SellPrice (readonly), kiểm tra AvailableQty real-time
    │ ExportOrder.Status = 'Pending'
    │
    ▼
ExportOrderBLL.ConfirmExport → EXEC dbo.sp_ConfirmExport
    ├── Tồn kho không đủ → RAISERROR + ROLLBACK
    ├── UPDATE ExportOrders SET Status = 'Confirmed'
    └── UPDATE Products SET StockQty -= Quantity
```

### Luồng Đơn Hàng (Sales Order Flow)

```
[Staff/Admin]
    │
    ▼
frmOrderDetail — Tạo đơn hàng mới
    │ Nhập Tên KH (bắt buộc), SĐT (bắt buộc), địa chỉ, phương thức TT
    │ Thêm sản phẩm → giá = SellPrice (readonly)
    │ AvailableQty = StockQty − pendingExport − pendingSales
    │ SalesOrder.Status = 'Pending'
    │
    ▼
SalesOrderBLL.ConfirmOrder → EXEC dbo.sp_ConfirmOrder
    ├── Tồn kho không đủ → RAISERROR + ROLLBACK
    ├── UPDATE SalesOrders SET Status = 'Confirmed'
    └── UPDATE Products SET StockQty -= Quantity
```
