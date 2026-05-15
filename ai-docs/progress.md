# progress.md — Trạng Thái Tiến Độ Dự Án

> Cập nhật file này sau mỗi phase hoàn thành.

---

## 11. Trạng Thái Dự Án

### Tài liệu & Thiết kế

| Hạng mục | Trạng thái | Ghi chú |
|---|---|---|
| `CLAUDE.md` + `ai-docs/` | ✅ Hoàn thành | Đầy đủ tài liệu AI |
| `database.sql` | ✅ Hoàn thành | 11 bảng + 3 SP + 1 View + Seed data |
| Yêu cầu & kế hoạch | ✅ Hoàn thành | `databaserequirement.md` + `implementation_plan.md` |

---

### Lộ Trình 10 Phase + Phase Bổ Sung

| Phase | Nội dung | Trạng thái |
|---|---|---|
| **Phase 1** | Chạy `database.sql` trên SQL Server, kiểm tra kết nối | ✅ Hoàn thành |
| **Phase 2** | Tạo Solution `.slnx`, 4 projects C#, cấu hình tham chiếu, NuGet | ✅ Hoàn thành |
| **Phase 3** | Viết Models (POCO classes) + `DBConnection.cs` | ✅ Hoàn thành |
| **Phase 4** | Viết DAL (DAL classes + gọi SP) | ✅ Hoàn thành |
| **Phase 5** | Viết BLL (validation, business logic) | ✅ Hoàn thành |
| **Phase 6** | UI: `frmLogin` + `frmMain` (sidebar, dashboard) | ✅ Hoàn thành |
| **Phase 7** | UI: `frmProduct` + `frmProductDetail` (2 tab thông số KT) | ✅ Hoàn thành |
| **Phase 8** | UI: `frmImportOrder/Detail` + `frmExportOrder/Detail` | ✅ Hoàn thành |
| **Phase 9** | UI: `frmInventory` + `frmSupplier` + `frmUserManagement` | ✅ Hoàn thành |
| **Phase 10** | UI: `frmReport` + Kiểm thử + Hoàn thiện UI | ✅ Hoàn thành |
| **Phase 11** | Module Đơn Hàng + Báo cáo KPI + Các cải tiến | ✅ Hoàn thành |

---

### Checklist Chi Tiết

#### Phase 2 — Khởi tạo Solution
- [x] Tạo Solution `QLCuaHangMayTinh.slnx`
- [x] Tạo project `QLCuaHangMayTinh.Models` (Class Library)
- [x] Tạo project `QLCuaHangMayTinh.DAL` (Class Library)
- [x] Tạo project `QLCuaHangMayTinh.BLL` (Class Library)
- [x] Tạo project `QLCuaHangMayTinh.UI` (Windows Forms App)
- [x] Cấu hình Project References (UI→BLL→DAL→Models)
- [x] Cài NuGet: `Microsoft.Data.SqlClient` (DAL)
- [x] Cài NuGet: `BCrypt.Net-Next` (BLL)

#### Phase 3 — Models
- [x] `User.cs`
- [x] `Category.cs`
- [x] `Supplier.cs`
- [x] `Product.cs`
- [x] `ProductSpec.cs`
- [x] `ImportOrder.cs` + `ImportOrderDetail.cs`
- [x] `ExportOrder.cs` + `ExportOrderDetail.cs`
- [x] `SalesOrder.cs` + `SalesOrderDetail.cs` *(Phase 11)*
- [x] `ReportRow.cs` (ReportDayRow, ReportMonthRow, ReportTopProductRow)
- [x] `StockReportItem.cs`
- [x] `KpiSummary.cs` *(Phase 11)*

#### Phase 4 — DAL
- [x] `DBConnection.cs`
- [x] `UserDAL.cs`
- [x] `CategoryDAL.cs`
- [x] `SupplierDAL.cs`
- [x] `ProductDAL.cs`
- [x] `ProductSpecDAL.cs`
- [x] `ImportOrderDAL.cs` (gọi `sp_ConfirmImport`, có `Delete()`)
- [x] `ExportOrderDAL.cs` (gọi `sp_ConfirmExport`, có `Delete()`)
- [x] `SalesOrderDAL.cs` (gọi `sp_ConfirmOrder`, có `Delete()`, `GetAvailableQty()`) *(Phase 11)*
- [x] `ReportDAL.cs` (GetImportByDay/Month, GetExportByDay/Month, GetTopExportProducts, GetKpiSummary, GetMonthlyRevenue)

#### Phase 5 — BLL
- [x] `UserBLL.cs` (đăng nhập, BCrypt verify; guard không đổi role admin)
- [x] `CategoryBLL.cs`
- [x] `SupplierBLL.cs`
- [x] `ProductBLL.cs`
- [x] `ImportOrderBLL.cs` (có `Delete()`)
- [x] `ExportOrderBLL.cs` (có `Delete()`)
- [x] `SalesOrderBLL.cs` *(Phase 11)*
- [x] `ReportBLL.cs` (GetImportByDay/Month, GetExportByDay/Month, GetTopExportProducts, GetKpiSummary, GetMonthlyRevenue)

#### Phase 6 — UI Cơ bản
- [x] `Program.cs`
- [x] `SessionManager.cs`
- [x] `frmLogin.cs`
- [x] `frmMain.cs` (sidebar + điều hướng, có nút 🛒 Đơn hàng)

#### Phase 7 — Quản lý sản phẩm
- [x] `frmCategory.cs`
- [x] `frmProduct.cs`
- [x] `frmProductDetail.cs` (tab Thông tin chung + tab Thông số kỹ thuật)

#### Phase 8 — Nhập / Xuất kho
- [x] `frmImportOrder.cs` (có nút 🗑 Xóa phiếu Pending)
- [x] `frmImportOrderDetail.cs` (giá nhập tự do, tự điền từ CostPrice)
- [x] `frmExportOrder.cs` (có nút 🗑 Xóa phiếu Pending)
- [x] `frmExportOrderDetail.cs` (giá bán khóa readonly, lấy từ SellPrice)

#### Phase 9 — Các form còn lại
- [x] `frmInventory.cs`
- [x] `frmSupplier.cs`
- [x] `frmUserManagement.cs` (không cho sửa role tài khoản 'admin')
- [x] `frmUserDetail.cs`
- [x] `frmResetPassword.cs`

#### Phase 10 — Báo cáo
- [x] `frmReport.cs` (3 tab: Nhập kho, Xuất kho, Top sản phẩm + tab KPI Tổng quan)
- [x] Kiểm thử toàn bộ luồng nhập/xuất kho
- [x] Kiểm thử phân quyền Admin/Staff

#### Phase 11 — Module Đơn Hàng & Cải Tiến *(Ngoài kế hoạch gốc)*
- [x] `frmOrder.cs` + `frmOrderDetail.cs` (đơn hàng bán, có xóa Pending, giá khóa)
- [x] Tab **📊 Tổng quan** KPI trong `frmReport` (5 card + biểu đồ doanh thu theo tháng)
- [x] Top sản phẩm gộp ExportOrders + SalesOrders
- [x] Fix bug chart labels "Tháng 0" trong báo cáo
- [x] Guard không cho đổi role tài khoản 'admin'

---

### Ghi Chú Phát Sinh

#### Quyết định thiết kế quan trọng
1. **Giá bán khóa**: `frmExportOrderDetail` và `frmOrderDetail` dùng `TextBox ReadOnly` thay `NumericUpDown` cho UnitPrice — giá lấy từ `SellPrice` sản phẩm, không cho chỉnh.
2. **Xóa Pending**: ImportOrders, ExportOrders, SalesOrders đều hỗ trợ `DELETE` khi còn `Pending`. SalesOrders/ImportOrders tự cascade xóa Details.
3. **AvailableQty cho SalesOrders**: Tính `StockQty − pendingExport − pendingSales` để tránh oversell giữa 2 module xuất.
4. **Solution extension**: Project dùng `.slnx` (mới), không phải `.sln`.
5. **WinForms Designer**: Không dùng local function hay `var`/`DateTime.Today` trong `InitializeComponent()` — Designer VS không parse được.
