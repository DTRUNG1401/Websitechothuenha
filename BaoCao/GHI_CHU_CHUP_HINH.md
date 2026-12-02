# Ghi chú chụp hình cho Chương 3 của báo cáo

Tài liệu này hướng dẫn chụp từng hình trong **Chương 3** theo mẫu báo cáo của thầy: mở file nào, chụp đoạn nào
(kèm số dòng), và mở trang web nào để chụp kết quả. Đề tài: **Website quản lý danh sách công việc cá nhân (TodoListMVC)**.

## Chuẩn bị chung

1. Làm xong các bước trong `README.md`: chạy `Database/TodoListDB.sql` trong SSMS, mở `TodoListMVC.sln`, Build, chạy được F5.
2. Trong Visual Studio nên:
   - Bật số dòng: **Tools → Options → Text Editor → All Languages → General → Line numbers**.
   - Phóng to hoặc thu nhỏ chữ bằng **Ctrl + lăn chuột** để đoạn code vừa một màn hình.
   - Bấm **Shift+Alt+Enter** để mở toàn màn hình, ảnh sẽ gọn hơn.
3. Công cụ chụp: **Windows + Shift + S** (Snipping Tool), chọn vùng chữ nhật.
4. Khi chụp trang web: dùng Chrome hoặc Edge, cửa sổ rộng khoảng 1366px, zoom 100%. Muốn chụp **cả trang dài** thì
   bấm **F12 → Ctrl+Shift+P → gõ "Capture full size screenshot"**.
5. Hầu hết hình kết quả chụp bằng tài khoản **demo / 123456** (Nguyễn Minh Anh, có 4 danh sách và 15 công việc mẫu).
   Hình phần quản trị chụp bằng **admin / 123456**.
6. Hạn của công việc mẫu được tính theo **ngày chạy script** (hôm nay, hôm qua, 3 ngày tới...). Vì vậy tab "Hôm nay",
   "Quá hạn" và trang Lịch luôn có dữ liệu. Nếu chạy script đã lâu, các hạn sẽ trôi về quá khứ: chạy lại
   `TodoListDB.sql` trước khi chụp để dữ liệu "tươi" lại.
7. Số dòng dưới đây tính theo file trong repo (có thể lệch 1–2 dòng nếu bạn đã sửa code).

---

## Hình 3.x – Layout page

| | |
|---|---|
| File | `TodoListMVC/Views/Shared/_Layout.cshtml` (layout của các trang sau khi đăng nhập) |
| Đoạn nên chụp | **Dòng 13 – 26**: phần `<head>` (link Bootstrap, Bootstrap Icons, theme.css, app.css) và **dòng 27 – 98**: thanh trên `<header class="app-header">` (ô tìm kiếm, nút thêm việc, menu tài khoản), menu bên trái lấy bằng child action `@Html.Action("Sidebar", "Category", ...)` (dòng 80 – 82), vùng `@RenderBody()` (dòng 88) và các thẻ `<script>` cùng `@RenderSection("scripts", required: false)` (dòng 93 – 96) |
| Chia 2 hình nếu dài | Dòng 1 – 76 (head + thanh trên) và dòng 76 – 98 (menu trái + `@RenderBody()` + script) |
| Hình phụ cho trang công khai | `TodoListMVC/Views/Shared/_PublicLayout.cshtml` (89 dòng): trang chủ, giới thiệu, liên hệ, đăng nhập, đăng ký |
| Hình phụ cho Admin | `TodoListMVC/Areas/Admin/Views/Shared/_AdminLayout.cshtml` (dòng 23 – 47: menu bên trái; dòng 49 – 73: thanh trên, `@RenderBody()` ở dòng 67, footer) |

Gợi ý chú thích: *"Layout page _Layout.cshtml dùng chung cho các trang của người dùng: khai báo Bootstrap, thanh trên,
menu bên trái (danh sách công việc lấy từ database bằng child action `Html.Action("Sidebar", "Category")`) và vị trí `@RenderBody()`."*

---

## Hình 3.x – Database Diagram

Vẽ bằng SQL Server Management Studio:

1. Mở SSMS, kết nối `.\SQLEXPRESS`.
2. Ở **Object Explorer** mở **Databases → TodoListDB**.
3. Chuột phải **Database Diagrams → New Database Diagram**.
   - Nếu SSMS hỏi *"...does not have one or more of the support objects required to use database diagramming. Do you wish to create them?"* → bấm **Yes**.
4. Trong hộp **Add Table** chọn cả 4 bảng `Account`, `Category`, `TodoItem`, `SubTask` → **Add** → **Close**.
5. Kéo sắp xếp thành một hàng từ trái sang phải: `Account` → `Category` → `TodoItem` → `SubTask`
   (đúng chiều quan hệ 1 – nhiều). Chuột phải từng bảng → **Table View → Standard** để hiện cả kiểu dữ liệu và *Allow Nulls*.
6. Có 3 đường nối, rê chuột lên sẽ thấy tên khóa ngoại: `FK_Category_Account`, `FK_TodoItem_Category`, `FK_SubTask_TodoItem`.
7. Bấm **Ctrl+S**, đặt tên `TodoListDiagram`, rồi chụp màn hình vùng sơ đồ.
   (Hoặc chuột phải vùng trống → **Copy Diagram to Clipboard** → dán vào Word.)

**Nếu gặp lỗi** *"Database diagram support objects cannot be installed because this database does not have a valid owner"*:
mở **New Query** và chạy lệnh sau. Thay `TEN-MAY\TenDangNhapWindows` bằng tài khoản Windows của bạn (xem ở dòng trên cùng của Object Explorer):

```sql
USE TodoListDB;
ALTER AUTHORIZATION ON DATABASE::TodoListDB TO [TEN-MAY\TenDangNhapWindows];
```

Sau đó chuột phải **Database Diagrams → Refresh** và làm lại bước 3.

---

## Hình 3.x – Class Diagram

| | |
|---|---|
| File | `TodoListMVC/Models/TodoListClassDiagram.cd` |
| Cách mở | Solution Explorer → `Models` → nhấp đúp `TodoListClassDiagram.cd` |
| Nội dung | 4 entity `Account`, `Category`, `TodoItem`, `SubTask` và lớp `TodoListDBContext`; mũi tên quan hệ `Account → Category` (thuộc tính `Categories`), `Category → TodoItem` (thuộc tính `TodoItems`) và `TodoItem → SubTask` (thuộc tính `SubTasks`) |

- Nếu file mở ra dạng XML hoặc báo không mở được: vào **Visual Studio Installer → Modify → Individual components** → tích **Class Designer** → Modify.
- Nhấp mũi tên nhỏ ở góc mỗi lớp để mở rộng danh sách thuộc tính. Có thể kéo lại vị trí các lớp rồi **Ctrl+S**.
- Xuất ảnh: chuột phải vùng trống của sơ đồ → **Export Diagram as Image...** → lưu PNG để chèn vào báo cáo.

---

## Hình 3.x – DbContext

| | |
|---|---|
| File | `TodoListMVC/Models/TodoListDBContext.cs` |
| Đoạn nên chụp | **Toàn bộ file (dòng 1 – 63)**. Nếu phải chia 2 hình: dòng 1 – 28 (static constructor gọi `Database.SetInitializer<TodoListDBContext>(null)`, constructor `base("name=TodoListDBContext")`, 4 `DbSet`) và dòng 30 – 61 (`OnModelCreating`: tắt `PluralizingTableNameConvention`, cấu hình 3 quan hệ có `WillCascadeOnDelete(true)`, `IsUnicode(false)` cho Password, Salt, Color) |
| Chụp kèm | Chuỗi kết nối trong `TodoListMVC/Web.config` (dòng 14, `name="TodoListDBContext"`) |

---

## Hình 3.x – Category class

| | |
|---|---|
| File | `TodoListMVC/Models/Category.cs` |
| Đoạn nên chụp | **Toàn bộ file (dòng 1 – 47)**: `[Table("Category")]`, khóa chính `CategoryId`, khóa ngoại `AccountId`, `CategoryName` với `[Required]`, `[StringLength(100)]`, `[Display]`, `Color`, `CreatedDate`, navigation `Account` có `[ForeignKey("AccountId")]` và `ICollection<TodoItem> TodoItems` |

---

## Hình 3.x – TodoItem class

| | |
|---|---|
| File | `TodoListMVC/Models/TodoItem.cs` |
| Đoạn nên chụp | **Dòng 1 – 75** (toàn bộ). Nếu dài quá một màn hình, chia 2 hình: dòng 1 – 46 (constructor khởi tạo `SubTasks`, `TodoId`, `CategoryId`, `Title` với `[Required]`/`[StringLength(200)]`, `Description`, `DueDate`, `Priority`, `Status`) và dòng 48 – 75 (`CreatedDate`, `CompletedDate`, navigation `Category` có `[ForeignKey("CategoryId")]`, `SubTasks`, hai thuộc tính `[NotMapped]` là `IsOverdue` và `IsDone`) |

---

## Hình 3.x – Index Action

| | |
|---|---|
| File | `TodoListMVC/Controllers/TodoController.cs` |
| Đoạn nên chụp | **Dòng 12 – 74**: lớp `TodoController : AppController`, hằng số `PageSize = 10` và action `Index(int? id, string view, string keyword, string priority, string sort, DateTime? date, int page = 1)`. Action này chỉ lấy công việc của người đang đăng nhập (`MyTodos`), lọc theo danh sách (`id` null thì lấy tất cả; trả `HttpNotFound()` nếu danh sách không phải của mình), lọc theo từ khóa / ưu tiên / ngày, đếm số việc từng tab, sắp xếp và phân trang bằng `PagedList<TodoItem>` |
| Chia 2 hình nếu dài | Dòng 12 – 48 (lọc dữ liệu) và dòng 50 – 74 (đếm tab, tạo `TodoListViewModel`, `return View(model)`) |
| Chụp kèm (tùy chọn) | `TodoListMVC/Helpers/PagedList.cs` (lớp phân trang tự viết; constructor ở khoảng dòng 37 – 71 dùng `Skip/Take`) và `TodoListMVC/Helpers/TodoQuery.cs` (các hàm `ApplyView`, `ApplyKeyword`, `ApplySort`) |

---

## Hình 3.x – Details Action

| | |
|---|---|
| File | `TodoListMVC/Controllers/TodoController.cs` |
| Đoạn nên chụp | **Dòng 76 – 85**: action `Details(int id)` (lấy công việc kèm danh sách bằng `Include`, chỉ trong `MyTodos`; `HttpNotFound()` nếu không có hoặc của người khác) và **dòng 429 – 440**: hàm `BuildDetails` lấy các việc con và đếm số việc con đã xong |
| Chụp thêm | **Dòng 277 – 304**: action POST `AddSubTask` (`[HttpPost]`, `[ValidateAntiForgeryToken]`, kiểm tra `ModelState`, lưu `SubTask`, Post/Redirect/Get) và **dòng 235 – 253**: action POST `ToggleComplete` (đánh dấu xong / chưa xong) |

---

## Hình 3.x – Index View

| | |
|---|---|
| File | `TodoListMVC/Views/Todo/Index.cshtml` |
| Đoạn nên chụp | Chia 2 hình: **dòng 1 – 90** (`@model TodoListViewModel`, tiêu đề trang, nút Xuất Excel / Thêm công việc, form **thêm nhanh** `Html.BeginForm("QuickAdd", ...)` ở dòng 49 – 75, các tab `@foreach (var tab in TodoViews.Tabs)` ở dòng 77 – 90) và **dòng 92 – 173** (form lọc `method="get"`: ô tìm kiếm, mức ưu tiên, sắp xếp; thông báo khi không có việc; danh sách `@foreach (var todo in Model.Todos)` + `@Html.Partial("_TodoRow", todo, viewData)`; thanh phân trang `_Pager`) |
| Chụp kèm | `TodoListMVC/Views/Shared/_TodoRow.cshtml` (dòng 1 – 51): một dòng công việc gồm ô tròn đánh dấu xong (form POST `ToggleComplete`), tên việc, chấm màu và tên danh sách, hạn `DisplayHelper.FormatDue`, số việc con đã xong, nhãn mức ưu tiên |

---

## Hình 3.x – Kết quả trang Index

1. Chạy project (**F5**), đăng nhập **demo / 123456**.
2. Cách 1 – tất cả công việc: menu trái bấm **Tất cả công việc** (URL `http://localhost:50790/Todo`).
   Tài khoản demo có 15 công việc nên trang 1 hiện 10 việc và có **thanh phân trang** sang trang 2. Nên chụp cả trang để thấy phân trang.
3. Cách 2 – theo danh sách: menu trái bấm **Học tập** (URL `http://localhost:50790/Todo/Index/1`). Mục "Học tập" ở menu trái được tô sáng.
4. Hình minh họa các tab: bấm tab **Quá hạn** (có *Học từ vựng tiếng Anh Unit 5* và *Đóng tiền điện tháng này*, hạn hiện chữ đỏ)
   và tab **Hôm nay**.
5. Hình minh họa tìm kiếm và lọc: gõ `báo cáo` vào ô tìm kiếm → **Lọc**; hoặc chọn **Ưu tiên cao** và sắp xếp **Theo mức ưu tiên**.
6. Hình thêm nhanh: gõ `Đọc sách 20 trang` vào ô **Thêm công việc** → Enter → chụp thông báo xanh và dòng việc mới.
7. Chụp cả trang (F12 → Ctrl+Shift+P → *Capture full size screenshot*) hoặc chụp phần tiêu đề + tab + 5 dòng việc đầu.

---

## Hình 3.x – Details View

| | |
|---|---|
| File | `TodoListMVC/Views/Todo/Details.cshtml` |
| Đoạn nên chụp | Chia 3 hình: **dòng 1 – 74** (`@model TodoDetailsViewModel`, breadcrumb, khung thông tin: ô đánh dấu xong, tên việc, danh sách, hạn, mức ưu tiên, trạng thái, ghi chú), **dòng 76 – 132** (phần **Việc con**: thanh tiến độ, `@foreach (var s in Model.SubTasks)` với form `ToggleSubTask` / `DeleteSubTask`, form thêm việc con `Html.BeginForm("AddSubTask", ...)` có `TextBoxFor` + `ValidationMessageFor`), **dòng 135 – 172** (cột phải: đổi trạng thái `@foreach (var st in TodoStatus.All)` + `@Html.AntiForgeryToken()`, nút Sửa / Xóa, `@section scripts` nạp jQuery Validation) |

---

## Hình 3.x – Kết quả trang Details

1. Ở trang danh sách bấm vào việc **Ôn tập chương 3 môn Lập trình web** (URL `http://localhost:50790/Todo/Details/1`).
   Trang có trạng thái *Đang làm*, ưu tiên *Cao*, hạn hôm nay 21:00 và 4 việc con (đã xong **2/4**, thanh tiến độ 50%).
2. Hình thao tác việc con: bấm ô vuông trước *Ôn Entity Framework* → tiến độ lên 3/4 (75%).
3. Hình kiểm tra dữ liệu: bấm **Thêm** khi ô việc con để trống → chụp dòng báo lỗi đỏ *"Vui lòng nhập tên việc con"*.
4. Hình đổi trạng thái: bấm **Hoàn thành** ở cột phải → tên việc bị gạch ngang, có dòng "Hoàn thành lúc ...".
5. Hình việc quá hạn: `http://localhost:50790/Todo/Details/10` (*Đóng tiền điện tháng này*, hạn hiện màu đỏ).

---

## Các hình gợi ý thêm cho phần người dùng

| Hình | Cách mở |
|---|---|
| Trang chủ (chưa đăng nhập) | Đăng xuất rồi mở `http://localhost:50790/` |
| Đăng ký – báo lỗi | `http://localhost:50790/Account/Register`, bấm **Đăng ký** khi để trống, hoặc nhập 2 mật khẩu khác nhau |
| Đăng nhập sai | `http://localhost:50790/Account/Login`, nhập `demo` / `111111` → thông báo sai; nhập sai 5 lần sẽ bị tạm khóa 5 phút |
| Tài khoản bị khóa | Đăng nhập `lan` / `123456` → thông báo *tài khoản đã bị khóa* |
| Tổng quan | Đăng nhập demo → trang **Tổng quan** (`/Dashboard`): số việc, việc hôm nay, quá hạn, tiến độ từng danh sách |
| Thêm / sửa công việc | **Thêm công việc** (`/Todo/Create`); bấm **Thêm công việc** khi để trống tên để chụp lỗi; chọn ngày hạn và giờ |
| Lịch | Menu trái **Lịch** (`/Todo/Calendar`): mỗi ô ngày hiện tên các việc có hạn ngày đó; bấm số ngày để xem danh sách việc của ngày |
| Quản lý danh sách | Menu trái **Quản lý danh sách** (`/Category`); **Tạo danh sách** mới, chọn màu |
| Xóa danh sách | Ở **Quản lý danh sách** bấm **Xóa** danh sách *Mua sắm* → chụp trang chọn *Chuyển sang danh sách khác* hoặc *Bị xóa luôn (cùng các việc con)* |
| Xuất Excel | Trang **Công việc** → **Xuất Excel**, mở file `.xlsx` vừa tải về |
| Hồ sơ, đổi mật khẩu | Menu tài khoản góc phải → **Hồ sơ** / **Đổi mật khẩu** |
| Trang lỗi 404 | `http://localhost:50790/Todo/Details/9999` hoặc `http://localhost:50790/abc`. Thử `http://localhost:50790/Todo/Details/16` (việc của admin) khi đang đăng nhập demo: cũng là 404, minh họa việc chặn xem dữ liệu người khác |
| Trang lỗi 500 | Tạm sửa `Data Source` trong Web.config thành tên sai rồi mở trang Tổng quan (nhớ sửa lại sau khi chụp) |

---

## Các hình gợi ý thêm cho phần quản trị

| Hình | Cách mở |
|---|---|
| Chặn người dùng thường | Đăng nhập demo rồi mở `http://localhost:50790/Admin` → bị chuyển về Tổng quan kèm thông báo không có quyền |
| Tổng quan quản trị | Đăng xuất, đăng nhập **admin / 123456**, menu tài khoản → **Trang quản trị** (`/Admin`): số tài khoản, công việc, biểu đồ cột việc tạo / hoàn thành 7 ngày |
| Danh sách tài khoản | Menu **Tài khoản** (`/Admin/Account`): tìm `lan`, lọc *Đang khóa* |
| Khóa / mở khóa | Bấm nút **Thao tác** ở dòng `demo` → **Khóa tài khoản**; thử đăng nhập demo ở trình duyệt ẩn danh để chụp thông báo bị khóa, rồi mở khóa lại |
| Đặt lại mật khẩu | Nút **Thao tác** → **Đặt lại mật khẩu** → chụp thông báo mật khẩu tạm |
| Xóa tài khoản | Nút **Thao tác** ở dòng `lan` → **Xóa tài khoản** → chụp trang xác nhận (có số danh sách, số công việc sẽ bị xóa theo) |
