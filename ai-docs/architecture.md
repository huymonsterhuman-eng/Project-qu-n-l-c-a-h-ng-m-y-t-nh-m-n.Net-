# architecture.md — Kiến Trúc 3 Lớp

---

## 3. Kiến Trúc 3 Lớp (3-Layer Architecture)

```
┌──────────────────────────────────────────┐
│  UI — Windows Forms (WinForms)           │  ← Trình bày, sự kiện người dùng
│  Project: QLCuaHangMayTinh.UI            │
└─────────────────────┬────────────────────┘
                      │ gọi (chỉ BLL)
┌─────────────────────▼────────────────────┐
│  BLL — Business Logic Layer              │  ← Validation, business rules, tính toán
│  Project: QLCuaHangMayTinh.BLL          │
└─────────────────────┬────────────────────┘
                      │ gọi (chỉ DAL)
┌─────────────────────▼────────────────────┐
│  DAL — Data Access Layer                 │  ← CRUD, gọi Stored Procedure
│  Project: QLCuaHangMayTinh.DAL          │
└─────────────────────┬────────────────────┘
                      │ kết nối
┌─────────────────────▼────────────────────┐
│  SQL Server Database                     │
│  QLCuaHangMayTinh                        │
└──────────────────────────────────────────┘

  [Models] — Dùng chung bởi cả 3 lớp
  Project: QLCuaHangMayTinh.Models
```

---

### Quy Tắc Bắt Buộc Về Luồng Dữ Liệu

| Quy tắc | Mô tả |
|---|---|
| UI → BLL | **UI** KHÔNG được gọi trực tiếp `DAL`. Phải đi qua `BLL`. |
| BLL → DAL | **BLL** KHÔNG chứa SQL string. Gọi các method của `DAL`. |
| DAL thuần | **DAL** KHÔNG chứa business logic. Chỉ CRUD / gọi SP. |
| Models | **Models** là POCO — không có logic, chỉ chứa properties. |

---

### Trách Nhiệm Từng Lớp

#### Layer 0 — Models (`QLCuaHangMayTinh.Models`)
- POCO classes ánh xạ 1-1 với bảng database.
- Không chứa method nghiệp vụ.
- Dùng chung bởi UI, BLL, DAL.

```csharp
// Ví dụ Model
public class Product
{
    public int     ProductID    { get; set; }
    public int     CategoryID   { get; set; }
    public string  ProductCode  { get; set; } = "";
    public string  Name         { get; set; } = "";
    public string? Brand        { get; set; }
    public decimal CostPrice    { get; set; }
    public decimal SellPrice    { get; set; }
    public int     StockQty     { get; set; }
    public int     MinStockQty  { get; set; }
    public bool    IsActive     { get; set; } = true;
    // Navigation (không phải FK — chỉ để hiển thị)
    public string? CategoryName { get; set; }
}
```

#### Layer 1 — DAL (`QLCuaHangMayTinh.DAL`)
- Sử dụng **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`).
- Mỗi DAL class tương ứng với một bảng chính.
- Gọi Stored Procedure qua `CommandType.StoredProcedure`.
- Không có if/else nghiệp vụ, không validate.

#### Layer 2 — BLL (`QLCuaHangMayTinh.BLL`)
- Validate dữ liệu đầu vào (không null, đúng định dạng, đủ tồn kho...).
- Chứa logic tính toán (tổng tiền, mã phiếu tự động...).
- Bắt exception từ DAL và chuyển thành thông báo rõ ràng cho UI.
- Trả về `bool`, `List<T>`, hoặc Model object.

#### Layer 3 — UI (`QLCuaHangMayTinh.UI`)
- Chỉ xử lý sự kiện, binding dữ liệu lên controls.
- Gọi BLL và hiển thị kết quả.
- Kiểm tra phân quyền (Admin/Staff) để ẩn/hiện controls.

---

### Phụ thuộc giữa các Projects

```
QLCuaHangMayTinh.UI
    → tham chiếu: BLL, Models

QLCuaHangMayTinh.BLL
    → tham chiếu: DAL, Models

QLCuaHangMayTinh.DAL
    → tham chiếu: Models

QLCuaHangMayTinh.Models
    → không tham chiếu project nào
```
