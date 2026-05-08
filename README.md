# 📋 Module Support Ticket — Tài liệu Tổng hợp

> **Dự án:** STTech.HelpSeek (ASP.NET Boilerplate v10.2.0)
> **Ngày tạo:** 29/04/2026
> **Kiến trúc:** N-Tier MVC (Multi-Page Web Application)
> **Framework:** ABP v9.x, Entity Framework Core, jQuery, Bootstrap, DataTables

---

## 📌 1. Tổng quan Module

Module **Support Ticket** cho phép người dùng gửi yêu cầu hỗ trợ kỹ thuật đến quản trị viên thông qua giao diện web. Quản trị viên có thể xem, duyệt, phản hồi và quản lý toàn bộ ticket.

### Tính năng chính

| # | Tính năng | Mô tả |
|---|-----------|-------|
| 1 | **Gửi ticket** | User đã đăng nhập gửi yêu cầu qua nút nổi (floating button) + modal |
| 2 | **Nhập Email** | Ô nhập email liên hệ (Gmail/Email) khi tạo ticket |
| 3 | **Đính kèm ảnh** | Upload 1 file ảnh (JPG/PNG/GIF, max 5MB) khi tạo ticket |
| 4 | **Xem ticket đã gửi** | User xem danh sách ticket của mình tại trang "Yêu cầu của tôi" |
| 5 | **Trạng thái ticket** | Hiển thị: Chưa duyệt / Đang xử lý / Đã duyệt |
| 6 | **Admin duyệt ticket** | Admin chuyển trạng thái + nhập phản hồi cho user |
| 7 | **Admin xóa ticket** | Admin xóa ticket (Soft Delete) |
| 8 | **Tìm kiếm & lọc** | Bộ lọc theo từ khóa + trạng thái (cả trang User và Admin) |

### Phân quyền

| Tài khoản | Quyền hạn | Menu hiển thị |
|-----------|-----------|---------------|
| **Admin** (`admin/123qwe`) | Xem tất cả ticket, duyệt, phản hồi, xóa, gửi ticket | Support tickets, Yêu cầu của tôi, Users, Roles, Tenants... |
| **User** (`user/123qwe`) | Chỉ gửi ticket + xem ticket của mình | Yêu cầu của tôi |

---

## 📸 2. Giao diện (Screenshots)

### 2.1 Trang Admin — Quản lý Yêu cầu Hỗ trợ (`/SupportTickets`)

![Trang quản lý Admin với bảng danh sách ticket, cột Email, nút Duyệt/Xóa](src/screenshots/admin_ticket_list.png)

### 2.2 Admin — Modal Duyệt & Phản hồi Ticket

![Modal duyệt ticket với dropdown trạng thái và ô phản hồi](src/screenshots/admin_review_modal.png)

### 2.3 Trang User — Yêu cầu của tôi (`/SupportTickets/MyTickets`)

![Trang MyTickets của User hiển thị trạng thái và phản hồi từ Admin](src/screenshots/user_mytickets.png)

### 2.4 Modal Gửi Yêu cầu Hỗ trợ (Floating Button)

![Modal gửi ticket với ô Tiêu đề, Email, Mô tả và Ảnh đính kèm](src/screenshots/user_create_modal.png)

---

## 🏗️ 3. Kiến trúc & Cấu trúc file

### Sơ đồ tầng (N-Tier Architecture)
```mermaid
graph TB
    subgraph "Tầng Web.Mvc (Presentation)"
        A1["_Layout.cshtml<br/>Floating Button + Modal"]
        A2["SupportTicketsController.cs"]
        A3["Views/SupportTickets/Index.cshtml<br/>(Admin)"]
        A4["Views/SupportTickets/MyTickets.cshtml<br/>(User)"]
        A5["Index.js / MyTickets.js"]
    end

    subgraph "Tầng Application (Business Logic)"
        B1["ISupportTicketAppService"]
        B2["SupportTicketAppService"]
        B3["DTOs: Create / Output / Update / Paged"]
    end

    subgraph "Tầng Core (Domain)"
        C1["SupportTicket Entity"]
        C2["TicketStatus Enum"]
        C3["PermissionNames + AuthorizationProvider"]
    end

    subgraph "Tầng EntityFrameworkCore"
        D1["HelpSeekDbContext<br/>DbSet&lt;SupportTicket&gt;"]
    end

    A1 --> A2
    A2 --> B2
    A3 --> A5
    A4 --> A5
    A5 --> B1
    B2 --> D1
    B2 --> C1
    B2 --> C3
    D1 --> C1
```

### Danh sách file đầy đủ

#### 🟢 Files tạo mới (12 files)

| # | Tầng | File | Mô tả |
|---|------|------|-------|
| 1 | Core | `SupportTickets/TicketStatus.cs` | Enum: Open(1), Processing(2), Closed(3) |
| 2 | Core | `SupportTickets/SupportTicket.cs` | Entity: Title, Description, Email, ImagePath, Status, AdminResponse |
| 3 | App | `SupportTickets/ISupportTicketAppService.cs` | Interface: CRUD + GetMyTickets + UpdateStatus |
| 4 | App | `SupportTickets/SupportTicketAppService.cs` | Service: AsyncCrudAppService + custom methods |
| 5 | App | `SupportTickets/Dto/SupportTicketDto.cs` | Output DTO |
| 6 | App | `SupportTickets/Dto/CreateSupportTicketDto.cs` | Input DTO (Title, Description, Email, ImagePath) |
| 7 | App | `SupportTickets/Dto/UpdateTicketStatusDto.cs` | Admin update DTO (Id, Status, AdminResponse) |
| 8 | App | `SupportTickets/Dto/PagedSupportTicketResultRequestDto.cs` | Filter DTO (Keyword, Status?) |
| 9 | App | `SupportTickets/Dto/SupportTicketMapProfile.cs` | AutoMapper Profile |
| 10 | Web | `Controllers/SupportTicketsController.cs` | MVC Controller: Index (Admin), MyTickets (User), CreateTicketWithImage |
| 11 | Web | `Views/SupportTickets/Index.cshtml` | Admin view: DataTable + Review Modal |
| 12 | Web | `Views/SupportTickets/MyTickets.cshtml` | User view: DataTable hiển thị ticket cá nhân |
| 13 | Web | `wwwroot/view-resources/Views/SupportTickets/Index.js` | Admin JS: DataTable + Review + Delete |
| 14 | Web | `wwwroot/view-resources/Views/SupportTickets/MyTickets.js` | User JS: DataTable cho MyTickets |

#### 🟡 Files chỉnh sửa (5 files)

| # | File | Thay đổi |
|---|------|----------|
| 1 | `Core/Authorization/PermissionNames.cs` | Thêm 4 constants: `Pages_SupportTickets`, `_Create`, `_Edit`, `_Delete` |
| 2 | `Core/Authorization/HelpSeekAuthorizationProvider.cs` | Đăng ký permission cha-con cho SupportTickets |
| 3 | `EntityFrameworkCore/HelpSeekDbContext.cs` | Thêm `DbSet<SupportTicket>` |
| 4 | `Web/Startup/PageNames.cs` | Thêm `SupportTickets` + `MyTickets` |
| 5 | `Web/Startup/HelpSeekNavigationProvider.cs` | Thêm 2 menu items: "Yêu cầu của tôi" (all users) + "Support tickets" (admin) |
| 6 | `Web/Views/Shared/Layout/_Layout.cshtml` | Floating button + Modal (Title, Email, Description, Image) + AJAX submit |

---

## 🔄 4. Luồng hoạt động (Workflows)

### 4.1 User gửi ticket
```mermaid
sequenceDiagram
    actor U as User
    participant L as _Layout.cshtml<br/>(Floating Button)
    participant M as Modal Form
    participant C as SupportTicketsController
    participant S as SupportTicketAppService
    participant DB as Database

    U->>L: Click nút nổi (🎧)
    L->>M: Mở Bootstrap Modal
    U->>M: Nhập Title, Email, Description, chọn ảnh
    U->>M: Click "Gửi yêu cầu"
    M->>C: POST /SupportTickets/CreateTicketWithImage<br/>(FormData + Anti-Forgery Token)
    C->>C: Lưu ảnh vào wwwroot/uploads/tickets/
    C->>S: CreateAsync(CreateSupportTicketDto)
    S->>DB: INSERT INTO SupportTickets<br/>(Status = Open, CreatorUserId = currentUser)
    DB-->>S: Entity saved
    S-->>C: SupportTicketDto
    C-->>M: JSON { success: true }
    M->>U: abp.notify.success("Đã gửi thành công!")
    M->>M: Reset form + Close modal
```

### 4.2 User xem danh sách ticket
```mermaid
sequenceDiagram 
    actor U as User
    participant P as MyTickets.cshtml
    participant JS as MyTickets.js
    participant API as SupportTicketAppService

    U->>P: Vào menu "Yêu cầu của tôi"
    P->>JS: Khởi tạo DataTable
    JS->>API: GET /api/services/app/SupportTicket/GetMyTickets<br/>?skipCount=0&maxResultCount=10
    API->>API: Lọc WHERE CreatorUserId = currentUser
    API-->>JS: PagedResultDto (items + totalCount)
    JS->>P: Render bảng: ID, Title, Email, Status, AdminResponse, Date

    Note over U,P: Status hiển thị:<br/>🟡 Chưa duyệt | 🔵 Đang xử lý | 🟢 Đã duyệt
    Note over U,P: AdminResponse hiển thị:<br/>"⏳ Chờ phản hồi..." hoặc nội dung phản hồi
```

### 4.3 Admin duyệt & phản hồi ticket
```mermaid
sequenceDiagram
    actor A as Admin
    participant P as Index.cshtml
    participant JS as Index.js
    participant M as Review Modal
    participant API as SupportTicketAppService
    participant DB as Database

    A->>P: Vào menu "Support tickets"
    P->>JS: Khởi tạo DataTable (getAll)
    JS->>API: GET /api/services/app/SupportTicket/GetAll
    API-->>JS: Tất cả tickets (mọi user)

    A->>JS: Click nút "Duyệt" trên ticket
    JS->>M: Mở Review Modal<br/>(pre-fill: title, desc, status, response)
    A->>M: Chọn trạng thái mới + nhập phản hồi
    A->>M: Click "Xác nhận duyệt"
    M->>API: POST UpdateStatus<br/>{ id, status, adminResponse }
    API->>API: [AbpAuthorize(Pages_SupportTickets_Edit)]
    API->>DB: UPDATE SupportTickets<br/>SET Status = @status, AdminResponse = @response
    DB-->>API: Updated
    API-->>M: SupportTicketDto
    M->>A: abp.notify.success("Cập nhật thành công!")
    JS->>JS: Reload DataTable
```

---

## 📊 5. Mô hình dữ liệu

### Entity: SupportTicket

```csharp
public class SupportTicket : FullAuditedEntity<int>
{
    // FullAuditedEntity cung cấp sẵn:
    // - Id, CreationTime, CreatorUserId
    // - LastModificationTime, LastModifierUserId
    // - IsDeleted, DeletionTime, DeleterUserId

    [Required, StringLength(255)]
    public string Title { get; set; }        // Tiêu đề yêu cầu

    [Required]
    public string Description { get; set; }   // Mô tả chi tiết

    [StringLength(256)]
    public string Email { get; set; }         // Email liên hệ (Gmail)

    public string ImagePath { get; set; }     // Đường dẫn ảnh đính kèm

    public TicketStatus Status { get; set; }  // Trạng thái (default: Open)

    public string AdminResponse { get; set; } // Phản hồi từ Admin
}
```

### Enum: TicketStatus

| Giá trị | Tên | Ý nghĩa | Badge |
|---------|-----|---------|-------|
| 1 | `Open` | Chưa duyệt (mới gửi) | 🟡 Warning (vàng) |
| 2 | `Processing` | Đang xử lý | 🔵 Info (xanh dương) |
| 3 | `Closed` | Đã duyệt | 🟢 Success (xanh lá) |

### ERD
```mermaid
erDiagram
    SupportTickets {
        int Id PK
        string Title "NOT NULL, max 255"
        string Description "NOT NULL"
        string Email "max 256"
        string ImagePath "nullable"
        int Status "1=Open, 2=Processing, 3=Closed"
        string AdminResponse "nullable"
        datetime CreationTime
        bigint CreatorUserId FK
        datetime LastModificationTime
        bigint LastModifierUserId
        bool IsDeleted
        datetime DeletionTime
        bigint DeleterUserId
    }

    AbpUsers ||--o{ SupportTickets : "creates"
```

---

## 🔐 6. Hệ thống phân quyền

### Permission Tree

```
Pages.SupportTickets                 → Xem trang quản lý Admin
├── Pages.SupportTickets.Create      → Tạo ticket (dự phòng)
├── Pages.SupportTickets.Edit        → Duyệt/chỉnh sửa ticket
└── Pages.SupportTickets.Delete      → Xóa ticket
```

### Authorization Matrix

| Hành động | Permission yêu cầu | Admin | User thường |
|-----------|-------------------|-------|-------------|
| Gửi ticket (floating button) | `[AbpAuthorize]` (chỉ cần login) | ✅ | ✅ |
| Xem "Yêu cầu của tôi" | `[AbpAuthorize]` (chỉ cần login) | ✅ | ✅ |
| Xem trang quản lý `/SupportTickets` | `Pages.SupportTickets` | ✅ | ❌ (403) |
| Duyệt / phản hồi ticket | `Pages.SupportTickets.Edit` | ✅ | ❌ |
| Xóa ticket | `Pages.SupportTickets.Delete` | ✅ | ❌ |
| Menu "Support tickets" (sidebar) | `Pages.SupportTickets` | ✅ | ❌ (ẩn) |
| Menu "Yêu cầu của tôi" (sidebar) | `requiresAuthentication` | ✅ | ✅ |

---

## 🛠️ 7. API Endpoints

ABP tự động tạo REST API từ AppService:

| Method | Endpoint | Mô tả | Quyền |
|--------|----------|-------|-------|
| `GET` | `/api/services/app/SupportTicket/GetAll` | Lấy tất cả ticket (phân trang) | Login |
| `GET` | `/api/services/app/SupportTicket/Get?Id=1` | Lấy chi tiết 1 ticket | Login |
| `POST` | `/api/services/app/SupportTicket/Create` | Tạo ticket mới | Login |
| `PUT` | `/api/services/app/SupportTicket/Update` | Cập nhật ticket | Login |
| `DELETE` | `/api/services/app/SupportTicket/Delete?Id=1` | Xóa ticket (soft delete) | `Pages.SupportTickets.Delete` |
| `POST` | `/api/services/app/SupportTicket/GetMyTickets` | Lấy ticket của user hiện tại | Login |
| `POST` | `/api/services/app/SupportTicket/UpdateStatus` | Admin duyệt + phản hồi | `Pages.SupportTickets.Edit` |

### MVC Controller Actions

| Method | URL | Mô tả | Quyền |
|--------|-----|-------|-------|
| `GET` | `/SupportTickets` | Trang Admin quản lý | `Pages.SupportTickets` |
| `GET` | `/SupportTickets/MyTickets` | Trang User xem ticket | Login |
| `POST` | `/SupportTickets/CreateTicketWithImage` | Tạo ticket + upload ảnh | Login |

---

## 📁 8. Cấu trúc thư mục

```
aspnet-core/src/
├── STTech.HelpSeek.Core/
│   ├── Authorization/
│   │   ├── PermissionNames.cs              ← [MODIFIED] +4 constants
│   │   └── HelpSeekAuthorizationProvider.cs ← [MODIFIED] +permission tree
│   └── SupportTickets/
│       ├── SupportTicket.cs                 ← [NEW] Entity
│       └── TicketStatus.cs                  ← [NEW] Enum
│
├── STTech.HelpSeek.EntityFrameworkCore/
│   └── EntityFrameworkCore/
│       └── HelpSeekDbContext.cs              ← [MODIFIED] +DbSet
│
├── STTech.HelpSeek.Application/
│   └── SupportTickets/
│       ├── ISupportTicketAppService.cs       ← [NEW] Interface
│       ├── SupportTicketAppService.cs        ← [NEW] Service
│       └── Dto/
│           ├── SupportTicketDto.cs           ← [NEW] Output DTO
│           ├── CreateSupportTicketDto.cs     ← [NEW] Input DTO
│           ├── UpdateTicketStatusDto.cs      ← [NEW] Admin update DTO
│           ├── PagedSupportTicketResultRequestDto.cs ← [NEW] Filter DTO
│           └── SupportTicketMapProfile.cs    ← [NEW] AutoMapper
│
├── STTech.HelpSeek.Web.Mvc/
│   ├── Controllers/
│   │   └── SupportTicketsController.cs       ← [NEW] Controller
│   ├── Views/
│   │   ├── SupportTickets/
│   │   │   ├── Index.cshtml                  ← [NEW] Admin view
│   │   │   └── MyTickets.cshtml              ← [NEW] User view
│   │   └── Shared/Layout/
│   │       └── _Layout.cshtml                ← [MODIFIED] +floating btn +modal
│   ├── wwwroot/
│   │   ├── view-resources/Views/SupportTickets/
│   │   │   ├── Index.js                      ← [NEW] Admin JS
│   │   │   └── MyTickets.js                  ← [NEW] User JS
│   │   └── uploads/tickets/                  ← [AUTO-CREATED] Ảnh upload
│   └── Startup/
│       ├── PageNames.cs                      ← [MODIFIED] +2 constants
│       └── HelpSeekNavigationProvider.cs     ← [MODIFIED] +2 menu items
│
└── screenshots/                              ← Screenshots tài liệu
```

---

## 🚀 9. Hướng dẫn Cài đặt & Chạy

### Bước 1: EF Migration

```bash
# Tạo migration
dotnet ef migrations add "Added_SupportTickets" \
  --project src/STTech.HelpSeek.EntityFrameworkCore \
  --startup-project src/STTech.HelpSeek.Web.Mvc

# Cập nhật database
dotnet ef database update \
  --project src/STTech.HelpSeek.EntityFrameworkCore \
  --startup-project src/STTech.HelpSeek.Web.Mvc
```

### Bước 2: Chạy ứng dụng

```bash
cd src/STTech.HelpSeek.Web.Mvc
dotnet run
```

Truy cập: `https://localhost:44312`

### Bước 3: Cấp quyền cho Admin

ABP sẽ tự seed permissions mới. Nếu cần kiểm tra thủ công:

1. Đăng nhập bằng tài khoản `admin / 123qwe`
2. Vào **Roles** → Edit role **Admin**
3. Tick chọn tất cả quyền **SupportTickets** (View, Create, Edit, Delete)
4. Lưu

### Bước 4: Tạo tài khoản User (nếu chưa có)

1. Đăng nhập Admin → **Users** → **Create**
2. Điền thông tin (VD: username `user`, password `123qwe`)
3. Tab **User roles**: **KHÔNG** tick Admin
4. Save

---

## ⚙️ 10. Cấu hình & Lưu ý kỹ thuật

### Upload ảnh

- **Thư mục lưu trữ:** `wwwroot/uploads/tickets/`
- **Naming:** `{GUID}_{original-filename}` (tránh xung đột tên)
- **Định dạng:** JPG, PNG, GIF
- **Kích thước tối đa:** Khuyến nghị 5MB (kiểm tra ở client-side)
- **Production:** Cần đảm bảo quyền ghi (write permission) cho thư mục `uploads/`

### Soft Delete

Entity kế thừa `FullAuditedEntity` nên:
- Xóa ticket = `UPDATE SET IsDeleted = 1` (không xóa vĩnh viễn)
- ABP tự động filter `IsDeleted = false` khi query
- Dữ liệu luôn còn trong database

### Anti-Forgery Token

AJAX request gửi kèm header:
```javascript
headers: {
    "X-XSRF-TOKEN": abp.security.antiForgery.getToken()
}
```

### DataTable Server-Side

- Sử dụng ABP Dynamic API proxy: `abp.services.app.supportTicket`
- Phân trang server-side qua `skipCount` + `maxResultCount`
- Filter truyền qua `inputFilter` function

---

## 📝 11. Ghi chú phát triển thêm

### Có thể mở rộng

- [ ] Gửi email thông báo khi Admin duyệt ticket
- [ ] Cho phép User comment/reply trên ticket
- [ ] Dashboard thống kê (số ticket theo trạng thái)
- [ ] Export danh sách ticket ra Excel
- [ ] Localization đầy đủ (hiện dùng hardcoded tiếng Việt)
- [ ] Validation file size ở server-side
- [ ] Tích hợp cloud storage (Azure Blob / AWS S3) thay vì lưu local

### Localization

Các label hiện đang sử dụng `FixedLocalizableString` hoặc hardcoded. Để đa ngôn ngữ, cần:
1. Thêm key vào file XML localization: `Localization/Source/HelpSeek.xml`
2. Thay thế text bằng `L("KeyName")`

---

> **Tài liệu này được tạo tự động và đã được verify qua browser testing thực tế.**
