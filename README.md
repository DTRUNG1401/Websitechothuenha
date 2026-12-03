# TodoListMVC – Website quản lý danh sách công việc cá nhân

Đồ án môn **Lập trình web**: xây dựng ứng dụng web quản lý danh sách công việc cá nhân bằng **ASP.NET MVC 5**,
**Entity Framework 6 (Database First)** và **SQL Server**.

- **Người dùng** (đăng ký tài khoản riêng): tạo danh sách công việc theo chủ đề, thêm / sửa / xóa công việc với hạn hoàn thành,
  mức ưu tiên, trạng thái, việc con; đánh dấu hoàn thành bằng một cú bấm; lọc Hôm nay / 7 ngày tới / Quá hạn / Đã xong,
  tìm kiếm, sắp xếp, phân trang; trang tổng quan, lịch tháng, xuất Excel; sửa thông tin cá nhân, đổi mật khẩu.
- **Quản trị viên** (Area `Admin`): số liệu toàn hệ thống, quản lý tài khoản (khóa / mở khóa, cấp / bỏ quyền quản trị,
  đặt lại mật khẩu, xóa). Quản trị viên **không xem được nội dung công việc** của người dùng.

> Phiên bản trước của repo là đề tài "Website cho thuê nhà" (RentHouseMVC) – đã được thay bằng đề tài đúng này.
> Mã nguồn cũ vẫn nằm trong lịch sử Git (commit `3784965`) nếu cần xem lại.

---

## 1. Công nghệ sử dụng

| Thành phần | Phiên bản / ghi chú |
|---|---|
| Ngôn ngữ | C# (.NET Framework **4.8**) |
| Framework web | **ASP.NET MVC 5.2.9** (Razor 3.2.9, WebPages 3.2.9) |
| ORM | **Entity Framework 6.4.4** – kiểu *Database First*: database tạo bằng script SQL, entity class và `TodoListDBContext` viết tay khớp đúng script |
| Cơ sở dữ liệu | **SQL Server Express** (database `TodoListDB`) |
| Giao diện | **Bootstrap 5.3.3** (tùy biến bằng biến CSS trong `Content/theme.css`), **Bootstrap Icons 1.11.3**, font **Be Vietnam Pro** – tất cả copy thẳng vào project, lấy từ npm, không dùng CDN |
| Kiểm tra dữ liệu phía client | jQuery 3.7.1, jQuery Validation 1.19.5, jQuery Validation Unobtrusive 4.0.0 |
| Biên dịch view C# mới | Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 |
| IDE | Visual Studio 2022, chạy bằng IIS Express |

Gói NuGet (khai báo trong `TodoListMVC/packages.config`, Visual Studio tự tải về thư mục `packages/` khi Build – thư mục này không được đưa lên GitHub):
`EntityFramework 6.4.4`, `Microsoft.AspNet.Mvc 5.2.9`, `Microsoft.AspNet.Razor 3.2.9`, `Microsoft.AspNet.WebPages 3.2.9`,
`Microsoft.Web.Infrastructure 2.0.0`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1`.

---

## 2. Cấu trúc thư mục

```
TodoListMVC.sln                   <- mở file này bằng Visual Studio 2022
Database/
  TodoListDB.sql                  <- script tạo database + dữ liệu mẫu
BaoCao/
  NOI_DUNG_BAO_CAO.md             <- nội dung viết sẵn cho báo cáo
  GHI_CHU_CHUP_HINH.md            <- hướng dẫn chụp hình cho Chương 3
TodoListMVC/
  App_Start/                      <- RouteConfig, FilterConfig (đăng ký 2 filter toàn cục)
  App_GlobalResources/            <- thông báo lỗi kiểu dữ liệu bằng tiếng Việt
  Areas/Admin/                    <- trang quản trị (Dashboard, Account, _AdminLayout)
  Content/                        <- bootstrap, bootstrap-icons, theme.css, app.css, admin.css, fonts, favicon
  Controllers/                    <- Home, Account, Dashboard, Todo, Category, Error (+ AppController lớp cha)
  Filters/                        <- LoginRequiredAttribute (bắt đăng nhập), AdminOnlyAttribute (phân quyền Admin)
  Helpers/                        <- PasswordHelper (SHA256 + salt), PagedList (phân trang tự viết),
                                     TodoQuery (lọc / sắp xếp), DisplayHelper (định dạng ngày, hạn),
                                     AttemptLimiter (khóa đăng nhập), ExcelExporter (xuất .xlsx)...
  Models/                         <- Account, Category, TodoItem, SubTask, TodoListDBContext
    ViewModels/                   <- các lớp dữ liệu cho View / form
    TodoListClassDiagram.cd       <- Class Diagram của Visual Studio
  Scripts/                        <- jquery, bootstrap.bundle, validation, app.js
  Views/                          <- Home, Account, Dashboard, Todo, Category, Error, Shared (_Layout, _PublicLayout, partial)
  Global.asax, Web.config, packages.config, TodoListMVC.csproj
```

---

## 3. Hướng dẫn cài đặt và chạy (từng bước)

### Bước 1 – Cài Visual Studio 2022
1. Tải **Visual Studio 2022 Community** (miễn phí) tại https://visualstudio.microsoft.com/vs/
2. Trong *Visual Studio Installer*, tab **Workloads**, tích chọn **ASP.NET and web development**.
3. Tab **Individual components**, kiểm tra đã tích:
   - **.NET Framework 4.8 targeting pack**
   - **Class Designer** (để mở file Class Diagram `.cd` khi làm báo cáo)
4. Bấm **Install** và chờ cài xong.

### Bước 2 – Cài SQL Server Express và SSMS
1. Tải **SQL Server 2022 Express** tại https://www.microsoft.com/sql-server/sql-server-downloads → chọn kiểu cài **Basic**.
   Tên instance mặc định là `SQLEXPRESS` → tên server là `.\SQLEXPRESS` (hoặc `TEN-MAY\SQLEXPRESS`).
2. Tải **SQL Server Management Studio (SSMS)** tại https://aka.ms/ssmsfullsetup và cài đặt.

### Bước 3 – Tải source code
- Cách 1: trên trang GitHub của repo bấm **Code → Download ZIP**, rồi giải nén.
- Cách 2: `git clone <link repo>`. Đã clone từ trước thì trong Visual Studio chọn **Git → Pull**.

> Nên đặt project ở đường dẫn ngắn, **không có dấu tiếng Việt và khoảng trắng**, ví dụ `D:\DoAn\TodoListMVC`.

### Bước 4 – Tạo database bằng script SQL
1. Mở **SSMS** → *Server name*: `.\SQLEXPRESS` → *Authentication*: **Windows Authentication** → **Connect**.
2. Menu **File → Open → File...** → chọn `Database\TodoListDB.sql`.
3. Bấm **Execute** (F5). Script sẽ xóa database `TodoListDB` cũ (nếu có), tạo lại 4 bảng và thêm dữ liệu mẫu.
4. Cuối script có bảng kiểm tra: `Account 3`, `Category 7`, `TodoItem 19`, `SubTask 17` là thành công.

> Hạn của các công việc mẫu được tính theo **ngày chạy script** (có việc quá hạn, việc hôm nay, việc sắp tới).
> Muốn dữ liệu mẫu "mới" lại cho đúng ngày thì chạy lại script.

### Bước 5 – Đổi tên server trong chuỗi kết nối (nếu cần)
Mở `TodoListMVC\Web.config`, tìm:

```xml
<add name="TodoListDBContext" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=TodoListDB;Integrated Security=True" providerName="System.Data.SqlClient" />
```

Nếu ở Bước 4 bạn kết nối SSMS bằng tên server khác thì sửa phần `Data Source` cho giống, ví dụ:

| Bạn cài | Data Source |
|---|---|
| SQL Server Express (mặc định) | `.\SQLEXPRESS` |
| SQL Server bản Developer/Standard (instance mặc định) | `.` hoặc `localhost` |
| LocalDB đi kèm Visual Studio | `(localdb)\MSSQLLocalDB` |
| Instance có tên khác | `TEN-MAY\TEN-INSTANCE` |

### Bước 6 – Mở project, Build và chạy
1. Mở file **`TodoListMVC.sln`** bằng Visual Studio 2022.
2. Menu **Build → Build Solution** (Ctrl+Shift+B). Lần đầu Visual Studio sẽ **tự tải các gói NuGet** về thư mục `packages` (cần Internet).
   Nếu không tự tải: chuột phải vào Solution → **Restore NuGet Packages**, rồi Build lại.
3. Bấm **F5** (hoặc Ctrl+F5) để chạy bằng IIS Express. Trình duyệt mở trang giới thiệu `http://localhost:50790/`.

### Bước 7 – Đăng nhập
| Vai trò | Tên đăng nhập | Mật khẩu | Ghi chú |
|---|---|---|---|
| Người dùng có sẵn dữ liệu mẫu | `demo` | `123456` | 4 danh sách, 15 công việc |
| Quản trị viên | `admin` | `123456` | Vào trang quản trị: menu tên người dùng → **Trang quản trị**, hoặc `http://localhost:50790/Admin` |
| Người dùng đang bị khóa | `lan` | `123456` | Đăng nhập sẽ bị từ chối – dùng để thử chức năng khóa / mở khóa |

Hoặc bấm **Đăng ký miễn phí** để tạo tài khoản mới (tự có sẵn danh sách "Việc chung").

---

## 4. Xử lý lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `Could not find a part of the path '...\bin\roslyn\csc.exe'` | Project có bước tự chép bộ biên dịch sau khi Build. Chọn **Build → Rebuild Solution** rồi F5 lại. Nếu vẫn lỗi: đóng hẳn Visual Studio, mở lại `TodoListMVC.sln`, Rebuild. Cách thủ công: chép toàn bộ file trong `packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.1\tools\RoslynLatest\` vào `TodoListMVC\bin\roslyn\`. |
| `This project references NuGet package(s) that are missing...` | Chuột phải Solution → **Restore NuGet Packages** → Build lại. Kiểm tra máy có Internet. |
| Trang lỗi 500 với chi tiết *A network-related or instance-specific error... SQL Server* | Sai `Data Source` (Bước 5) hoặc dịch vụ SQL Server chưa chạy: mở `services.msc` → **SQL Server (SQLEXPRESS)** → *Start*. |
| *Cannot open database "TodoListDB" requested by the login* | Chưa chạy script SQL (Bước 4) hoặc đang kết nối nhầm server. |
| Port 50790 đã bị chương trình khác dùng | Chuột phải project → **Properties → Web** → đổi số port ở *Project Url* → **Create Virtual Directory**. |
| Tiếng Việt trong SSMS bị lỗi font | File script lưu dạng UTF-8 có BOM; hãy mở bằng **File → Open** của SSMS, không copy qua trình soạn thảo khác. |
| Đăng nhập báo "Bạn đã nhập sai quá 5 lần" | Chờ 5 phút, hoặc dừng rồi chạy lại website (bộ đếm nằm trong bộ nhớ). |

Khi chạy trên máy cá nhân (localhost), trang lỗi 500 hiển thị thêm dòng *Chi tiết kỹ thuật* để dễ tìm nguyên nhân.

---

## 5. Chức năng chính

**Trang công khai** (không cần đăng nhập)
1. Trang giới thiệu website (`/`), Giới thiệu, Liên hệ; đăng ký, đăng nhập. Đã đăng nhập thì `/` chuyển thẳng vào trang Tổng quan.

**Người dùng** (phải đăng nhập)
1. **Tổng quan** (`/Dashboard`): lời chào theo giờ, 4 ô số liệu (cần làm hôm nay, quá hạn, đang làm, xong trong tuần), danh sách việc Hôm nay / Quá hạn / 7 ngày tới, tiến độ chung, tiến độ từng danh sách, việc vừa hoàn thành.
2. **Danh sách công việc** (`/Todo/Index/{id}`): `id` là mã danh sách, bỏ trống = tất cả. Tab Tất cả / Chưa xong / Hôm nay / 7 ngày tới / Quá hạn / Đã xong (kèm số lượng); tìm trong tên và ghi chú (không phân biệt dấu); lọc mức ưu tiên; sắp xếp theo hạn, ưu tiên, ngày tạo, tên; phân trang 10 việc/trang (tự viết `PagedList<T>`); **ô thêm nhanh** (gõ tên rồi Enter); bấm **ô tròn** để đánh dấu hoàn thành / mở lại; xuất Excel.
3. **Chi tiết công việc** (`/Todo/Details/{id}`): tên, trạng thái, mức ưu tiên, nhãn Quá hạn, danh sách, hạn, ngày tạo, ngày hoàn thành, ghi chú; nút đổi trạng thái Chưa làm / Đang làm / Hoàn thành; **việc con**: thêm ngay trong trang, đánh dấu xong, xóa, thanh tiến độ.
4. **Thêm / sửa / xóa công việc**: tên, danh sách, ghi chú, ngày hạn + giờ (không chọn giờ = cả ngày), mức ưu tiên, trạng thái. Xóa công việc thì xóa luôn việc con.
5. **Danh sách** (`/Category`): thẻ từng danh sách với màu, số việc, số việc quá hạn, % hoàn thành; tạo / sửa (tên + chọn 1 trong 8 màu) / xóa. Khi xóa chọn **chuyển công việc sang danh sách khác** hoặc **xóa luôn**; không xóa được danh sách cuối cùng.
6. **Lịch** (`/Todo/Calendar`): lịch tháng bắt đầu từ thứ 2, mỗi ngày hiện tối đa 3 công việc (màu theo danh sách), bấm ngày để xem tất cả việc của ngày đó; trên điện thoại hiện dạng danh sách theo ngày.
7. **Thông tin cá nhân** (`/Account/Profile`): sửa họ tên, email (không trùng); số liệu hoạt động. **Đổi mật khẩu**.
8. Menu trái: Tổng quan, Hôm nay, 7 ngày tới, Quá hạn (kèm số việc), Tất cả, Lịch, Đã hoàn thành, các danh sách (kèm số việc chưa xong). Ô tìm kiếm trên thanh đầu trang; phím tắt **N** để nhảy vào ô thêm nhanh.

**Quản trị viên** (`/Admin`)
1. Tổng quan hệ thống: số tài khoản, số tài khoản bị khóa, số công việc, tỉ lệ hoàn thành, hoạt động 7 ngày (số việc tạo / hoàn thành mỗi ngày), tài khoản mới nhất.
2. Tài khoản người dùng: tìm theo tên đăng nhập / họ tên / email, lọc Bị khóa / Quản trị viên, phân trang; **khóa / mở khóa**, **cấp / bỏ quyền quản trị**, **đặt lại mật khẩu** (hiện mật khẩu tạm 8 ký tự), **xóa tài khoản** (xóa luôn dữ liệu của tài khoản). Không thao tác được trên chính mình; phải bỏ quyền quản trị trước khi khóa / xóa.

---

## 6. Bảo mật đã áp dụng
- **Đăng nhập bằng Session**; filter `LoginRequiredAttribute` đăng ký toàn cục bắt đăng nhập cho mọi trang (chỉ trang giới thiệu, đăng nhập, đăng ký, trang lỗi có `[AllowAnonymous]`). Mỗi request kiểm tra lại tài khoản còn hoạt động: bị khóa / bị xóa là **đăng xuất ngay**.
- **Phân quyền**: filter `AdminOnlyAttribute` chỉ cho tài khoản `IsAdmin = 1` vào Area Admin. Route mặc định giới hạn namespace (`UseNamespaceFallback = false`).
- **Chống xem / sửa dữ liệu của người khác (IDOR)**: mọi truy vấn công việc, danh sách, việc con đều đi qua `MyTodos` / `MyCategories` (lọc theo tài khoản đang đăng nhập); gõ mã công việc của người khác lên URL chỉ nhận trang 404.
- **Mật khẩu** lưu dạng `SHA256(Salt + mật khẩu)`, mỗi tài khoản một salt ngẫu nhiên 16 byte (`RNGCryptoServiceProvider`); đổi mật khẩu thì đổi luôn salt; so sánh chuỗi băm với thời gian không đổi.
- **Khóa đăng nhập tạm thời**: sai 5 lần trong 15 phút (theo tên đăng nhập + IP) thì khóa 5 phút (`Helpers/AttemptLimiter.cs`).
- `[ValidateAntiForgeryToken]` cho **mọi** action POST, `@Html.AntiForgeryToken()` trong mọi form POST (kể cả nút Đăng xuất, đánh dấu hoàn thành).
- Kiểm tra dữ liệu ở **cả client** (jQuery Validation Unobtrusive) **và server** (DataAnnotations + kiểm tra bổ sung: danh sách thuộc về mình, màu thuộc bảng màu, trạng thái / ưu tiên hợp lệ, tên danh sách không trùng, email / tên đăng nhập không trùng).
- Dùng ViewModel riêng cho mọi form để chống overposting (`AccountId`, `CreatedDate`, `CompletedDate`, `IsAdmin` do server gán).
- Mọi truy vấn đi qua Entity Framework (LINQ, có tham số), **không ghép chuỗi SQL**; không dùng `Html.Raw` (ghi chú giữ xuống dòng bằng CSS `white-space: pre-line`).
- Chống Open Redirect với `Url.IsLocalUrl`; cookie `HttpOnly`; ẩn header phiên bản; `X-Frame-Options`, `X-Content-Type-Options`; trang lỗi 404 / 500 thân thiện.
- File Excel ghi chữ dạng *inline string* nên Excel không chạy chuỗi người dùng nhập dạng công thức (`=...`).

---

## 7. Các lựa chọn thiết kế (tự quyết định)

| Vấn đề | Lựa chọn | Lý do |
|---|---|---|
| Kiểu EF | Database First viết tay (không EDMX, không Migrations) | Code entity rõ ràng, dễ chụp hình báo cáo. `Database.SetInitializer<TodoListDBContext>(null)` đặt trong static constructor của DbContext. |
| Bảng | `Account`, `Category` (danh sách), `TodoItem` (công việc), `SubTask` (việc con) | Quan hệ một chuỗi Account 1–n Category 1–n TodoItem 1–n SubTask, đều `ON DELETE CASCADE` nên xóa tài khoản / danh sách / công việc là xóa sạch dữ liệu con, không có nhiều đường cascade. |
| Công việc thuộc tài khoản nào | Qua danh sách (`TodoItem.CategoryId` → `Category.AccountId`) | Mọi công việc bắt buộc thuộc một danh sách; không cần lưu trùng `AccountId` ở công việc. Đăng ký tài khoản tự tạo danh sách "Việc chung". |
| Xóa danh sách | Chọn chuyển công việc sang danh sách khác (gói trong 1 giao tác) hoặc xóa luôn; không xóa được danh sách cuối cùng | Không mất dữ liệu ngoài ý muốn; luôn có chỗ cho ô thêm nhanh. |
| Hạn hoàn thành | `DueDate` cho phép NULL; form có ngày + giờ, không chọn giờ thì lưu 23:59 và hiện "cả ngày" | Việc không có hạn vẫn được; việc "trong ngày" không cần chọn giờ. |
| Trạng thái, ưu tiên | Chuỗi tiếng Việt cố định + `CHECK`; `CompletedDate` chỉ có khi Hoàn thành (`CK_TodoItem_CompletedDate`) | Dữ liệu luôn nhất quán ngay ở mức database; hiển thị trực tiếp không cần bảng phụ. |
| Quá hạn | Tính lúc truy vấn (`Status <> 'Hoàn thành' AND DueDate < GETDATE()`), không lưu cột | Không bao giờ sai lệch theo thời gian. |
| Mật khẩu | SHA256 + salt riêng | Đơn giản, dễ giải thích trong báo cáo, an toàn hơn SHA256 thuần (2 người cùng mật khẩu vẫn khác chuỗi băm). |
| Màu danh sách | 8 màu cố định (`CategoryColors`), kiểm tra ở server + `CHECK` dạng `#RRGGBB` | Đủ tương phản, không cho chèn CSS tùy ý. |
| Phân trang | Tự viết `PagedList<T>` + partial `_Pager` | Không cài thêm thư viện. 10 dòng / trang. |
| Xuất Excel | File `.xlsx` tự tạo bằng `ZipArchive` + `XmlWriter` (`Helpers/ExcelExporter.cs`) | Không cài thêm thư viện; Excel mở đúng tiếng Việt và đúng cột trên mọi máy. |
| Layout | `_PublicLayout` (trang công khai), `_Layout` (người dùng: thanh trên + menu trái), `_AdminLayout` (quản trị) | Mỗi nhóm trang có bố cục phù hợp; menu trái do child action `Category/Sidebar` dựng. |
| Định dạng | `globalization culture="en-US"`, ngày hiển thị `dd/MM/yyyy` bằng `DisplayHelper` | Client và server đọc ngày `yyyy-MM-dd` giống nhau. |
| Đăng xuất | Form POST có AntiForgeryToken | Tránh bị đăng xuất bằng link giả mạo (CSRF). |
| HTTPS, port | Tắt SSL của IIS Express, port cố định `50790` | Chạy được ngay; tài liệu nhất quán. Khi publish thật nên bật HTTPS. |

---

## 8. Kiểm tra trước khi đẩy lên GitHub
Project được viết trên Linux (không có Visual Studio/MSBuild cho .NET Framework), nên đã kiểm tra bằng các bước tự động:
- Biên dịch **toàn bộ code C# và cả 35 file view Razor** (sinh code bằng chính Razor 3 của MVC 5) trên reference assemblies .NET Framework 4.8 với đúng các DLL NuGet: **0 lỗi, 0 cảnh báo**.
- Phân tích cú pháp script SQL bằng T-SQL ScriptDom của Microsoft: 0 lỗi; số giá trị trong mọi lệnh INSERT khớp số cột.
- Cho Entity Framework 6.4.4 tự dựng mô hình từ `TodoListDBContext` rồi so khớp với script: tên 4 bảng, tên / kiểu / độ dài / NULL của từng cột, 3 khóa ngoại và `ON DELETE CASCADE` **khớp hoàn toàn**; 36 truy vấn LINQ (6 tab × 4 cách sắp xếp, tổng quan, lịch, thống kê quản trị...) dịch được sang SQL có tham số.
- Chạy thử: mật khẩu `123456` của 3 tài khoản mẫu kiểm tra đúng với salt trong script; hàm hiển thị hạn, ghép ngày + giờ, cập nhật ngày hoàn thành cho kết quả đúng.
- Chụp các trang ở bề rộng 375px, 768px, 1280px trên bản xem trước dựng từ đúng CSS và markup của các view, thử đăng nhập, thêm nhanh, đánh dấu hoàn thành, việc con, lịch, khóa tài khoản: không lỗi JavaScript, không trang nào cuộn ngang.
- Rà toàn bộ 154 liên kết `Url.Action` / `Html.BeginForm` / `RedirectToAction` đều trỏ tới action có thật; mọi action POST có `[ValidateAntiForgeryToken]`; mọi file đều có trong `.csproj`.

Do không chạy được IIS Express + SQL Server trên Linux, bạn hãy chạy thử theo **Bước 6** trên Windows; nếu gặp lỗi xem mục 4.

---

## 9. Giao diện

| Thành phần | Quy ước |
|---|---|
| Màu | Navy `#1F3B66` cho thanh trên, nút chính, liên kết. Vàng `#F2B544` **chỉ** cho nút quan trọng (Thêm công việc, Đăng ký). Đỏ = quá hạn / ưu tiên cao / xóa, cam = ưu tiên trung bình, xanh lá = hoàn thành. Mỗi danh sách có màu riêng (chấm màu). |
| Chữ | Be Vietnam Pro, chữ thường 16px, giãn dòng 1.6; tiêu đề đậm 600–700. |
| Bố cục | Máy tính: thanh trên + menu trái cố định; điện thoại: menu trượt (nút ☰), lịch chuyển thành danh sách theo ngày. |
| Dòng công việc | Ô tròn hoàn thành · tên · dòng thông tin (danh sách, hạn, việc con 2/4, Đang làm) · mức ưu tiên bên phải. Việc xong bị gạch ngang. |
| Trợ năng | Tương phản chữ đạt WCAG AA, viền focus navy 2px, liên kết "Bỏ qua đến nội dung chính", nút chỉ có biểu tượng đều có chữ ẩn cho trình đọc màn hình. |

File CSS: `Content/theme.css` (biến màu, font, tùy biến Bootstrap – dùng chung), `Content/app.css` (trang công khai + trang người dùng),
`Content/admin.css` (trang quản trị). Font **Be Vietnam Pro** dùng giấy phép SIL Open Font License 1.1 (`Content/fonts/OFL.txt`).
