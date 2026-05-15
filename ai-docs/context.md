# context.md — Tổng Quan & Cấu Trúc Dự Án

---

## 1. Tổng Quan Dự Án

| Thuộc tính | Giá trị |
|---|---|
| **Tên dự án** | QLCuaHangMayTinh |
| **Loại ứng dụng** | Desktop Application |
| **Ngôn ngữ** | C# (.NET 6 / .NET 8) |
| **UI Framework** | **Windows Forms (WinForms)** |
| **Database** | SQL Server 2016+ |
| **Đối tượng** | Sinh viên năm 2 — dự án môn Lập trình .NET |

**Mục tiêu**: Xây dựng phần mềm quản lý kho cho cửa hàng máy tính, bao gồm quản lý sản phẩm (có thông số kỹ thuật), nhập kho, xuất kho, tồn kho, nhà cung cấp, báo cáo thống kê và phân quyền người dùng.

---

## 2. Cấu Trúc Thư Mục Dự Án

```
QLCuaHangMayTinh/
│
├── ai-docs/                         ← Tài liệu dành cho AI assistant
│   ├── CLAUDE.md                    ← Quy tắc coding & ràng buộc AI
│   ├── project_index.md             ← Index tổng quan
│   ├── context.md                   ← File này
│   ├── architecture.md              ← Kiến trúc 3 lớp
│   ├── database.md                  ← Schema & kết nối database
│   ├── features.md                  ← Chức năng & luồng nghiệp vụ
│   ├── ui_ux.md                     ← Quy ước giao diện WinForms
│   └── progress.md                  ← Trạng thái tiến độ
│
├── database.sql                     ← Script tạo database SQL Server
│
└──project
    │
    QLCuaHangMayTinh.sln            ← Solution file (Visual Studio)
    │
    ├── QLCuaHangMayTinh.Models/    ← [Layer 0] Entity models
    │   ├── User.cs
    │   ├── Category.cs
    │   ├── Supplier.cs
    │   ├── Product.cs
    │   ├── ProductSpec.cs
    │   ├── ImportOrder.cs
    │   ├── ImportOrderDetail.cs
    │   ├── ExportOrder.cs
    │   ├── ExportOrderDetail.cs
    │   ├── SalesOrder.cs           ← Đơn hàng bán (có địa chỉ, phương thức TT)
    │   ├── SalesOrderDetail.cs
    │   ├── StockReportItem.cs      ← DTO báo cáo tồn kho
    │   ├── ReportRow.cs            ← ReportDayRow, ReportMonthRow, ReportTopProductRow
    │   └── KpiSummary.cs           ← DTO KPI tổng quan dashboard
    │
    ├── QLCuaHangMayTinh.DAL/       ← [Layer 1] Data Access Layer
    │   ├── DBConnection.cs
    │   ├── UserDAL.cs
    │   ├── CategoryDAL.cs
    │   ├── SupplierDAL.cs
    │   ├── ProductDAL.cs
    │   ├── ProductSpecDAL.cs
    │   ├── ImportOrderDAL.cs       ← gọi sp_ConfirmImport, có Delete()
    │   ├── ExportOrderDAL.cs       ← gọi sp_ConfirmExport, có Delete()
    │   ├── SalesOrderDAL.cs        ← gọi sp_ConfirmOrder, có Delete(), GetAvailableQty()
    │   └── ReportDAL.cs            ← GetImportByDay/Month, GetExportByDay/Month, GetTopExportProducts, GetKpiSummary, GetMonthlyRevenue
    │
    ├── QLCuaHangMayTinh.BLL/       ← [Layer 2] Business Logic Layer
    │   ├── UserBLL.cs              ← guard không đổi role 'admin'
    │   ├── CategoryBLL.cs
    │   ├── SupplierBLL.cs
    │   ├── ProductBLL.cs
    │   ├── ImportOrderBLL.cs       ← có Delete()
    │   ├── ExportOrderBLL.cs       ← có Delete()
    │   ├── SalesOrderBLL.cs        ← có Delete(), validate CustomerName/Phone bắt buộc
    │   └── ReportBLL.cs            ← GetImportByDay/Month, GetExportByDay/Month, GetTopExportProducts, GetKpiSummary, GetMonthlyRevenue
    │
    └── QLCuaHangMayTinh.UI/        ← [Layer 3] Presentation (WinForms)
        ├── Program.cs
        ├── SessionManager.cs
        ├── frmLogin.cs
        ├── frmMain.cs              ← Sidebar: Dashboard/SP/DM/NCC/Nhập/Xuất/🛒Đơn hàng/Tồn kho/Báo cáo/Người dùng
        ├── frmProduct.cs
        ├── frmProductDetail.cs     ← 2 tab: Thông tin chung + Thông số kỹ thuật
        ├── frmCategory.cs
        ├── frmSupplier.cs
        ├── frmImportOrder.cs       ← có nút 🗑 Xóa phiếu Pending
        ├── frmImportOrderDetail.cs ← giá nhập tự điền CostPrice (có thể sửa)
        ├── frmExportOrder.cs       ← có nút 🗑 Xóa phiếu Pending
        ├── frmExportOrderDetail.cs ← giá bán readonly (txtUnitPrice)
        ├── frmOrder.cs             ← Đơn hàng: danh sách, có nút 🗑 Xóa Pending
        ├── frmOrderDetail.cs       ← Tạo/xem đơn hàng; giá bán readonly; CustomerName+Phone bắt buộc
        ├── frmInventory.cs
        ├── frmReport.cs            ← 4 tab: 📊 Tổng quan KPI | 📥 Nhập | 📤 Xuất | 🏆 Top SP
        ├── frmUserManagement.cs    ← Admin only; không đổi role tài khoản 'admin'
        ├── frmUserDetail.cs
        └── frmResetPassword.cs
```
