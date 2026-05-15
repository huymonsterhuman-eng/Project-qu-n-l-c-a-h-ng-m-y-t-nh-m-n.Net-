# database.md — Thiết Kế Database (Dành Cho AI Agent & Nhóm Dev)
> **MỤC ĐÍCH**: Tài liệu này định nghĩa cấu trúc cơ sở dữ liệu (Schema), ràng buộc (Constraints), quy tắc nghiệp vụ (Business Rules) và quyết định thiết kế (Design Decisions) của hệ thống.
> **LƯU Ý CHO AI**: Sử dụng tài liệu này để tự động sinh Data Access Layer (DAL) hoặc Entity/Models. KHÔNG tự suy đoán schema, KHÔNG tự thêm/sửa logic tồn kho nếu không tuân thủ phần Business Rules bên dưới.
---
## 1. Thông Tin Kết Nối (Connection Info)
| Thuộc tính | Giá trị bắt buộc |
|---|---|
| **Database Name** | `QLCuaHangMayTinh` |
| **Collation** | `Vietnamese_CI_AS` |
| **Phiên bản tương thích** | SQL Server 2016+ |
| **Data Provider** | `Microsoft.Data.SqlClient` |
| **Server Name** | `YOSHUMEN\LUONGQUOCHUY` |
| **Authentication** | SQL Authentication |
| **Chuỗi kết nối mẫu** | `Server=YOSHUMEN\LUONGQUOCHUY;Database=QLCuaHangMayTinh;User Id=<username>;Password=<password>;TrustServerCertificate=True;` |
---
## 2. Các Mối Quan Hệ (Relationships)
Hệ thống có **11 bảng**. Dưới đây là các quan hệ Cardinality (1-1 / 1-N):
- `Categories` (1) — (N) `Products`
- `Products` (1) — (1) `ProductSpecs` (ON DELETE CASCADE)
- `Suppliers` (1) — (N) `ImportOrders`
- `Users` (1) — (N) `ImportOrders`
- `Users` (1) — (N) `ExportOrders`
- `Users` (1) — (N) `SalesOrders`
- `ImportOrders` (1) — (N) `ImportOrderDetails` (ON DELETE CASCADE)
- `Products` (1) — (N) `ImportOrderDetails`
- `ExportOrders` (1) — (N) `ExportOrderDetails` (ON DELETE CASCADE)
- `Products` (1) — (N) `ExportOrderDetails`
- `SalesOrders` (1) — (N) `SalesOrderDetails` (ON DELETE CASCADE)
- `Products` (1) — (N) `SalesOrderDetails`
---
## 3. Lược Đồ Đầy Đủ (Full Database Schema)
Dưới đây là định nghĩa table theo chuẩn Cấu Trúc Machine-Readable để dễ dạng map sang DTO.
```sql
Users(
    UserID          INT             PK IDENTITY(1,1),
    Username        NVARCHAR(50)    NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(255)   NOT NULL,
    FullName        NVARCHAR(100)   NOT NULL,
    Role            NVARCHAR(20)    NOT NULL DEFAULT 'Staff',
    IsActive        BIT             NOT NULL DEFAULT 1,
    CreatedAt       DATETIME        NOT NULL DEFAULT GETDATE()
)
Categories(
    CategoryID      INT             PK IDENTITY(1,1),
    Name            NVARCHAR(100)   NOT NULL UNIQUE,
    Description     NVARCHAR(255)   NULL
)
Suppliers(
    SupplierID      INT             PK IDENTITY(1,1),
    Name            NVARCHAR(150)   NOT NULL,
    Phone           NVARCHAR(20)    NULL,
    Email           NVARCHAR(100)   NULL,
    Address         NVARCHAR(255)   NULL,
    ContactPerson   NVARCHAR(100)   NULL,
    IsActive        BIT             NOT NULL DEFAULT 1
)
Products(
    ProductID       INT             PK IDENTITY(1,1),
    CategoryID      INT             NOT NULL FK → Categories(CategoryID),
    ProductCode     NVARCHAR(30)    NOT NULL UNIQUE,
    Name            NVARCHAR(200)   NOT NULL,
    Brand           NVARCHAR(100)   NULL,
    Description     NVARCHAR(1000)  NULL,
    Unit            NVARCHAR(30)    NOT NULL DEFAULT N'Cái',
    CostPrice       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    SellPrice       DECIMAL(18,2)   NOT NULL DEFAULT 0,
    StockQty        INT             NOT NULL DEFAULT 0,
    MinStockQty     INT             NOT NULL DEFAULT 5,
    ImagePath       NVARCHAR(500)   NULL,
    IsActive        BIT             NOT NULL DEFAULT 1,
    CreatedAt       DATETIME        NOT NULL DEFAULT GETDATE(),
    UpdatedAt       DATETIME        NOT NULL DEFAULT GETDATE()
)
ProductSpecs(
    SpecID          INT             PK IDENTITY(1,1),
    ProductID       INT             NOT NULL FK → Products(ProductID) ON DELETE CASCADE,
    ProductType     NVARCHAR(50)    NULL, -- 'Laptop','Desktop','Monitor','Component','Peripheral','Network'
    -- (Các cột tùy theo loại đồ điện tử, tất cả là NULLable. Ví dụ một vài field chính:)
    CPU             NVARCHAR(200)   NULL,
    RAM             NVARCHAR(100)   NULL,
    Storage         NVARCHAR(150)   NULL,
    GPU             NVARCHAR(200)   NULL,
    ScreenSize      DECIMAL(5,1)    NULL,
    BatteryWhr      INT             NULL,
    OperatingSystem NVARCHAR(100)   NULL,
    ExtraSpecs      NVARCHAR(1000)  NULL
)
ImportOrders(
    ImportID        INT             PK IDENTITY(1,1),
    ImportCode      NVARCHAR(30)    NOT NULL UNIQUE,
    SupplierID      INT             NOT NULL FK → Suppliers(SupplierID),
    UserID          INT             NOT NULL FK → Users(UserID),
    ImportDate      DATETIME        NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)    NOT NULL DEFAULT N'Pending',
    Note            NVARCHAR(500)   NULL
)
ImportOrderDetails(
    DetailID        INT             PK IDENTITY(1,1),
    ImportID        INT             NOT NULL FK → ImportOrders(ImportID) ON DELETE CASCADE,
    ProductID       INT             NOT NULL FK → Products(ProductID),
    Quantity        INT             NOT NULL,
    UnitPrice       DECIMAL(18,2)   NOT NULL,
    SubTotal        DECIMAL(18,2)   COMPUTED PERSISTED AS (Quantity * UnitPrice)
)
ExportOrders(
    ExportID        INT             PK IDENTITY(1,1),
    ExportCode      NVARCHAR(30)    NOT NULL UNIQUE,
    UserID          INT             NOT NULL FK → Users(UserID),
    CustomerName    NVARCHAR(150)   NULL,
    CustomerPhone   NVARCHAR(20)    NULL,
    ExportDate      DATETIME        NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)    NOT NULL DEFAULT N'Pending',
    Note            NVARCHAR(500)   NULL
)
ExportOrderDetails(
    DetailID        INT             PK IDENTITY(1,1),
    ExportID        INT             NOT NULL FK → ExportOrders(ExportID) ON DELETE CASCADE,
    ProductID       INT             NOT NULL FK → Products(ProductID),
    Quantity        INT             NOT NULL,
    UnitPrice       DECIMAL(18,2)   NOT NULL,
    SubTotal        DECIMAL(18,2)   COMPUTED PERSISTED AS (Quantity * UnitPrice)
)
SalesOrders(
    OrderID         INT             PK IDENTITY(1,1),
    OrderCode       NVARCHAR(30)    NOT NULL UNIQUE,
    UserID          INT             NOT NULL FK → Users(UserID),
    CustomerName    NVARCHAR(150)   NOT NULL,
    CustomerPhone   NVARCHAR(20)    NOT NULL,
    CustomerAddress NVARCHAR(255)   NULL,
    PaymentMethod   NVARCHAR(20)    NOT NULL DEFAULT N'Tiền mặt',
    OrderDate       DATETIME        NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)    NOT NULL DEFAULT N'Pending',
    Note            NVARCHAR(500)   NULL
)
SalesOrderDetails(
    DetailID        INT             PK IDENTITY(1,1),
    OrderID         INT             NOT NULL FK → SalesOrders(OrderID) ON DELETE CASCADE,
    ProductID       INT             NOT NULL FK → Products(ProductID),
    Quantity        INT             NOT NULL,
    UnitPrice       DECIMAL(18,2)   NOT NULL,
    SubTotal        DECIMAL(18,2)   COMPUTED PERSISTED AS (Quantity * UnitPrice)
)
```
---
## 4. Các Ràng Buộc Cơ Sở Dữ Liệu (Constraints & Rules)
### Bảng `Users`
- `UNIQUE (Username)`
- `CHECK (Role IN ('Admin', 'Staff'))`
### Bảng `Products`
- `UNIQUE (ProductCode)`
- `CHECK (CostPrice >= 0)`
- `CHECK (SellPrice >= 0)`
- `CHECK (StockQty >= 0)`
### Bậc Nhập Phụ (Order/Details)
- `ImportOrders`: `CHECK (Status IN (N'Pending', N'Confirmed', N'Cancelled'))`
- `ExportOrders`: `CHECK (Status IN (N'Pending', N'Confirmed', N'Cancelled'))`
- `ImportOrderDetails`: `CHECK (Quantity > 0)` và `CHECK (UnitPrice >= 0)`
- `ExportOrderDetails`: `CHECK (Quantity > 0)` và `CHECK (UnitPrice >= 0)`
- `SalesOrders`: `CHECK (Status IN ('Pending','Confirmed','Cancelled'))`, `CHECK (PaymentMethod IN ('Tiền mặt','Chuyển khoản','COD'))`
- `SalesOrderDetails`: `CHECK (Quantity > 0)` và `CHECK (UnitPrice >= 0)`
---
## 5. Quy Tắc Nghiệp Vụ Chạy Bằng SP (Business Rules)
> [!WARNING] (NHẮC NHỞ QUAN TRỌNG DÀNH CHO AI DEV)
> AI khi thiết kế Data Access Layer (DAL) phải đặc biệt tuân thủ phần này.
1. **KHÔNG UPDATE TRỰC TIẾP TỒN KHO**: 
   - Tuyệt đối cấm sử dụng các câu `UPDATE Products SET StockQty` trong C# code. 
   - Toàn bộ giao dịch liên quan tới Tồn Kho (+/-) đều phải gọi `Stored Procedures`.
2. **Khóa Đơn (Order Locking)**:
   - Chỉ được phép confirm / cancel những Order (Import, Export) đang ở trạng thái `Pending`.
3. **Trigger tăng hàng (`Confirm Import`)**:
   - Tự động cộng số lượng `Quantity` từ chi tiết nhập nhập vào `StockQty` của sản phẩm phụ.
   - Tự động update `CostPrice` của Product bằng `UnitPrice` (giá nhập) trong lô mới nhất.
4. **Trigger giảm hàng (`Confirm Export`)**:
   - KHÔNG KHỚP XUẤT NẾU VƯỢT TỒN. Trả về `RAISERROR` ở database.
   - Trừ số lượng `Quantity` xuống `StockQty`.
---
## 6. Lược Đồ Stored Procedures
Hệ thống có các Procedures sau đảm nhiệm Business Rules. AI sử dụng để map vào SqlCommand type `StoredProcedure`.
### 6.1 `dbo.sp_ConfirmImport(@ImportID INT, @UserID INT)`
**Mô tả:** Xác nhận hoàn tất nhập hàng, tăng số lượng trong kho và cập nhật giá vốn (nếu cần).
- **Điều kiện:** `Status = N'Pending'` cho `ImportID` được đưa vào. Bị lỗi raiserror nếu sai.
- **Hành động (Side-effects):**
  - Tăng `Products.StockQty` (+= `Quantity` của từng Product ID trong Detail).
  - Cập nhật `Products.CostPrice = d.UnitPrice`.
  - Update `Products.UpdatedAt = GETDATE()`.
  - Cập nhật `ImportOrders.Status = N'Confirmed'`.
### 6.3 `dbo.sp_ConfirmOrder(@OrderID INT, @UserID INT)`
**Mô tả:** Xác nhận đơn hàng bán, trừ tồn kho.
- **Điều kiện 1:** `Status = N'Pending'` cho `OrderID`.
- **Điều kiện 2:** Tồn kho đủ cho mọi sản phẩm trong đơn.
  - Nếu không đủ → `RAISERROR` + ROLLBACK.
- **Hành động:**
  - Giảm `Products.StockQty` (-= Quantity từng dòng).
  - Cập nhật `Products.UpdatedAt = GETDATE()`.
  - Cập nhật `SalesOrders.Status = N'Confirmed'`.

### 6.2 `dbo.sp_ConfirmExport(@ExportID INT, @UserID INT)`
**Mô tả:** Xác nhận cho phép hàng rời kho, trừ tồn kho.
- **Điều kiện 1:** `Status = N'Pending'` cho `ExportID` đang check.
- **Điều kiện 2:** Tổng `Quantity` của tất cả món hàng <= `Products.StockQty` hiện tại.
  - Nếu xuất quá tồn → `RAISERROR(N'Tồn kho không đủ', 16, 1)` + ROLLBACK transaction.
- **Hành động (Side-effects):**
  - Giảm `Products.StockQty` (-= `Quantity` cho từng món trong Detail).
  - Cập nhật `ExportOrders.Status = N'Confirmed'`.
---
## 7. Các Quyết Định Thiết Kế (Design Decisions)
1. **Tại sao lại có `ProductSpecs`?**
    Thay vì tạo ra hàng tá cột `Nullable` gây loãng schema chính (`Products`), `ProductSpecs` gom những cấu trúc linh kiện mở rộng. Đây là schema thiết kế theo **Entity-Attribute-Value linh hoạt kết hợp với Structured Columns**. Nó có Foreign Key trỏ vào Products dạng cấu trúc dòng (Row) 1-1 qua `ProductID`. Gồm nhiều cột là cho phép query index dễ hơn EAV thuần, đánh đổi là bảng hơi "thưa" nulls.
2. **Tại sao tính `SubTotal` bằng Persisted Computed Column?**
    Loại bỏ gánh nặng logic tính subtotal ở mọi file DAL/BLL, giảm bug. Lập trình viên AI khi insert chỉ cần đưa `Quantity` và `UnitPrice` mà không tính lại.
3. **Tại sao `sp_` lại nhận cả `@UserID`?**
    Dùng cho các logic auditing trong tương lai hoặc kiểm tra log người bấm xác nhận. Mặc dù ở script base có thể chưa dùng nhưng AI cần truyền param `@UserID` này từ C# BLL layer.
4. **Tại sao không thiết kế xóa Order?**
    Data liên quan tới kho, tài chính là dữ liệu Audited. Không nên support xóa hoàn toán. Dùng pattern `Status = 'Cancelled'` cho các Order, hoặc cho phép `DELETE` khi còn `Pending` (chưa ảnh hưởng tồn kho).
5. **Tại sao có `SalesOrders` riêng thay vì dùng `ExportOrders`?**
    `SalesOrders` hướng khách hàng (có địa chỉ giao, phương thức TT), trong khi `ExportOrders` là chứng từ nội bộ kho. Hai khái niệm khác nhau → hai bảng riêng.
6. **AvailableQty trong SalesOrderDAL**:
    `AvailableQty = StockQty − SUM(pendingExportOrderDetails) − SUM(pendingSalesOrderDetails)` — trừ cả hai loại Pending để tránh oversell giữa hai module.
---
## 8. View: vw_StockReport
View cung cấp dataset tiêu chuẩn trên giao diện xem tồn kho kho.
**Lược đồ xuất**
- `ProductID`, `ProductCode`, `ProductName`, `Brand` (từ Products)
- `Category` (Từ Categories)
- `StockQty`, `MinStockQty`, `CostPrice`, `SellPrice`
- `StockStatus`: Trường format sẵn `✓ Còn hàng` HOẶC `⚠ Sắp hết hàng` (dựa trên điều kiện `StockQty <= MinStockQty`). Dùng cho UI Binding.
