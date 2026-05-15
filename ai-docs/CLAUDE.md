# CLAUDE.md — Quy Tắc Dành Cho AI Assistant

> Xem `project_index.md` để biết mục đích của từng file.
## Quy Tắc Sử Dụng Context

- KHÔNG giả định rằng tất cả tài liệu đã được cung cấp
- CHỈ sử dụng các file đã được đưa vào context
- Nếu thiếu thông tin, PHẢI yêu cầu thêm file cần thiết
- KHÔNG tự suy đoán cấu trúc database hoặc nghiệp vụ

## Nguyên Tắc Đọc

- Luôn đọc `CLAUDE.md` trước mọi nhiệm vụ
- Chỉ đọc các file cần thiết theo từng task
- Không load toàn bộ tài liệu nếu không cần thiết   
---

## 5. Quy Tắc Coding C#

### Đặt tên
```csharp
// Class: PascalCase
public class ProductBLL { }

// Method: PascalCase
public List<Product> GetAllProducts() { }

// Property: PascalCase
public string ProductName { get; set; }

// Private field: camelCase có prefix _
private readonly ProductDAL _productDAL;

// Local variable: camelCase
var totalAmount = 0m;

// Form: prefix "frm"
public partial class frmProduct : Form { }

// WinForms controls: prefix theo loại
// btn = Button, txt = TextBox, lbl = Label, dgv = DataGridView
// cmb = ComboBox, dtpk = DateTimePicker, grp = GroupBox
```

### Cấu trúc DAL — dùng ADO.NET thuần
```csharp
// Example only — adjust query based on actual requirements
public List<Product> GetAll()
{
    var list = new List<Product>();
    using var conn = DBConnection.GetConnection();
    using var cmd = new SqlCommand("SELECT * FROM dbo.Products WHERE IsActive = 1", conn);
    conn.Open();
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new Product
        {
            ProductID = (int)reader["ProductID"],
            Name      = reader["Name"].ToString()!,
            // ...
        });
    }
    return list;
}
```

### Xử lý lỗi — bắt buộc
- DAL: ONLY throws exceptions, no handling
- BLL: catches exceptions and converts to business result
- UI: displays messages to users

Do NOT mix responsibilities between layers

// UI mẫu:
try
{
    bool result = _productBLL.AddProduct(product);
    if (result) MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo",
        MessageBoxButtons.OK, MessageBoxIcon.Information);
}
catch (Exception ex)
{
    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

### Bảo mật
- Mật khẩu PHẢI được hash bằng **BCrypt.Net** trước khi lưu vào DB.
- **KHÔNG** lưu plaintext password.
- **KHÔNG** dùng string concatenation cho SQL query → dùng **SqlParameter** để tránh SQL Injection.

```csharp
// SAI - SQL Injection vulnerability:
// cmd.CommandText = "SELECT * FROM Users WHERE Username = '" + username + "'";

// ĐÚNG - Parameterized query:
cmd.CommandText = "SELECT * FROM dbo.Users WHERE Username = @Username";
cmd.Parameters.AddWithValue("@Username", username);
```

---

## 9. Packages NuGet Cần Cài

```xml
<!-- Trong .csproj của project DAL -->
<PackageReference Include="Microsoft.Data.SqlClient" Version="5.x" />

<!-- Trong .csproj của project BLL (hash password) -->
<PackageReference Include="BCrypt.Net-Next" Version="4.x" />

<!-- KHÔNG dùng Entity Framework — dùng ADO.NET thuần để học tốt hơn -->
```

---

## 10. Điều AI Assistant KHÔNG Được Làm

- ❌ Không dùng `Entity Framework` (dự án dùng ADO.NET thuần).
- ❌ Không tạo SQL query bằng string concatenation (phải dùng `SqlParameter`).
- ❌ Không để `UI` gọi thẳng `DAL` — phải qua `BLL`.
- ❌ Không thay đổi schema database mà không cập nhật `database.sql`.
- ❌ Không thêm package NuGet nào ngoài danh sách trên khi chưa hỏi.
- ❌ Không tự ý chuyển sang WPF hay MAUI — dự án dùng **WinForms**.
- ❌ Không bỏ qua phân quyền Admin/Staff khi viết UI code.
