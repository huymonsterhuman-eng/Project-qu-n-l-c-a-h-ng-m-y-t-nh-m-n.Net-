# project_index.md — Index Tài Liệu AI

> Đây là điểm vào duy nhất cho AI assistant.
> Đọc file này trước, sau đó đọc các file liên quan đến nhiệm vụ hiện tại.

---

## Dự Án

**QLCuaHangMayTinh** — Desktop App Quản Lý Kho Cửa Hàng Máy Tính
Ngôn ngữ: C# .NET | UI: WinForms | Database: SQL Server 2016+

---

## Bản Đồ Tài Liệu File | Nội dung | Đọc khi nào |
|---|---|---|
| [`CLAUDE.md`](./CLAUDE.md) | Quy tắc coding, NuGet packages, điều KHÔNG làm | **Luôn đọc đầu tiên** |
| [`context.md`](./context.md) | Tổng quan dự án, cấu trúc thư mục và solution | Khi cần hiểu project layout |
| [`architecture.md`](./architecture.md) | Kiến trúc 3 lớp, quy tắc luồng dữ liệu, mẫu code | Khi viết code bất kỳ layer nào |
| [`database.md`](./database.md) | Schema 9 bảng, chuỗi kết nối, SP, View, seed data | Khi làm việc với DB / DAL |
| [`features.md`](./features.md) | 13 forms, phân quyền, luồng nhập/xuất kho | Khi xây dựng UI hoặc BLL |
| [`ui_ux.md`](./ui_ux.md) | Màu sắc, font, DataGridView, format tiền, layout | Khi thiết kế / viết WinForms |
| [`progress.md`](./progress.md) | Trạng thái 10 phase, checklist chi tiết | Khi bắt đầu phase mới |
| [`workflow.md`](./workflow.md) | Cách đưa task cho AI: template, token budget, handoff | **Đọc trước khi bắt đầu bất kỳ chat mới** |

---

# Bản Đồ: Task → Files Cần Đưa Vào Context

| Loại Task | File BẮT BUỘC | File tùy chọn |
|---|---|---|
| Viết Model class | `CLAUDE.md`, `database.md` | `architecture.md` |
| Viết DAL class | `CLAUDE.md`, `architecture.md`, `database.md` | — |
| Viết BLL class | `CLAUDE.md`, `architecture.md`, `features.md` | `database.md` |
| Viết WinForms UI | `CLAUDE.md`, `features.md`, `ui_ux.md` | `architecture.md` |
| Fix bug DAL/DB | `database.md` + file code liên quan | `architecture.md` |
| Fix bug UI | `ui_ux.md`, `features.md` + file form liên quan | — |
| Thêm chức năng mới | `CLAUDE.md`, `features.md`, `architecture.md` | `database.md` |
| Cập nhật tiến độ | `progress.md` | — |

> **Quy tắc**: Không bao giờ đưa tất cả 7 file vào một lúc.
> Tối đa **3 file tài liệu** + **code file liên quan** mỗi chat.

---

## File Nguồn Quan Trọng (Ngoài ai-docs/)

| File | Mô tả |
|---|---|
| `../database.sql` | Script SQL Server hoàn chỉnh (chạy trong SSMS) |


---

## Trạng Thái Nhanh

| Hạng mục | Trạng thái |
|---|---|
| Tài liệu AI (`ai-docs/`) | ✅ Hoàn thành |
| `database.sql` | ✅ Hoàn thành — 11 bảng + 3 SP + 1 View |
| Solution & Projects | ✅ Hoàn thành — `.slnx` + 4 projects |
| Models | ✅ Hoàn thành — 14 classes |
| DAL | ✅ Hoàn thành — 10 DAL classes |
| BLL | ✅ Hoàn thành — 8 BLL classes |
| UI (WinForms) | ✅ Hoàn thành — 15 forms |
| Module Đơn Hàng | ✅ Hoàn thành — Phase 11 bổ sung |
| Báo cáo KPI Dashboard | ✅ Hoàn thành — Phase 11 bổ sung |

