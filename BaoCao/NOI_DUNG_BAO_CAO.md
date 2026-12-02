# NỘI DUNG BÁO CÁO ĐỒ ÁN – XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ DANH SÁCH CÔNG VIỆC CÁ NHÂN

> Nội dung viết sẵn để chép vào file Word theo mẫu báo cáo. Các phần trong Chương 3 cần hình chụp (Layout, Database Diagram,
> Class Diagram, code...) xem hướng dẫn trong `GHI_CHU_CHUP_HINH.md`. Các sơ đồ trong Chương 2 viết bằng **Mermaid**:
> xem trực tiếp trên GitHub hoặc dán mã vào https://mermaid.live để xuất ảnh PNG chèn vào báo cáo.

---

# CHƯƠNG 1. TỔNG QUAN

## 1.1. Mô tả website

Mỗi người hằng ngày phải nhớ rất nhiều việc: bài tập, hạn nộp báo cáo, việc ở chỗ làm, hóa đơn cần thanh toán, đồ cần mua...
Ghi chép bằng giấy hoặc ứng dụng ghi chú thông thường khó sắp xếp theo mức độ quan trọng, dễ quên hạn và không cho biết việc nào đã trễ.

Đề tài xây dựng website **TodoList** – ứng dụng web quản lý danh sách công việc cá nhân, cho phép:

- **Người dùng** đăng ký tài khoản riêng, tạo các **danh sách** công việc theo chủ đề (Học tập, Công việc, Cá nhân, Mua sắm...) với màu
  nhận diện; thêm **công việc** kèm hạn hoàn thành, mức ưu tiên, trạng thái, ghi chú và các **việc con**; đánh dấu hoàn thành bằng một cú bấm;
  xem nhanh việc hôm nay, việc 7 ngày tới, việc quá hạn; tìm kiếm, lọc, sắp xếp; xem tổng quan tiến độ và lịch tháng; xuất danh sách ra Excel.
- **Quản trị viên** theo dõi số liệu toàn hệ thống và quản lý tài khoản người dùng (khóa / mở khóa, cấp quyền quản trị, đặt lại mật khẩu, xóa),
  nhưng **không xem được nội dung công việc** của người dùng.

Dữ liệu của mỗi tài khoản là riêng tư: mọi trang chỉ lấy dữ liệu của người đang đăng nhập.

Website được xây dựng bằng ASP.NET MVC 5 trên .NET Framework 4.8, sử dụng Entity Framework 6 để truy cập cơ sở dữ liệu SQL Server
và Bootstrap 5 để xây dựng giao diện gọn gàng, hiển thị tốt trên cả máy tính lẫn điện thoại.

## 1.2. Yêu cầu chức năng

### 1.2.1. Chức năng không cần đăng nhập

| STT | Chức năng | Mô tả |
|---|---|---|
| 1 | Trang giới thiệu | Giới thiệu website, các chức năng chính, nút Đăng ký / Đăng nhập. |
| 2 | Đăng ký tài khoản | Nhập họ tên, email, tên đăng nhập, mật khẩu, nhập lại mật khẩu; kiểm tra trùng tên đăng nhập và email. Tạo xong tự đăng nhập và có sẵn danh sách "Việc chung". |
| 3 | Đăng nhập | Bằng tên đăng nhập và mật khẩu; tài khoản bị khóa không đăng nhập được; nhập sai 5 lần bị khóa tạm 5 phút. |
| 4 | Giới thiệu, liên hệ | Trang giới thiệu website, công nghệ; trang liên hệ quản trị viên và câu hỏi thường gặp. |

### 1.2.2. Chức năng của người dùng (phải đăng nhập)

| STT | Chức năng | Mô tả |
|---|---|---|
| 1 | Tổng quan | Số việc cần làm hôm nay, số việc quá hạn, đang làm, xong trong tuần; danh sách việc hôm nay, quá hạn, 7 ngày tới; tiến độ chung và từng danh sách; việc vừa hoàn thành. |
| 2 | Xem công việc theo danh sách | Hiển thị công việc theo mã danh sách; nếu không chọn danh sách thì hiển thị tất cả. Phân trang 10 việc/trang. |
| 3 | Lọc, tìm kiếm, sắp xếp | Tab Tất cả / Chưa xong / Hôm nay / 7 ngày tới / Quá hạn / Đã xong kèm số lượng; tìm theo từ khóa trong tên và ghi chú; lọc mức ưu tiên; sắp xếp theo hạn, ưu tiên, ngày tạo, tên. |
| 4 | Thêm nhanh công việc | Ô nhập ở đầu trang danh sách: gõ tên, chọn danh sách và ngày hạn (không bắt buộc) rồi Enter. |
| 5 | Xem chi tiết công việc | Tên, trạng thái, mức ưu tiên, nhãn quá hạn, danh sách, hạn, ngày tạo, ngày hoàn thành, ghi chú, việc con. |
| 6 | Thêm, sửa, xóa công việc | Form đầy đủ: tên, danh sách, ghi chú, ngày hạn + giờ, mức ưu tiên (Cao / Trung bình / Thấp), trạng thái (Chưa làm / Đang làm / Hoàn thành). |
| 7 | Đánh dấu hoàn thành, đổi trạng thái | Bấm ô tròn để chuyển Hoàn thành ⇄ Chưa làm; ở trang chi tiết chọn 1 trong 3 trạng thái. Hệ thống tự ghi ngày hoàn thành. |
| 8 | Việc con | Thêm việc con ngay trong trang chi tiết công việc, đánh dấu xong, xóa; hiển thị tiến độ (2/4). |
| 9 | Quản lý danh sách | Thêm, sửa (tên, màu), xóa danh sách. Khi xóa chọn chuyển công việc sang danh sách khác hoặc xóa luôn; không cho xóa danh sách cuối cùng. |
| 10 | Lịch tháng | Lịch theo tháng hiển thị công việc theo ngày hạn; chuyển tháng trước / sau; bấm một ngày để xem các việc của ngày đó. |
| 11 | Xuất Excel | Xuất danh sách công việc đang lọc ra file `.xlsx`. |
| 12 | Thông tin cá nhân, đổi mật khẩu | Sửa họ tên, email; xem số liệu hoạt động; đổi mật khẩu (nhập mật khẩu hiện tại). |

### 1.2.3. Chức năng của quản trị viên (Area Admin)

| STT | Chức năng | Mô tả |
|---|---|---|
| 1 | Tổng quan hệ thống | Số tài khoản, số tài khoản mới trong 7 ngày, số tài khoản bị khóa, tổng số công việc, số việc quá hạn, tỉ lệ hoàn thành; số việc được tạo / hoàn thành mỗi ngày trong 7 ngày; tài khoản mới nhất. |
| 2 | Quản lý tài khoản | Tìm theo tên đăng nhập / họ tên / email, lọc tài khoản bị khóa / quản trị viên, phân trang; xem số danh sách, số công việc của từng tài khoản. |
| 3 | Khóa / mở khóa, cấp / bỏ quyền quản trị | Tài khoản bị khóa bị đăng xuất ngay ở lần thao tác tiếp theo. Không thao tác được trên chính mình. |
| 4 | Đặt lại mật khẩu | Tạo mật khẩu tạm 8 ký tự ngẫu nhiên, hiển thị cho quản trị viên báo lại người dùng. |
| 5 | Xóa tài khoản | Trang xác nhận cho biết số danh sách / công việc bị xóa theo; không xóa được tài khoản đang đăng nhập hoặc tài khoản quản trị. |

## 1.3. Yêu cầu phi chức năng

- **Giao diện**: tiếng Việt có dấu, gọn và nhất quán (màu chính navy, màu nhấn vàng cho nút quan trọng; đỏ / cam / xanh lá chỉ dùng cho
  quá hạn, mức ưu tiên, hoàn thành; font Be Vietnam Pro); tương phản chữ đạt chuẩn **WCAG AA**, dùng được bằng bàn phím;
  **responsive** – máy tính có menu trái cố định, điện thoại có menu trượt và lịch dạng danh sách.
- **Dễ sử dụng**: thêm một công việc chỉ cần gõ tên rồi Enter; đánh dấu hoàn thành bằng một cú bấm; các thông báo thành công / lỗi rõ ràng.
- **Riêng tư và bảo mật**: mỗi người chỉ xem và sửa được dữ liệu của mình; mật khẩu băm SHA256 có salt; khóa đăng nhập tạm khi nhập sai nhiều lần;
  chống giả mạo yêu cầu (CSRF), SQL Injection, XSS; trang quản trị chỉ dành cho quản trị viên.
- **Toàn vẹn dữ liệu**: dữ liệu được kiểm tra ở cả trình duyệt và máy chủ; ràng buộc khóa chính, khóa ngoại, CHECK, UNIQUE, DEFAULT ở mức cơ sở dữ liệu;
  ngày hoàn thành luôn khớp với trạng thái.
- **Hiệu năng**: chỉ truy vấn dữ liệu của trang hiện tại (phân trang bằng Skip/Take); nạp kèm dữ liệu liên quan bằng `Include`; đếm số liệu bằng một câu SQL.
- **Khả năng bảo trì**: tổ chức theo mô hình MVC, tách Area quản trị, dùng chung Layout, partial view, lớp cha `AppController` và các lớp tiện ích (Helpers).
- **Môi trường**: chạy trên Windows với IIS / IIS Express, .NET Framework 4.8, SQL Server 2016 trở lên (bản Express miễn phí).

## 1.4. Cơ sở lý thuyết

### 1.4.1. ASP.NET MVC

**ASP.NET MVC** là framework phát triển ứng dụng web của Microsoft, xây dựng trên nền ASP.NET (.NET Framework) và tổ chức ứng dụng theo
mẫu kiến trúc **MVC (Model – View – Controller)**:

- **Model**: các lớp biểu diễn dữ liệu và nghiệp vụ. Trong đồ án gồm các entity `Account`, `Category`, `TodoItem`, `SubTask`,
  lớp `TodoListDBContext` và các ViewModel phục vụ hiển thị / nhập liệu.
- **View**: giao diện hiển thị, viết bằng cú pháp **Razor** (`.cshtml`) – kết hợp HTML với mã C# thông qua ký tự `@`. View nhận dữ liệu
  từ Controller qua Model (strongly-typed view, khai báo bằng `@model`), `ViewBag` hoặc `TempData`.
- **Controller**: lớp kế thừa `Controller`, gồm các **Action** (phương thức public trả về `ActionResult`) nhận request, xử lý, gọi Model và
  trả về kết quả: `View()`, `PartialView()`, `RedirectToAction()`, `HttpNotFound()`, `Content()`...

Luồng xử lý một request: trình duyệt gửi URL → **Routing** phân tích URL theo mẫu `{controller}/{action}/{id}` (khai báo trong `RouteConfig`) →
tạo Controller tương ứng → **Model Binding** tự động gán dữ liệu từ query string / form / route vào tham số của Action →
**Validation** kiểm tra dữ liệu theo DataAnnotations (`[Required]`, `[StringLength]`, `[Range]`, `[RegularExpression]`, `[Compare]`) và lưu
kết quả vào `ModelState` → Action xử lý và trả về View → **View Engine Razor** sinh HTML gửi về trình duyệt.

Một số thành phần khác được sử dụng:

- **Layout page** (`_Layout.cshtml`): khung giao diện dùng chung (menu, footer); nội dung từng trang được chèn tại `@RenderBody()`; các phần
  tùy chọn khai báo bằng `@RenderSection()`. **Partial view** (`_TodoRow`, `_Sidebar`, `_Pager`, `_Alerts`) giúp tái sử dụng một phần giao diện.
- **HTML Helper** (`Html.TextBoxFor`, `Html.ValidationMessageFor`, `Html.BeginForm`, `Html.AntiForgeryToken`, `Url.Action`) sinh mã HTML
  gắn với Model, tự thêm các thuộc tính `data-val-*` để kiểm tra dữ liệu phía client (Unobtrusive Validation).
- **Filter**: đoạn xử lý chạy trước/sau Action như `[HttpPost]`, `[ValidateAntiForgeryToken]`, `[ChildActionOnly]` và hai filter tự viết
  `LoginRequiredAttribute` (bắt đăng nhập), `AdminOnlyAttribute` (phân quyền trang quản trị).
- **Area**: chia ứng dụng lớn thành các vùng độc lập, mỗi vùng có Controllers/Views riêng. Đồ án dùng Area **Admin** cho trang quản trị.
- **Session, TempData**: Session lưu thông tin người đang đăng nhập (mã tài khoản, họ tên, quyền quản trị); TempData lưu thông báo hiển thị một lần sau khi chuyển trang
  (mẫu Post/Redirect/Get).

Ưu điểm của ASP.NET MVC: tách biệt rõ giao diện và xử lý, dễ kiểm thử và bảo trì; kiểm soát hoàn toàn HTML sinh ra; URL thân thiện;
hỗ trợ sẵn nhiều cơ chế bảo mật (mã hóa HTML tự động trong Razor, AntiForgeryToken, Request Validation).

### 1.4.2. Entity Framework

**Entity Framework (EF)** là ORM (Object-Relational Mapping) của Microsoft, cho phép lập trình viên làm việc với cơ sở dữ liệu thông qua
các đối tượng C# thay vì viết câu lệnh SQL thủ công. EF tự sinh câu SQL có tham số từ truy vấn **LINQ to Entities**, giúp giảm mã nguồn và
tránh lỗi SQL Injection.

EF hỗ trợ 3 cách tiếp cận:

| Cách tiếp cận | Mô tả |
|---|---|
| Database First | Thiết kế database trước (bằng SQL Server), sau đó tạo các lớp entity ánh xạ tới bảng. |
| Model First | Vẽ mô hình trên designer, EF sinh database từ mô hình. |
| Code First | Viết lớp C# trước, EF (Migrations) sinh database từ code. |

Đồ án sử dụng **Database First**: database `TodoListDB` được tạo bằng script SQL; các lớp entity và lớp `TodoListDBContext` được viết tay
khớp đúng tên bảng, tên cột trong script; gọi `Database.SetInitializer<TodoListDBContext>(null)` để EF **không** tự tạo hay sửa database và
tắt quy ước `PluralizingTableNameConvention` để EF không tự đổi tên bảng sang số nhiều (`Category` → `Categories`).

Các thành phần chính:

- **DbContext**: đại diện cho một phiên làm việc với database, quản lý kết nối (qua chuỗi kết nối `TodoListDBContext` trong Web.config),
  theo dõi thay đổi của đối tượng và lưu xuống database bằng `SaveChanges()`.
- **DbSet&lt;T&gt;**: đại diện cho một bảng, hỗ trợ truy vấn LINQ (`Where`, `OrderBy`, `Skip`, `Take`, `Count`...) và thêm/xóa (`Add`, `Remove`, `Find`).
- **Navigation property**: thuộc tính liên kết giữa các entity (`TodoItem.Category`, `Category.TodoItems`) tương ứng với khóa ngoại; dữ liệu liên quan
  được nạp kèm bằng `Include()` (eager loading).
- **Fluent API / Data Annotations**: cấu hình ánh xạ (khóa, quan hệ, kiểu `varchar`, cascade delete) và ràng buộc dữ liệu.

### 1.4.3. SQL Server

**Microsoft SQL Server** là hệ quản trị cơ sở dữ liệu quan hệ (RDBMS) của Microsoft, sử dụng ngôn ngữ **T-SQL**. SQL Server hỗ trợ đầy đủ
các ràng buộc toàn vẹn (PRIMARY KEY, FOREIGN KEY, UNIQUE, CHECK, DEFAULT), chỉ mục, giao tác, phân quyền và tích hợp tốt với .NET.

Đồ án dùng **SQL Server Express** (phiên bản miễn phí) và công cụ **SQL Server Management Studio (SSMS)** để chạy script tạo database,
quản lý dữ liệu và vẽ Database Diagram. Database dùng collation `Vietnamese_CI_AI` để sắp xếp, so sánh tiếng Việt đúng chuẩn và tìm kiếm không
phân biệt hoa thường, không phân biệt dấu thanh (gõ "bao cao" vẫn khớp "Nộp báo cáo"). Các cột chứa tiếng Việt dùng kiểu `NVARCHAR` (Unicode).

### 1.4.4. Bootstrap

**Bootstrap** là framework CSS/JavaScript mã nguồn mở phổ biến nhất để xây dựng giao diện web **responsive**, ưu tiên thiết bị di động (mobile-first).
Bootstrap 5 không còn phụ thuộc jQuery, cung cấp:

- **Hệ thống lưới (Grid)** 12 cột với các breakpoint `sm`, `md`, `lg`, `xl`, `xxl` giúp bố cục tự co giãn theo kích thước màn hình.
- **Component** dựng sẵn: navbar, dropdown, table, form, button, alert, pagination, breadcrumb, accordion, offcanvas (menu trượt trên điện thoại)...
- **Utility class**: khoảng cách (`m-*`, `p-*`), flexbox (`d-flex`, `gap-*`), màu sắc, chữ, hiển thị theo màn hình (`d-none d-lg-block`).
- **CSS variables** cho phép tùy biến màu, bo góc, khoảng cách mà không phải biên dịch lại Bootstrap. Đồ án gom các biến vào file `Content/theme.css`: màu chính navy `#1F3B66`, màu nhấn vàng `#F2B544` (chỉ cho nút Thêm công việc, Đăng ký), bo góc 8px/6px, khoảng cách bội số 8px, font Be Vietnam Pro.

Kèm theo là bộ **Bootstrap Icons** (hơn 2.000 biểu tượng dạng font). Cả hai được copy trực tiếp vào thư mục `Content` và `Scripts`
của project (lấy từ npm), không phụ thuộc CDN nên website chạy được cả khi không có Internet.

---

# CHƯƠNG 2. PHÂN TÍCH VÀ THIẾT KẾ

## 2.1. Sơ đồ chức năng

```mermaid
flowchart LR
    ROOT["Website quản lý công việc cá nhân TodoList"]
    ROOT --> KH["Khách (chưa đăng nhập)"]
    ROOT --> ND["Người dùng"]
    ROOT --> QT["Quản trị viên"]

    KH --> KH1["Xem trang giới thiệu, liên hệ"]
    KH --> KH2["Đăng ký tài khoản"]
    KH --> KH3["Đăng nhập"]

    ND --> ND1["Xem tổng quan"]
    ND --> ND2["Quản lý công việc"]
    ND --> ND3["Quản lý danh sách"]
    ND --> ND4["Xem lịch tháng"]
    ND --> ND5["Thông tin cá nhân, đổi mật khẩu"]

    ND2 --> ND21["Xem theo danh sách, tab, tìm kiếm, sắp xếp"]
    ND2 --> ND22["Thêm nhanh / thêm, sửa, xóa công việc"]
    ND2 --> ND23["Đánh dấu hoàn thành, đổi trạng thái"]
    ND2 --> ND24["Quản lý việc con"]
    ND2 --> ND25["Xuất Excel"]

    ND3 --> ND31["Thêm, sửa danh sách"]
    ND3 --> ND32["Xóa danh sách (chuyển / xóa công việc)"]

    QT --> QT1["Xem tổng quan hệ thống"]
    QT --> QT2["Quản lý tài khoản"]
    QT2 --> QT21["Khóa / mở khóa"]
    QT2 --> QT22["Cấp / bỏ quyền quản trị"]
    QT2 --> QT23["Đặt lại mật khẩu"]
    QT2 --> QT24["Xóa tài khoản"]
```

**Sơ đồ ca sử dụng (Use case) rút gọn:**

```mermaid
flowchart LR
    K(["Khách"])
    N(["Người dùng"])
    A(["Quản trị viên"])
    K --- U1["Đăng ký"]
    K --- U2["Đăng nhập"]
    N --- U3["Quản lý công việc"]
    N --- U4["Quản lý danh sách"]
    N --- U5["Quản lý việc con"]
    N --- U6["Xem tổng quan, lịch"]
    N --- U7["Đổi thông tin, mật khẩu"]
    A --- U8["Quản lý tài khoản"]
    A --- U9["Xem thống kê hệ thống"]
    A -. "kế thừa" .-> N
    U3 -. "include" .-> U2
    U4 -. "include" .-> U2
    U5 -. "include" .-> U2
    U6 -. "include" .-> U2
    U7 -. "include" .-> U2
    U8 -. "include" .-> U2
    U9 -. "include" .-> U2
```

## 2.2. Sơ đồ trang web (Site map)

```mermaid
flowchart TD
    HOME["Trang giới thiệu<br/>/"]
    HOME --> ABOUT["Giới thiệu<br/>/Home/About"]
    HOME --> CONTACT["Liên hệ<br/>/Home/Contact"]
    HOME --> REG["Đăng ký<br/>/Account/Register"]
    HOME --> LOGIN["Đăng nhập<br/>/Account/Login"]
    REG --> DASH
    LOGIN --> DASH["Tổng quan<br/>/Dashboard"]
    DASH --> LIST["Danh sách công việc<br/>/Todo/Index/{id}?view=..."]
    DASH --> CAL["Lịch<br/>/Todo/Calendar"]
    DASH --> CATS["Danh sách của tôi<br/>/Category"]
    DASH --> PROFILE["Thông tin cá nhân<br/>/Account/Profile"]
    LIST --> DETAIL["Chi tiết công việc<br/>/Todo/Details/{id}"]
    LIST --> CREATE["Thêm công việc<br/>/Todo/Create"]
    LIST --> EXPORT["Xuất Excel<br/>/Todo/Export"]
    CAL --> DETAIL
    DETAIL --> EDIT["Sửa / xóa công việc<br/>/Todo/Edit/{id}, /Todo/Delete/{id}"]
    DETAIL --> SUB["Việc con<br/>POST /Todo/AddSubTask"]
    CATS --> CATFORM["Thêm / sửa / xóa danh sách<br/>/Category/Create, Edit, Delete"]
    PROFILE --> PWD["Đổi mật khẩu<br/>/Account/ChangePassword"]
    DASH -->|"Quản trị viên"| ADASH["Tổng quan hệ thống<br/>/Admin"]
    ADASH --> AACC["Tài khoản người dùng<br/>/Admin/Account"]
    AACC --> ADEL["Xóa tài khoản<br/>/Admin/Account/Delete/{id}"]
```

## 2.3. Mô tả các nhóm trang

### 2.3.1. Nhóm trang công khai (dùng `_PublicLayout.cshtml`)

| Trang | URL | Mô tả |
|---|---|---|
| Trang giới thiệu | `/` | Tiêu đề, lời giới thiệu, nút Đăng ký / Đăng nhập, khung minh họa danh sách công việc, 4 chức năng nổi bật, 3 bước bắt đầu. Đã đăng nhập thì chuyển vào Tổng quan. |
| Đăng nhập | `/Account/Login` | Khung đăng nhập giữa trang, thông báo lỗi, gợi ý tài khoản dùng thử. |
| Đăng ký | `/Account/Register` | Form 5 ô có kiểm tra dữ liệu ngay khi nhập. |
| Giới thiệu, Liên hệ | `/Home/About`, `/Home/Contact` | Mô tả website, công nghệ; thông tin liên hệ, câu hỏi thường gặp. |
| Trang lỗi | `/Error/NotFound`, `/Error/ServerError` | Thông báo thân thiện khi không tìm thấy trang (404) hoặc hệ thống gặp lỗi (500). |

### 2.3.2. Nhóm trang người dùng (dùng `_Layout.cshtml`)

Bố cục chung: thanh trên (logo, ô tìm kiếm, nút **Thêm công việc**, menu tài khoản) và menu trái (Tổng quan, Hôm nay, 7 ngày tới, Quá hạn,
Tất cả công việc, Lịch, Đã hoàn thành, các danh sách kèm số việc chưa xong, Quản lý danh sách). Trên điện thoại menu trái thành khung trượt.

| Trang | URL | Mô tả |
|---|---|---|
| Tổng quan | `/Dashboard` | Lời chào theo giờ, 4 ô số liệu bấm được, 3 khối việc Hôm nay / Quá hạn / 7 ngày tới, tiến độ chung, tiến độ từng danh sách, việc vừa hoàn thành. |
| Danh sách công việc | `/Todo/Index/{id}` | Tiêu đề (tên danh sách kèm chấm màu), ô thêm nhanh, các tab có số lượng, thanh tìm kiếm – lọc – sắp xếp, các dòng công việc, phân trang, nút Xuất Excel. |
| Chi tiết công việc | `/Todo/Details/{id}` | Cột trái: thông tin công việc, ghi chú, khối việc con (thanh tiến độ, danh sách, ô thêm). Cột phải: nút đổi trạng thái, nút Sửa / Xóa. |
| Thêm, sửa công việc | `/Todo/Create`, `/Todo/Edit/{id}` | Form 2 cột: tên, danh sách, ghi chú bên trái; ngày + giờ hạn, mức ưu tiên (3 nút chọn), trạng thái bên phải. |
| Lịch | `/Todo/Calendar` | Lưới 7 cột (Thứ 2 → CN), ngày hôm nay tô navy, mỗi ô tối đa 3 công việc có viền màu theo danh sách; điện thoại hiện danh sách theo ngày. |
| Danh sách của tôi | `/Category` | Các thẻ danh sách (viền trên theo màu, số việc, quá hạn, % hoàn thành, nút Mở / Sửa / Xóa) và thẻ "Tạo danh sách mới". |
| Thông tin cá nhân, Đổi mật khẩu | `/Account/Profile`, `/Account/ChangePassword` | Form sửa họ tên, email kèm số liệu hoạt động; form đổi mật khẩu. |

### 2.3.3. Nhóm trang quản trị (Area Admin, dùng `_AdminLayout.cshtml`)

| Trang | URL | Mô tả |
|---|---|---|
| Tổng quan hệ thống | `/Admin` | 4 ô số liệu, bảng hoạt động 7 ngày có thanh ngang, bảng tài khoản mới nhất. |
| Tài khoản người dùng | `/Admin/Account` | Tab Tất cả / Bị khóa / Quản trị viên, ô tìm kiếm, bảng tài khoản với nhãn trạng thái và menu Thao tác (khóa, cấp quyền, đặt lại mật khẩu, xóa). |
| Xóa tài khoản | `/Admin/Account/Delete/{id}` | Trang xác nhận, cho biết dữ liệu sẽ bị xóa theo. |

---

# CHƯƠNG 3. XÂY DỰNG WEBSITE (các mục viết sẵn)

## 3.2.2. Mô tả các bảng dữ liệu

Cơ sở dữ liệu **TodoListDB** gồm 4 bảng, quan hệ theo một chuỗi: **Account (1) – (n) Category (1) – (n) TodoItem (1) – (n) SubTask**.
Cả 3 khóa ngoại đều `ON DELETE CASCADE`: xóa tài khoản thì xóa luôn danh sách, công việc, việc con của tài khoản đó.

### Bảng Account – Tài khoản

| Tên cột | Kiểu dữ liệu | Mô tả | Ghi chú |
|---|---|---|---|
| AccountId | int | Mã tài khoản | Khóa chính (`PK_Account`), tự tăng IDENTITY(1,1) |
| Username | nvarchar(50) | Tên đăng nhập | NOT NULL, duy nhất (`UQ_Account_Username`) |
| Password | varchar(64) | Chuỗi băm SHA256(Salt + mật khẩu), 64 ký tự hex | NOT NULL, không lưu mật khẩu gốc |
| Salt | varchar(32) | Chuỗi ngẫu nhiên riêng của tài khoản | NOT NULL |
| FullName | nvarchar(100) | Họ tên | NOT NULL |
| Email | nvarchar(100) | Email | NOT NULL, duy nhất (`UQ_Account_Email`) |
| IsAdmin | bit | Có quyền quản trị | NOT NULL, mặc định 0 (`DF_Account_IsAdmin`) |
| IsLocked | bit | Đang bị khóa | NOT NULL, mặc định 0 (`DF_Account_IsLocked`) |
| CreatedDate | datetime | Ngày tạo tài khoản | NOT NULL, mặc định GETDATE() |

### Bảng Category – Danh sách công việc

| Tên cột | Kiểu dữ liệu | Mô tả | Ghi chú |
|---|---|---|---|
| CategoryId | int | Mã danh sách | Khóa chính (`PK_Category`), tự tăng |
| AccountId | int | Tài khoản sở hữu | NOT NULL, khóa ngoại `FK_Category_Account` → Account(AccountId), **ON DELETE CASCADE** |
| CategoryName | nvarchar(100) | Tên danh sách | NOT NULL, không trùng trong cùng tài khoản (`UQ_Category_Account_Name` trên AccountId + CategoryName) |
| Color | varchar(7) | Màu nhận diện dạng `#RRGGBB` | NOT NULL, mặc định `#2563EB`, `CK_Category_Color` kiểm tra đúng dạng mã màu |
| CreatedDate | datetime | Ngày tạo | NOT NULL, mặc định GETDATE() |

### Bảng TodoItem – Công việc

| Tên cột | Kiểu dữ liệu | Mô tả | Ghi chú |
|---|---|---|---|
| TodoId | int | Mã công việc | Khóa chính (`PK_TodoItem`), tự tăng |
| CategoryId | int | Danh sách chứa công việc | NOT NULL, khóa ngoại `FK_TodoItem_Category` → Category(CategoryId), **ON DELETE CASCADE**; chỉ mục `IX_TodoItem_CategoryId` |
| Title | nvarchar(200) | Tên công việc | NOT NULL |
| Description | nvarchar(max) | Ghi chú | Cho phép NULL |
| DueDate | datetime | Hạn hoàn thành (23:59 = cả ngày) | Cho phép NULL (việc không có hạn); chỉ mục `IX_TodoItem_DueDate` |
| Priority | nvarchar(20) | Mức ưu tiên | NOT NULL, mặc định N'Trung bình', chỉ nhận 'Thấp' / 'Trung bình' / 'Cao' (`CK_TodoItem_Priority`) |
| Status | nvarchar(20) | Trạng thái | NOT NULL, mặc định N'Chưa làm', chỉ nhận 'Chưa làm' / 'Đang làm' / 'Hoàn thành' (`CK_TodoItem_Status`) |
| CreatedDate | datetime | Ngày tạo | NOT NULL, mặc định GETDATE() |
| CompletedDate | datetime | Thời điểm hoàn thành | Cho phép NULL; `CK_TodoItem_CompletedDate`: có giá trị khi và chỉ khi Status = 'Hoàn thành' |

### Bảng SubTask – Việc con

| Tên cột | Kiểu dữ liệu | Mô tả | Ghi chú |
|---|---|---|---|
| SubTaskId | int | Mã việc con | Khóa chính (`PK_SubTask`), tự tăng |
| TodoId | int | Công việc cha | NOT NULL, khóa ngoại `FK_SubTask_TodoItem` → TodoItem(TodoId), **ON DELETE CASCADE**; chỉ mục `IX_SubTask_TodoId` |
| Title | nvarchar(200) | Tên việc con | NOT NULL |
| IsDone | bit | Đã xong | NOT NULL, mặc định 0 (`DF_SubTask_IsDone`) |

**Dữ liệu mẫu**: 3 tài khoản (`admin` – quản trị viên, `demo` – người dùng có nhiều dữ liệu, `lan` – người dùng đang bị khóa; mật khẩu đều là `123456`),
7 danh sách, 19 công việc (tài khoản demo có 15 việc ở 4 danh sách Học tập, Công việc, Cá nhân, Mua sắm, đủ các trạng thái, mức ưu tiên,
có việc quá hạn, việc hôm nay, việc sắp tới, việc không có hạn) và 17 việc con. Ngày hạn tính lùi / tới từ ngày chạy script.

## 3.3. Mô tả các Action

### 3.3.1. Trang công khai và tài khoản

| Controller | Action | Phương thức | URL | Mô tả |
|---|---|---|---|---|
| HomeController | Index() | GET | `/` | `[AllowAnonymous]`. Trang giới thiệu; đã đăng nhập thì chuyển tới `/Dashboard`. |
| HomeController | About(), Contact() | GET | `/Home/About`, `/Home/Contact` | Trang giới thiệu, liên hệ. |
| AccountController | Login(string returnUrl) | GET | `/Account/Login` | `[AllowAnonymous]`. Form đăng nhập (đã đăng nhập thì vào Tổng quan). |
| AccountController | Login(LoginViewModel model) | POST | `/Account/Login` | `[AllowAnonymous]`, `[ValidateAntiForgeryToken]`. Đang bị khóa tạm thì báo thời gian chờ; tìm tài khoản theo Username, so sánh SHA256(Salt + mật khẩu); sai 5 lần / 15 phút thì khóa 5 phút; tài khoản `IsLocked` bị từ chối; đúng thì lưu AccountId, Username, FullName, IsAdmin vào Session và chuyển tới `returnUrl` (chỉ URL nội bộ) hoặc Tổng quan. |
| AccountController | Register() | GET / POST | `/Account/Register` | `[AllowAnonymous]`. Kiểm tra trùng Username, Email; tạo salt ngẫu nhiên, băm mật khẩu; tạo tài khoản kèm danh sách "Việc chung"; tự đăng nhập. |
| AccountController | Logout() | POST | `/Account/Logout` | Xóa Session, về trang đăng nhập. |
| AccountController | ShowProfile() / UpdateProfile(ProfileViewModel) | GET / POST | `/Account/Profile` | `[ActionName("Profile")]`. Sửa họ tên, email (không trùng tài khoản khác); hiện số liệu hoạt động. |
| AccountController | ChangePassword() | GET / POST | `/Account/ChangePassword` | Kiểm tra mật khẩu hiện tại, mật khẩu mới ≥ 6 ký tự, khác mật khẩu cũ, nhập lại khớp; tạo salt mới và lưu chuỗi băm mới. |
| ErrorController | NotFound(), ServerError() | GET | `/Error/NotFound`, `/Error/ServerError` | `[AllowAnonymous]`. Trang lỗi 404 / 500 thân thiện; chỉ hiện chi tiết kỹ thuật khi chạy trên localhost. |

### 3.3.2. Trang người dùng (kế thừa `AppController`, bắt buộc đăng nhập)

| Controller | Action | Phương thức | URL | Mô tả |
|---|---|---|---|---|
| DashboardController | Index() | GET | `/Dashboard` | Đếm tổng số việc, đã xong, đang làm, chưa làm, quá hạn, cần làm hôm nay, xong trong tuần; lấy việc quá hạn, hôm nay, 7 ngày tới, vừa xong; tiến độ từng danh sách. |
| TodoController | Index(int? id, string view, string keyword, string priority, string sort, DateTime? date, int page = 1) | GET | `/Todo/Index/{id}?view=...` | `id` là mã danh sách; `id` null thì lấy tất cả; danh sách không phải của mình trả về 404. Lọc từ khóa, ưu tiên, ngày; đếm số việc từng tab; lọc theo tab (`ApplyView`), sắp xếp (`ApplySort`), phân trang 10 việc/trang bằng `PagedList<TodoItem>`. |
| TodoController | Details(int id) | GET | `/Todo/Details/{id}` | Lấy công việc của mình kèm danh sách (`Include`) và việc con; 404 nếu không có hoặc không phải của mình. |
| TodoController | Create() | GET / POST | `/Todo/Create` | Form `TodoFormViewModel`; kiểm tra danh sách thuộc về mình, ưu tiên, trạng thái, giờ chỉ đi kèm ngày; ghép ngày + giờ (không giờ = 23:59); trạng thái Hoàn thành thì ghi CompletedDate. |
| TodoController | QuickAdd(QuickAddModel model) | POST | `/Todo/QuickAdd` | `[Bind(Prefix = "QuickAdd")]`. Thêm nhanh từ trang danh sách rồi quay lại đúng trang đang xem (Post/Redirect/Get). |
| TodoController | Edit(int id) | GET / POST | `/Todo/Edit/{id}` | Sửa công việc của mình; cập nhật ngày hoàn thành theo trạng thái. |
| TodoController | Delete(int id) / DeleteConfirmed(int id) | GET / POST | `/Todo/Delete/{id}` | Trang xác nhận (báo số việc con bị xóa theo); xóa công việc, việc con bị xóa nhờ ON DELETE CASCADE. |
| TodoController | ToggleComplete(int id, string returnUrl) | POST | `/Todo/ToggleComplete/{id}` | Ô tròn: Hoàn thành ⇄ Chưa làm, rồi quay lại trang trước. |
| TodoController | SetStatus(int id, string status) | POST | `/Todo/SetStatus/{id}` | Đổi sang 1 trong 3 trạng thái ở trang chi tiết. |
| TodoController | AddSubTask / ToggleSubTask / DeleteSubTask | POST | `/Todo/AddSubTask`, `/Todo/ToggleSubTask/{id}`, `/Todo/DeleteSubTask/{id}` | Thêm (`[Bind(Prefix = "NewSubTask")]`, lỗi thì hiện lại trang chi tiết), đánh dấu, xóa việc con; chỉ việc con thuộc công việc của mình. |
| TodoController | Calendar(int? year, int? month) | GET | `/Todo/Calendar?year=&month=` | Dựng 42 ô (6 tuần, bắt đầu thứ 2), lấy công việc có hạn trong khoảng đó và gom theo ngày. |
| TodoController | Export(...) | GET | `/Todo/Export?...` | Xuất danh sách đang lọc ra file `.xlsx` bằng `ExcelExporter`. |
| CategoryController | Index() | GET | `/Category` | Các danh sách kèm tổng số việc, đã xong, quá hạn (1 câu SQL). |
| CategoryController | Create(), Edit(int id) | GET / POST | `/Category/Create`, `/Category/Edit/{id}` | Tên không trùng trong các danh sách của mình; màu phải thuộc bảng 8 màu. |
| CategoryController | Delete(int id) / Delete(int id, string option, int? moveToCategoryId) | GET / POST | `/Category/Delete/{id}` | Không xóa danh sách cuối cùng; `option = move`: chuyển công việc sang danh sách khác rồi xóa, gói trong một giao tác (`BeginTransaction`); `option = delete`: xóa luôn công việc. |
| CategoryController | Sidebar(string active) | Child action | (gọi trong `_Layout`) | `[ChildActionOnly]`. Dựng menu trái: các danh sách kèm số việc chưa xong, số việc hôm nay, quá hạn. |

### 3.3.3. Trang quản trị (Area Admin)

| Controller | Action | Phương thức | URL | Mô tả |
|---|---|---|---|---|
| DashboardController | Index() | GET | `/Admin` | Đếm tài khoản, tài khoản quản trị / bị khóa / mới; tổng công việc, đã xong, quá hạn; số việc tạo / hoàn thành theo ngày bằng `GroupBy(DbFunctions.TruncateTime(...))`. |
| AccountController | Index(string keyword, string filter, int page = 1) | GET | `/Admin/Account?keyword=&filter=` | Tìm, lọc, phân trang; chiếu sang `AccountRow` kèm số danh sách, số công việc (`SelectMany`). |
| AccountController | ToggleLock(int id) / ToggleAdmin(int id) | POST | `/Admin/Account/ToggleLock/{id}`, `/ToggleAdmin/{id}` | Không áp dụng cho chính mình; phải bỏ quyền quản trị trước khi khóa; tài khoản bị khóa không cấp quyền được. |
| AccountController | ResetPassword(int id) | POST | `/Admin/Account/ResetPassword/{id}` | Tạo mật khẩu tạm 8 ký tự, salt mới; hiện mật khẩu tạm trong thông báo. |
| AccountController | Delete(int id) / DeleteConfirmed(int id) | GET / POST | `/Admin/Account/Delete/{id}` | Trang xác nhận; không xóa chính mình hoặc tài khoản quản trị; xóa tài khoản, dữ liệu con bị xóa theo cascade. |

## 3.4. Bảo mật

| Nguy cơ | Giải pháp trong đồ án |
|---|---|
| Truy cập khi chưa đăng nhập | Filter `LoginRequiredAttribute` (implements `IAuthorizationFilter`) đăng ký **toàn cục**: mọi action đều yêu cầu `Session["AccountId"]`, trừ action / controller có `[AllowAnonymous]`. Chưa đăng nhập thì chuyển tới trang đăng nhập kèm `returnUrl`. |
| Tài khoản bị khóa vẫn đang đăng nhập | Mỗi request filter kiểm tra lại tài khoản còn tồn tại và chưa bị khóa; nếu không thì xóa Session và đăng xuất ngay. |
| Người dùng thường vào trang quản trị | Filter `AdminOnlyAttribute` (toàn cục) chỉ cho Session có `IsAdmin = true` vào Area Admin. Route mặc định đặt `UseNamespaceFallback = false`. |
| Xem / sửa dữ liệu của người khác (IDOR) | Mọi truy vấn đi qua `MyTodos` / `MyCategories` trong lớp cha `AppController` (`Where(t => t.Category.AccountId == CurrentAccountId)`); việc con kiểm tra qua `TodoItem.Category.AccountId`; khi thêm / sửa công việc kiểm tra danh sách chọn có thuộc về mình. Sai thì trả về 404. |
| Lộ mật khẩu | Lưu `SHA256(Salt + mật khẩu)`, salt 16 byte ngẫu nhiên riêng từng tài khoản (`RNGCryptoServiceProvider`); đổi / đặt lại mật khẩu thì tạo salt mới; so sánh chuỗi băm với thời gian không đổi. Chuỗi kết nối dùng Windows Authentication. |
| Dò mật khẩu (brute force) | Sai 5 lần trong 15 phút (theo tên đăng nhập + IP) thì khóa đăng nhập 5 phút (`Helpers/AttemptLimiter.cs`, lưu trong `HttpRuntime.Cache`). |
| CSRF (giả mạo yêu cầu) | `@Html.AntiForgeryToken()` trong **mọi** form POST và `[ValidateAntiForgeryToken]` trên **mọi** action POST (kể cả đăng xuất, đánh dấu hoàn thành, việc con, khóa tài khoản). |
| SQL Injection | Mọi truy vấn qua **Entity Framework / LINQ** (SQL có tham số); không ghép chuỗi SQL. |
| XSS | Razor tự mã hóa HTML; **không dùng `Html.Raw`**; ghi chú giữ xuống dòng bằng CSS `white-space: pre-line`; màu danh sách chỉ nhận giá trị trong bảng màu cố định (không cho chèn CSS). |
| Overposting | Dùng ViewModel riêng (`TodoFormViewModel`, `CategoryFormViewModel`, `QuickAddModel`, `SubTaskFormModel`, `RegisterViewModel`, `ProfileViewModel`); `AccountId`, `CreatedDate`, `CompletedDate`, `IsAdmin`, `IsLocked` do server gán. |
| Dữ liệu không hợp lệ | Kiểm tra **2 lớp**: client (jQuery Validation Unobtrusive) và server (DataAnnotations + kiểm tra bổ sung); ràng buộc CHECK, UNIQUE, FOREIGN KEY trong database. |
| Open Redirect | `returnUrl` chỉ dùng khi `Url.IsLocalUrl(returnUrl)` trả về true. |
| Chèn công thức vào file Excel | File xuất ghi mọi chữ dạng *inline string* nên Excel không chạy chuỗi bắt đầu bằng `=`, `+`, `-`, `@`. |
| Lộ thông tin hệ thống | Trang lỗi 404/500 thân thiện, chi tiết lỗi chỉ hiện trên localhost; ẩn header `X-AspNetMvc-Version`, `X-Powered-By`; header `X-Frame-Options`, `X-Content-Type-Options`; cookie `HttpOnly`. |

## 3.5. Kiểm tra và xuất bản

### 3.5.1. Kiểm tra (test case)

> Cột **Kết quả** để trống: chạy thử từng trường hợp trên máy của bạn rồi điền "Đạt" / "Không đạt".

| STT | Chức năng | Các bước thực hiện | Dữ liệu thử | Kết quả mong đợi | Kết quả |
|---|---|---|---|---|---|
| 1 | Trang giới thiệu | Mở `http://localhost:50790/` khi chưa đăng nhập | – | Hiện trang giới thiệu, nút Đăng ký / Đăng nhập | |
| 2 | Chặn truy cập khi chưa đăng nhập | Mở `/Todo` khi chưa đăng nhập | – | Chuyển tới trang đăng nhập; đăng nhập xong quay lại `/Todo` | |
| 3 | Đăng ký – bỏ trống | Bấm Đăng ký khi chưa nhập gì | – | Báo lỗi đỏ dưới từng ô | |
| 4 | Đăng ký – trùng | Tên đăng nhập `demo` | demo | Báo "Tên đăng nhập đã có người dùng." | |
| 5 | Đăng ký – hợp lệ | Nhập đủ thông tin hợp lệ | Nguyễn Văn B, b@example.com, nguyenvanb, 123456 | Vào Tổng quan, có sẵn danh sách "Việc chung" | |
| 6 | Đăng nhập sai | demo / 111111 | – | Báo "Tên đăng nhập hoặc mật khẩu không đúng." | |
| 7 | Tài khoản bị khóa | lan / 123456 | – | Báo "Tài khoản này đã bị khóa..." | |
| 8 | Khóa đăng nhập tạm | Nhập sai mật khẩu 5 lần liên tiếp | demo / 111111 | Lần 5 báo "Đăng nhập bị khóa 5 phút"; nhập đúng vẫn bị chặn trong 5 phút | |
| 9 | Tổng quan | Đăng nhập demo / 123456 | – | Hiện lời chào, 4 ô số liệu, việc hôm nay, quá hạn, 7 ngày tới, tiến độ | |
| 10 | Xem theo danh sách | Menu trái → Học tập | id = 1 | URL `/Todo/Index/1`, chỉ hiện việc thuộc Học tập | |
| 11 | Phân trang | Mở "Tất cả công việc" | 15 việc | Trang 1 có 10 việc, trang 2 có 5 việc | |
| 12 | Tab Quá hạn | Bấm tab "Quá hạn" | – | Chỉ hiện việc chưa xong đã qua hạn, ngày hạn màu đỏ | |
| 13 | Tìm không dấu | Ô tìm kiếm nhập "bao cao" | keyword | Tìm ra "Nộp báo cáo đồ án..." và "Gửi báo cáo tuần..." (collation Vietnamese_CI_AI) | |
| 14 | Sắp xếp theo ưu tiên | Chọn "Ưu tiên cao trước" | – | Việc ưu tiên Cao lên đầu, việc đã xong xuống cuối | |
| 15 | Thêm nhanh | Gõ "Mua sữa" ở ô thêm nhanh rồi Enter | Mua sữa | Thông báo đã thêm, việc mới xuất hiện trong danh sách | |
| 16 | Thêm công việc – bỏ trống | Bấm "Thêm công việc" khi chưa nhập | – | Báo "Vui lòng nhập tên công việc", "Vui lòng chọn danh sách" | |
| 17 | Thêm công việc – đầy đủ | Nhập tên, chọn danh sách, ngày mai 09:00, ưu tiên Cao | – | Mở trang chi tiết, hạn hiện "09:00, Thứ ... " | |
| 18 | Chọn giờ không chọn ngày | Chỉ nhập giờ 10:00 | – | Báo "Chọn ngày hạn trước khi chọn giờ." | |
| 19 | Đánh dấu hoàn thành | Bấm ô tròn của một việc | – | Việc bị gạch ngang, chuyển xuống cuối; trang chi tiết có "Hoàn thành lúc" | |
| 20 | Đổi trạng thái | Trang chi tiết → bấm "Đang làm" | – | Nhãn đổi thành "Đang làm", ngày hoàn thành bị xóa | |
| 21 | Việc con | Thêm "Chụp hình chương 3", đánh dấu xong, xóa | – | Thanh tiến độ và số 1/3, 2/3 cập nhật đúng | |
| 22 | Sửa, xóa công việc | Sửa tên rồi lưu; sau đó Xóa | – | Lưu thành công; xóa xong không còn trong danh sách, việc con bị xóa theo | |
| 23 | Xem việc của người khác | Đăng nhập demo, mở `/Todo/Details/16` (việc của admin) | id = 16 | Hiện trang 404, không lộ dữ liệu | |
| 24 | Tạo danh sách trùng tên | Danh sách → Tạo "Học tập" | Học tập | Báo "Bạn đã có danh sách tên "Học tập"." | |
| 25 | Xóa danh sách – chuyển việc | Xóa "Mua sắm", chọn chuyển sang "Cá nhân" | – | Danh sách bị xóa, 3 việc xuất hiện trong "Cá nhân" | |
| 26 | Xóa danh sách cuối cùng | Tài khoản mới chỉ có "Việc chung" → Xóa | – | Báo không thể xóa danh sách cuối cùng | |
| 27 | Lịch | Menu Lịch, bấm tháng sau / tháng này, bấm một ngày | – | Lịch đúng thứ, hôm nay tô navy; bấm ngày mở danh sách việc của ngày đó | |
| 28 | Xuất Excel | Trang danh sách → Xuất Excel | – | Tải về file `.xlsx`, mở bằng Excel đúng tiếng Việt, đúng cột | |
| 29 | Đổi thông tin, mật khẩu | Sửa họ tên; đổi mật khẩu với mật khẩu cũ sai / hợp lệ | – | Tên mới hiện trên thanh trên; báo lỗi / đổi thành công tương ứng | |
| 30 | Người dùng vào trang quản trị | Đăng nhập demo, mở `/Admin` | – | Về Tổng quan, báo "Bạn không có quyền vào trang quản trị." | |
| 31 | Quản trị – khóa tài khoản | admin → Tài khoản → demo → Khóa; tab đang đăng nhập demo bấm một trang bất kỳ | – | demo bị đăng xuất, đăng nhập lại bị từ chối; mở khóa lại thì đăng nhập được | |
| 32 | Quản trị – đặt lại mật khẩu | Đặt lại mật khẩu của lan, mở khóa lan, đăng nhập bằng mật khẩu tạm | – | Thông báo hiện mật khẩu tạm 8 ký tự; đăng nhập được bằng mật khẩu đó | |
| 33 | Quản trị – xóa tài khoản | Xóa tài khoản vừa đăng ký ở STT 5 | – | Trang xác nhận nêu số danh sách / công việc; xóa xong không còn trong bảng | |
| 34 | Chặn XSS | Thêm công việc tên `<b>test</b>` hoặc ghi chú có `<script>` | – | Không chạy mã; hiện trang báo dữ liệu chứa ký tự không được phép | |
| 35 | Trang 404 | Mở `/abc/xyz` | – | Hiện trang 404 thân thiện | |
| 36 | Responsive | F12 → chế độ điện thoại | – | Menu trái thành nút ☰ mở khung trượt, lịch thành danh sách theo ngày, không cuộn ngang | |

### 3.5.2. Xuất bản (Publish) lên IIS

1. **Chuẩn bị máy chủ**: Windows có bật IIS (*Control Panel → Programs → Turn Windows features on or off → Internet Information Services*,
   tích thêm *World Wide Web Services → Application Development Features → ASP.NET 4.8*), cài SQL Server và chạy script `TodoListDB.sql`.
2. **Publish từ Visual Studio**: chuột phải project `TodoListMVC` → **Publish** → **Folder** → chọn thư mục, ví dụ `D:\Publish\TodoList` →
   cấu hình **Release** → **Publish**. Kết quả gồm các file `.cshtml`, `Content`, `Scripts`, `bin` (đã có `bin\roslyn`), `Web.config`.
   (File `Web.Release.config` tự tắt `debug="true"` khi publish.)
3. **Tạo website trong IIS**: mở *IIS Manager* → *Sites* → **Add Website**: đặt tên `TodoList`, *Physical path* là thư mục publish, chọn port (ví dụ 8080).
   Application Pool dùng **.NET CLR v4.0**, *Managed pipeline mode*: **Integrated**.
4. **Quyền truy cập**:
   - Vì chuỗi kết nối dùng *Integrated Security*, cần tạo login cho `IIS AppPool\TodoList` trong SQL Server
     (SSMS → Security → Logins → New Login) và cấp quyền `db_datareader`, `db_datawriter` trên database `TodoListDB`;
     hoặc đổi chuỗi kết nối sang tài khoản SQL (`User ID=...;Password=...`) – khi đó **không** đưa file cấu hình chứa mật khẩu lên GitHub.
5. Truy cập `http://localhost:8080/` để kiểm tra. Nếu website được đặt trong thư mục con (Virtual Application) thì sửa đường dẫn trong
   phần `<httpErrors>` của Web.config cho đúng (ví dụ `/TodoList/Error/NotFound`).
6. Có thể đưa lên hosting hỗ trợ **ASP.NET 4.8 + SQL Server** bằng cách upload thư mục publish (FTP / Web Deploy), chạy script SQL trên
   database của hosting và sửa chuỗi kết nối trong `Web.config` theo thông tin hosting cung cấp; nên bật **HTTPS** khi chạy thật.

---

# CHƯƠNG 4. KẾT LUẬN

## 4.1. Kết quả đạt được

- Xây dựng hoàn chỉnh website quản lý danh sách công việc cá nhân **TodoList** theo mô hình **ASP.NET MVC 5**, gồm phần công khai, phần người dùng
  và phần quản trị (Area Admin): đăng ký, đăng nhập; quản lý danh sách và công việc với hạn, mức ưu tiên, trạng thái, việc con; thêm nhanh,
  đánh dấu hoàn thành một cú bấm; lọc theo tab, tìm kiếm, sắp xếp, phân trang; tổng quan, lịch tháng, xuất Excel; quản lý tài khoản.
- Thiết kế cơ sở dữ liệu **TodoListDB** gồm 4 bảng chuẩn hóa với đầy đủ ràng buộc được đặt tên rõ ràng; áp dụng **Entity Framework 6**
  theo hướng **Database First** với các lớp entity và DbContext viết tay khớp chính xác với script.
- Bảo đảm **riêng tư dữ liệu** giữa các tài khoản và áp dụng nhiều biện pháp **bảo mật**: filter bắt đăng nhập và phân quyền, băm mật khẩu có salt,
  khóa đăng nhập tạm, chống IDOR, CSRF, SQL Injection, XSS, overposting, trang lỗi thân thiện.
- Giao diện tiếng Việt gọn gàng theo một hệ thống thiết kế thống nhất (màu, font, khoảng cách định nghĩa bằng biến CSS), **responsive** nhờ Bootstrap 5,
  kiểm tra ở các bề rộng 375px, 768px, 1280px.
- Nắm vững quy trình xây dựng một ứng dụng web: phân tích yêu cầu, thiết kế cơ sở dữ liệu, lập trình theo MVC, kiểm thử và triển khai.

## 4.2. Hạn chế

- Chưa có nhắc việc qua email / thông báo trình duyệt khi sắp đến hạn; chưa có công việc lặp lại (hằng ngày, hằng tuần).
- Chưa chia sẻ danh sách cho người khác cùng làm; chưa đính kèm tệp vào công việc.
- Chưa có chức năng tự lấy lại mật khẩu qua email (phải nhờ quản trị viên đặt lại).
- Mật khẩu dùng SHA256 + salt, chưa dùng thuật toán băm chậm chuyên dụng (PBKDF2 / BCrypt); bộ đếm khóa đăng nhập lưu trong bộ nhớ nên về 0 khi khởi động lại website.
- Sắp xếp thủ công (kéo thả) thứ tự công việc chưa hỗ trợ.
- Chưa có kiểm thử tự động (unit test) và chưa triển khai HTTPS.

## 4.3. Hướng mở rộng

- Nhắc việc qua email / Web Push trước hạn; công việc lặp lại; nhãn (tag) gắn nhiều chủ đề cho một công việc.
- Chia sẻ danh sách, giao việc cho thành viên khác, bình luận trong công việc; đính kèm tệp.
- Kéo thả để sắp xếp công việc và chuyển trạng thái dạng bảng Kanban (Chưa làm / Đang làm / Hoàn thành).
- Thống kê nâng cao bằng biểu đồ (số việc hoàn thành theo tuần, tỉ lệ đúng hạn).
- Quên mật khẩu qua email, đăng nhập bằng Google; băm mật khẩu bằng PBKDF2 / BCrypt; bật HTTPS; ASP.NET Identity.
- Ứng dụng di động dùng chung dữ liệu qua Web API; chuyển sang **ASP.NET Core MVC** để chạy đa nền tảng, triển khai lên cloud.
