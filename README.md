# RentHouseMVC – Website cho thuê nhà

Đồ án môn **Lập trình web**: xây dựng ứng dụng web cho thuê nhà tại TP.HCM bằng **ASP.NET MVC 5**,
**Entity Framework 6 (Database First)** và **SQL Server**.

- **Khách** (không cần đăng nhập): xem nhà theo loại, tìm kiếm / lọc / sắp xếp, xem chi tiết (thư viện ảnh, bản đồ vị trí),
  lưu nhà yêu thích, đặt lịch xem nhà, tra cứu và tự hủy lịch hẹn bằng mã lịch hẹn, gửi tin nhắn liên hệ.
- **Quản trị viên** (Area `Admin`, đăng nhập bằng Session): dashboard thống kê, quản lý loại nhà, nhà (ảnh đại diện + thư viện ảnh),
  yêu cầu thuê (tìm kiếm, xuất Excel), tin nhắn liên hệ, tài khoản quản trị, đổi mật khẩu; khóa đăng nhập tạm thời khi nhập sai nhiều lần.

---

## 1. Công nghệ sử dụng

| Thành phần | Phiên bản / ghi chú |
|---|---|
| Ngôn ngữ | C# (.NET Framework **4.8**) |
| Framework web | **ASP.NET MVC 5.2.9** (Razor 3.2.9, WebPages 3.2.9) |
| ORM | **Entity Framework 6.4.4** – kiểu *Database First*: database tạo bằng script SQL, entity class và `RentHouseDBContext` viết tay khớp đúng script |
| Cơ sở dữ liệu | **SQL Server Express** (database `RentHouseDB`) |
| Giao diện | **Bootstrap 5.3.3** (tùy biến bằng biến CSS trong `Content/theme.css`), **Bootstrap Icons 1.11.3**, font **Be Vietnam Pro** (`@fontsource/be-vietnam-pro` 5.3.0) – tất cả copy thẳng vào project, lấy từ npm, không dùng CDN |
| Kiểm tra dữ liệu phía client | jQuery 3.7.1, jQuery Validation 1.19.5, jQuery Validation Unobtrusive 4.0.0 (lấy từ npm) |
| Biên dịch view C# mới | Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 |
| IDE | Visual Studio 2022, chạy bằng IIS Express |

Gói NuGet (khai báo trong `RentHouseMVC/packages.config`, Visual Studio tự tải về thư mục `packages/` khi Build – thư mục này không được đưa lên GitHub):
`EntityFramework 6.4.4`, `Microsoft.AspNet.Mvc 5.2.9`, `Microsoft.AspNet.Razor 3.2.9`, `Microsoft.AspNet.WebPages 3.2.9`,
`Microsoft.Web.Infrastructure 2.0.0`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1`.

---

## 2. Cấu trúc thư mục

```
RentHouseMVC.sln                  <- mở file này bằng Visual Studio 2022
Database/
  RentHouseDB.sql                 <- script tạo database + dữ liệu mẫu
BaoCao/
  NOI_DUNG_BAO_CAO.md             <- nội dung viết sẵn cho báo cáo
  GHI_CHU_CHUP_HINH.md            <- hướng dẫn chụp hình cho Chương 3
RentHouseMVC/
  App_Start/                      <- RouteConfig, FilterConfig
  App_GlobalResources/            <- thông báo lỗi kiểu dữ liệu bằng tiếng Việt
  Areas/Admin/                    <- trang quản trị (Controllers, Views, _AdminLayout)
  Content/                        <- bootstrap, bootstrap-icons, theme.css, site.css, admin.css
    fonts/                        <- font Be Vietnam Pro (woff2) + giấy phép OFL
    images/                       <- hero.jpg (ảnh đầu trang chủ), no-image.svg, favicon
    images/houses/                <- ảnh nhà (ảnh mẫu mau-XX.jpg + ảnh upload)
  Controllers/                    <- HomeController, HouseController, BookingController (tra cứu lịch hẹn), ErrorController
  Filters/                        <- AdminAuthorizeAttribute (kiểm tra đăng nhập Admin)
  Helpers/                        <- PagedList (phân trang tự viết), PasswordHelper (SHA256),
                                     DisplayHelper (định dạng giá), ImageHelper (upload ảnh),
                                     AttemptLimiter (khóa đăng nhập, chống spam), ExcelExporter (xuất .xlsx),
                                     SavedHouses (nhà đã lưu), PhoneHelper (so khớp số điện thoại)...
  Models/                         <- Category, House, RentalRequest, Account, HouseImage, ContactMessage,
                                     RentHouseDBContext
    ViewModels/                   <- các lớp dữ liệu cho View / form
    RentHouseClassDiagram.cd      <- Class Diagram của Visual Studio
  Scripts/                        <- jquery, bootstrap.bundle, validation, site.js, admin.js
  Views/                          <- Home, House, Booking, Error, Shared (_Layout, partial)
  Global.asax, Web.config, packages.config, RentHouseMVC.csproj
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
- Cách 2: `git clone <link repo>`.

> Nên đặt project ở đường dẫn ngắn, **không có dấu tiếng Việt và khoảng trắng**, ví dụ `D:\DoAn\RentHouseMVC`.

### Bước 4 – Tạo database bằng script SQL
1. Mở **SSMS** → *Server name*: `.\SQLEXPRESS` → *Authentication*: **Windows Authentication** → **Connect**.
2. Menu **File → Open → File...** → chọn `Database\RentHouseDB.sql`.
3. Bấm **Execute** (F5). Script sẽ xóa database `RentHouseDB` cũ (nếu có), tạo lại 6 bảng và thêm dữ liệu mẫu.
4. Cuối script có bảng kiểm tra: `Category 4`, `House 12`, `RentalRequest 5`, `Account 1`, `HouseImage 5`, `ContactMessage 3` là thành công.

> **Đã chạy script ở phiên bản trước (4 bảng)?** Phải **chạy lại script** để tạo thêm 2 bảng `HouseImage` và `ContactMessage`.
> Nếu không, trang chi tiết nhà, trang Liên hệ và trang quản trị sẽ báo lỗi *Invalid object name 'dbo.HouseImage'*.

> Nếu bạn đã chạy script ở phiên bản trước (ảnh mẫu tên `mau-XX.svg`), hãy **chạy lại script** để cột `Image` đổi sang `mau-XX.jpg`.
> Không chạy lại thì website vẫn chạy, chỉ là các nhà mẫu hiện ảnh "Chưa có ảnh".

### Bước 5 – Đổi tên server trong chuỗi kết nối (nếu cần)
Mở `RentHouseMVC\Web.config`, tìm:

```xml
<add name="RentHouseDBContext" connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=RentHouseDB;Integrated Security=True" providerName="System.Data.SqlClient" />
```

Nếu ở Bước 4 bạn kết nối SSMS bằng tên server khác thì sửa phần `Data Source` cho giống, ví dụ:

| Bạn cài | Data Source |
|---|---|
| SQL Server Express (mặc định) | `.\SQLEXPRESS` |
| SQL Server bản Developer/Standard (instance mặc định) | `.` hoặc `localhost` |
| LocalDB đi kèm Visual Studio | `(localdb)\MSSQLLocalDB` |
| Instance có tên khác | `TEN-MAY\TEN-INSTANCE` |

### Bước 6 – Mở project, Build và chạy
1. Mở file **`RentHouseMVC.sln`** bằng Visual Studio 2022.
2. Menu **Build → Build Solution** (Ctrl+Shift+B). Lần đầu Visual Studio sẽ **tự tải các gói NuGet** về thư mục `packages` (cần Internet).
   Nếu không tự tải: chuột phải vào Solution → **Restore NuGet Packages**, rồi Build lại.
3. Bấm **F5** (hoặc Ctrl+F5) để chạy bằng IIS Express. Trình duyệt mở trang chủ `http://localhost:50780/`.

### Bước 7 – Đăng nhập trang quản trị
- Địa chỉ: `http://localhost:50780/Admin` (hoặc bấm nút **Quản trị** trên thanh menu)
- Tài khoản mẫu: **admin** / **123456**
- Nên vào **Đổi mật khẩu** để đổi mật khẩu sau khi đăng nhập lần đầu.

---

## 4. Xử lý lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `Could not find a part of the path '...\bin\roslyn\csc.exe'` | Project đã có bước tự chép bộ biên dịch sau khi Build. Chọn **Build → Rebuild Solution** rồi F5 lại. Nếu vẫn lỗi: đóng hẳn Visual Studio, mở lại `RentHouseMVC.sln`, Rebuild. Cách thủ công: chép toàn bộ file trong `packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.1\tools\RoslynLatest\` vào thư mục `RentHouseMVC\bin\roslyn\` (tự tạo thư mục `roslyn` nếu chưa có). |
| `This project references NuGet package(s) that are missing...` | Chuột phải Solution → **Restore NuGet Packages** → Build lại. Kiểm tra máy có Internet. |
| Trang lỗi 500 với chi tiết *A network-related or instance-specific error... SQL Server* | Sai `Data Source` (Bước 5) hoặc dịch vụ SQL Server chưa chạy: mở `services.msc` → **SQL Server (SQLEXPRESS)** → *Start*. |
| *Cannot open database "RentHouseDB" requested by the login* | Chưa chạy script SQL (Bước 4) hoặc đang kết nối nhầm server. |
| *Invalid object name 'dbo.HouseImage'* (hoặc `'dbo.ContactMessage'`) | Database đang là bản cũ 4 bảng. Chạy lại `Database\RentHouseDB.sql` (Bước 4). |
| Port 50780 đã bị chương trình khác dùng | Chuột phải project → **Properties → Web** → đổi số port ở *Project Url* → **Create Virtual Directory**. |
| Tiếng Việt trong SSMS bị lỗi font | File script đã lưu dạng UTF-8 có BOM; hãy mở bằng **File → Open** của SSMS, không copy qua trình soạn thảo khác. |
| SSMS báo *Database diagram support objects cannot be installed...* khi vẽ Database Diagram | Xem cách xử lý trong `BaoCao/GHI_CHU_CHUP_HINH.md` (Hình Database Diagram). |

Khi chạy trên máy cá nhân (localhost), trang lỗi 500 hiển thị thêm dòng *Chi tiết kỹ thuật* để dễ tìm nguyên nhân; người truy cập từ máy khác chỉ thấy thông báo thân thiện.

---

## 5. Chức năng chính

**Phía khách**
1. Trang chủ: banner, ô tìm kiếm nhanh, thống kê, các loại nhà, 6 nhà còn trống mới đăng.
2. `/House/Index/{id}` – danh sách nhà theo loại (`id` = mã loại, bỏ trống = tất cả), phân trang 9 nhà/trang (tự viết `PagedList<T>`).
3. `/House/Search` – tìm theo từ khóa, lọc theo loại, quận, khoảng giá, diện tích tối thiểu, số phòng ngủ, chỉ nhà còn trống; sắp xếp theo ngày đăng hoặc giá.
4. `/House/Details/{id}` – **thư viện ảnh** (ảnh đại diện + ảnh khác, có nút trước/sau và ảnh nhỏ), giá (dạng `12.000.000 đ/tháng`),
   diện tích, địa chỉ, mô tả, trạng thái, **bản đồ vị trí** (Google Maps nhúng theo địa chỉ), các nhà cùng loại.
5. Form **đặt lịch xem nhà** ngay trong trang chi tiết; nhà **"Đã thuê"** thì ẩn form (server cũng chặn). Gửi xong hiện **mã lịch hẹn**.
6. `/Booking/Lookup` – **tra cứu lịch hẹn**: nhập mã lịch hẹn + số điện thoại đã đặt để xem tình trạng; lịch đang "Chờ duyệt" và chưa tới giờ thì khách **tự hủy** được.
7. **Lưu nhà yêu thích**: nút trái tim trên mỗi thẻ nhà và trang chi tiết; `/House/Saved` liệt kê các nhà đã lưu, số nhà đã lưu hiện trên header. Không cần tài khoản (lưu bằng cookie).
8. Trang Giới thiệu; trang **Liên hệ có form gửi tin nhắn** (lưu vào bảng `ContactMessage`); trang lỗi 404 / 500 thân thiện.

**Phía quản trị** (`/Admin`)
1. Đăng nhập / đăng xuất bằng Session, mật khẩu so sánh dạng SHA256.
2. Dashboard: tổng số nhà, số nhà còn trống, số yêu cầu chờ duyệt, số tin nhắn chưa đọc, 5 yêu cầu mới nhất, số nhà theo từng loại.
3. Thêm / sửa / xóa loại nhà – không cho xóa loại đang có nhà (báo lỗi rõ số nhà đang thuộc loại đó).
4. Thêm / sửa / xóa nhà, upload ảnh đại diện, **thư viện ảnh** (chọn nhiều ảnh một lúc, tối đa 10 ảnh khác / nhà, đánh dấu để xóa),
   đổi trạng thái Còn trống ⇄ Đã thuê bằng 1 cú bấm. Xóa nhà thì xóa luôn yêu cầu thuê và ảnh của nhà đó.
5. Danh sách yêu cầu thuê lọc theo trạng thái (Chờ duyệt / Đã duyệt / Đã hủy), **tìm theo tên / số điện thoại / email / mã**;
   duyệt, hủy, xóa, xem chi tiết; **xuất danh sách đang lọc ra file Excel (.xlsx)**.
6. **Tin nhắn liên hệ**: lọc tất cả / chưa đọc, mở tin nhắn tự đánh dấu đã đọc, đánh dấu chưa đọc, đánh dấu tất cả đã đọc, xóa. Số tin chưa đọc hiện ở menu trái.
7. **Tài khoản quản trị**: danh sách, thêm tài khoản (kiểm tra trùng tên đăng nhập), xóa (không xóa được tài khoản đang đăng nhập).
8. Đổi mật khẩu.

---

## 6. Bảo mật đã áp dụng
- Filter `AdminAuthorizeAttribute` đăng ký toàn cục, kiểm tra Session cho **toàn bộ Area Admin** (chỉ trang đăng nhập có `[AllowAnonymous]`).
  Route mặc định giới hạn namespace (`UseNamespaceFallback = false`) để không thể gọi controller Admin qua URL ngoài Area.
- `[ValidateAntiForgeryToken]` cho **mọi** action POST, `@Html.AntiForgeryToken()` trong mọi form POST (kể cả nút Đăng xuất).
- Kiểm tra dữ liệu ở **cả client** (jQuery Validation Unobtrusive) **và server** (DataAnnotations + kiểm tra bổ sung trong controller).
- Dùng ViewModel / `[Bind(Include=...)]` để chống overposting.
- Upload ảnh: chỉ nhận `.jpg/.jpeg/.png/.webp`, < 2MB, kiểm tra "chữ ký" đầu file, **đổi tên ngẫu nhiên** bằng GUID.
- Mọi truy vấn đi qua Entity Framework (LINQ, có tham số), **không ghép chuỗi SQL**.
- Không dùng `Html.Raw` với dữ liệu người dùng nhập (Razor tự mã hóa HTML, mô tả nhà giữ xuống dòng bằng CSS `white-space: pre-line`).
- Mật khẩu lưu dạng băm SHA256, so sánh thời gian không đổi; cookie `HttpOnly`; chống Open Redirect với `Url.IsLocalUrl`.
- Ẩn header phiên bản (`X-AspNetMvc-Version`, `X-Powered-By`), thêm `X-Frame-Options`, `X-Content-Type-Options`.
- Trang lỗi 404 / 500 thân thiện, không lộ thông tin kỹ thuật cho người dùng bên ngoài.
- **Khóa đăng nhập tạm thời**: nhập sai 5 lần trong 15 phút (theo tên đăng nhập + IP) thì khóa 5 phút (`Helpers/AttemptLimiter.cs`).
- **Tra cứu lịch hẹn** phải khớp cả mã lịch hẹn **và** số điện thoại; tra cứu sai 10 lần / 10 phút thì tạm khóa, chống dò mã.
- **Form liên hệ** có ô ẩn chống bot (honeypot) và giới hạn 5 tin nhắn / 10 phút cho mỗi IP.
- File Excel xuất ra ghi chữ dạng *inline string*, Excel không coi là công thức nên dữ liệu khách nhập (VD `=HYPERLINK(...)`) không chạy được.
- Sửa nhà chỉ xóa được ảnh thuộc chính nhà đó (kiểm tra mã ảnh ở server), mỗi ảnh vẫn qua đủ bước kiểm tra định dạng / dung lượng / chữ ký file.

---

## 7. Các lựa chọn thiết kế (tự quyết định)

| Vấn đề | Lựa chọn | Lý do |
|---|---|---|
| Kiểu EF | Database First viết tay (không EDMX, không Migrations) | Đúng yêu cầu đề; code entity rõ ràng, dễ chụp hình báo cáo. `Database.SetInitializer<RentHouseDBContext>(null)` đặt trong static constructor của DbContext. |
| Collation database | `Vietnamese_CI_AI` | Tìm kiếm không phân biệt hoa/thường và dấu thanh: gõ "phong tro" vẫn ra các nhà "Phòng trọ". |
| Cột cho phép NULL | `House.Description`, `House.Image`, `RentalRequest.CustomerEmail`, `RentalRequest.Note`, `ContactMessage.Email` | Nhà chưa có ảnh dùng ảnh placeholder; mô tả, email, ghi chú là thông tin không bắt buộc. Các cột khác `NOT NULL`. |
| Thư viện ảnh | Thêm bảng `HouseImage` (FK tới House, `ON DELETE CASCADE`); cột `House.Image` vẫn là ảnh đại diện | Giữ nguyên 4 bảng gốc theo đề, các trang cũ không phải sửa; ảnh khác hiện sau ảnh đại diện theo `SortOrder`. |
| Tin nhắn liên hệ | Thêm bảng `ContactMessage` có cột `IsRead` | Quản trị viên biết tin nào chưa xử lý; menu hiện số tin chưa đọc. |
| Nhà đã lưu | Cookie `rh_saved` chứa mã nhà (`12-5-3`), JavaScript thêm / bỏ, server đọc để hiện trang `/House/Saved` | Khách không cần tài khoản; không phải thêm bảng. |
| Tra cứu lịch hẹn | Mã lịch hẹn (= `RequestId`) + số điện thoại đã đặt | Không cần tài khoản khách; phải biết cả hai mới xem được nên người khác không dò được thông tin. |
| Bản đồ | Nhúng Google Maps theo địa chỉ (`maps.google.com/maps?q=...&output=embed`) | Không cần API key, không phải lưu tọa độ. Cần Internet khi xem. |
| Xuất Excel | File `.xlsx` tự tạo bằng `ZipArchive` + `XmlWriter` (`Helpers/ExcelExporter.cs`) | Không cài thêm thư viện; Excel mở đúng tiếng Việt và đúng cột trên mọi máy (file `.csv` dễ lỗi dấu và lỗi dấu phân cách). |
| Khóa đăng nhập, chống spam | Bộ đếm trong `HttpRuntime.Cache` (`Helpers/AttemptLimiter.cs`) | Không cần thêm bảng; khởi động lại website thì bộ đếm về 0 (chấp nhận được với đồ án). |
| Ràng buộc thêm | `CHECK` cho Status/Price/Acreage/Bedrooms, `UNIQUE` cho `Account.Username` và `Category.CatName`, `DEFAULT` cho Status và ngày | Dữ liệu luôn hợp lệ ngay ở mức database. |
| Quận/huyện | Danh sách cố định 22 quận/huyện TP.HCM (`Helpers/SearchOptions.cs`) | Tránh nhập sai chính tả, dùng chung cho form nhập và bộ lọc. |
| Khoảng giá | Ô chọn: dưới 3tr, 3–5tr, 5–10tr, 10–20tr, trên 20tr | Dễ dùng hơn 2 ô nhập số. Số phòng ngủ và diện tích lọc theo "từ ... trở lên". |
| Phân trang | Tự viết `PagedList<T>` + partial `_Pager` | Không cài thêm thư viện (đúng yêu cầu). Khách 9 nhà/trang, Admin 10 dòng/trang. |
| Định dạng số | `globalization culture="en-US"`, giá hiển thị bằng `DisplayHelper.FormatPrice` | Client (jQuery Validate) và server đọc số `45.5` giống nhau; giá vẫn hiển thị kiểu Việt Nam `12.000.000 đ/tháng`. |
| Thư viện JS | jQuery, jQuery Validation lấy từ npm và copy vào `Scripts/` | Giống cách lấy Bootstrap; giảm số gói NuGet. Không dùng `System.Web.Optimization` (bundling) để project gọn. |
| Ảnh mẫu | 11 file `mau-XX.jpg` + `hero.jpg` (ảnh thật từ Pexels, nguồn ở mục 11) + 1 nhà để trống ảnh (hiện `no-image.svg`) | Đổi ảnh chỉ cần chép đè file, không phải sửa code hay database. Ảnh upload mới lưu ở `Content/images/houses` với tên GUID. |
| Đăng xuất | Form POST có AntiForgeryToken | Tránh bị đăng xuất bằng link giả mạo (CSRF). |
| HTTPS | Tắt SSL của IIS Express | Chạy được ngay, không phải cài chứng chỉ khi F5. Khi publish thật nên bật HTTPS. |
| Port | `http://localhost:50780/` | Cố định để tài liệu hướng dẫn nhất quán. |

---

## 8. Kiểm tra trước khi đẩy lên GitHub
Project được viết trên môi trường Linux (không có Visual Studio/MSBuild cho .NET Framework), nên đã kiểm tra bằng các bước tự động:
- Biên dịch **toàn bộ code C# và cả 40 file view Razor** (sinh code bằng chính Razor 3 của MVC 5) trên reference assemblies .NET Framework 4.8 với đúng các DLL NuGet ở trên: **0 lỗi, 0 cảnh báo**.
- Phân tích cú pháp script SQL bằng thư viện T-SQL ScriptDom của Microsoft: 0 lỗi; số giá trị trong mọi lệnh INSERT khớp số cột.
- Cho Entity Framework 6.4.4 tự dựng mô hình từ `RentHouseDBContext` rồi so khớp với script: tên 6 bảng, tên/kiểu/độ dài/NULL của từng cột, 3 khóa ngoại và `ON DELETE CASCADE` **khớp hoàn toàn**; 17 truy vấn LINQ chính (kể cả tìm yêu cầu, nhà đã lưu, thư viện ảnh, tin nhắn) dịch được sang SQL có tham số.
- Chạy thử `ExcelExporter` tạo file `.xlsx`, mở lại bằng openpyxl và LibreOffice: đúng tiếng Việt, số điện thoại giữ số 0 đầu, chuỗi dạng công thức không bị chạy.
- Chụp các trang (khách + quản trị) ở bề rộng 375px, 768px, 1280px và thử thao tác: lưu nhà, chuyển ảnh, đặt lịch → nhận mã → tra cứu → tự hủy, gửi liên hệ, tìm yêu cầu: không lỗi JavaScript, không trang nào cuộn ngang.
- Rà toàn bộ 170 liên kết `Url.Action` / `Html.BeginForm` / `RedirectToAction` đều trỏ tới action có thật; mọi action POST có `[ValidateAntiForgeryToken]`; mọi file đều có trong `.csproj`.

Do không chạy được IIS Express + SQL Server trên Linux, bạn hãy chạy thử theo **Bước 6** trên Windows; nếu gặp lỗi xem mục 4.

---

## 9. Tài khoản mẫu
| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị viên | `admin` | `123456` |

Mật khẩu trong database được lưu dạng SHA256 (`8d969eef...6c92`), không lưu mật khẩu gốc. Chuỗi kết nối dùng *Windows Authentication* nên không chứa mật khẩu SQL.

---

## 10. Giao diện

Giao diện được thiết kế lại theo hướng một website bất động sản thật: gọn, nhiều khoảng trắng, chữ dễ đọc.

| Thành phần | Quy ước |
|---|---|
| Màu | Navy `#1F3B66` cho header, nút chính, liên kết, giá tiền. Vàng `#F2B544` **chỉ** cho nút hành động quan trọng (Tìm nhà, Gửi yêu cầu). Còn lại là trắng và thang xám trung tính. Màu đỏ chỉ dùng cho thông báo lỗi và nút xóa. |
| Chữ | Be Vietnam Pro, chữ thường 16px, giãn dòng 1.6; tiêu đề đậm 600–700, cỡ 18–28px. |
| Khoảng cách | Bội số 8px; nội dung rộng tối đa 1200px. |
| Bo góc, viền | 8px cho thẻ, 6px cho nút và ô nhập; viền xám 1px thay cho bóng đổ, chỉ có bóng rất nhẹ khi rê chuột vào thẻ. Không gradient, không hiệu ứng kính mờ, không phóng to khi rê chuột. |
| Icon | Chỉ ở chỗ giúp nhận biết: tìm kiếm, diện tích, phòng ngủ, vị trí. |
| Trợ năng | Tương phản chữ đạt WCAG AA, viền focus navy 2px khi dùng bàn phím, liên kết "Bỏ qua đến nội dung chính", mọi ảnh có `alt`. |

File CSS: `Content/theme.css` (biến màu, font, tùy biến Bootstrap – dùng chung), `Content/site.css` (trang khách),
`Content/admin.css` (trang quản trị). Muốn đổi màu chủ đạo chỉ cần sửa các biến `--rh-*` ở đầu `theme.css`.

## 11. Ảnh nhà

Project đã có sẵn **17 ảnh thật** lấy từ **Pexels** (miễn phí bản quyền), đã cắt về tỉ lệ 4:3 và nén dưới 200KB:
ảnh đầu trang chủ, 11 ảnh đại diện nhà mẫu và 5 ảnh khác cho thư viện ảnh của nhà 1, 7, 10.
Muốn đổi ảnh khác, chỉ cần **chép đè** file cùng tên (không phải sửa code hay database):

| File | Dùng cho | Nội dung ảnh |
|---|---|---|
| `Content/images/hero.jpg` | Ảnh lớn đầu trang chủ | Toàn cảnh TP.HCM nhìn từ trên cao, sông Sài Gòn (1920×640) |
| `Content/images/houses/mau-01.jpg` | Nhà 1 + ảnh mục "Nhà nguyên căn" ở trang chủ | Dãy nhà phố cũ tường vàng |
| `Content/images/houses/mau-02.jpg` | Nhà 2 | Đầu hẻm khu dân cư, nhà phố nhiều tầng |
| `Content/images/houses/mau-03.jpg` | Nhà 3 | Nhà trong hẻm nhỏ |
| `Content/images/houses/mau-04.jpg` | Nhà 4 + ảnh mục "Phòng trọ" | Phòng ngủ nhỏ, giường đôi |
| `Content/images/houses/mau-05.jpg` | Nhà 5 | Phòng ngủ đơn giản, tường sáng |
| `Content/images/houses/mau-07.jpg` | Nhà 7 + ảnh mục "Căn hộ chung cư" | Phòng khách căn hộ, sofa nâu, cửa kính nhìn ra phố |
| `Content/images/houses/mau-08.jpg` | Nhà 8 | Phòng khách rộng, sofa góc trắng |
| `Content/images/houses/mau-09.jpg` | Nhà 9 | Phòng khách sofa xanh |
| `Content/images/houses/mau-10.jpg` | Nhà 10 + ảnh mục "Căn hộ mini" | Studio: giường, vách gỗ, bếp |
| `Content/images/houses/mau-11.jpg` | Nhà 11 | Căn hộ mini có quầy bếp, cửa kính lớn |
| `Content/images/houses/mau-12.jpg` | Nhà 12 | Căn hộ mini: phòng khách liền bếp |
| `Content/images/houses/mau-01-2.jpg`, `mau-01-3.jpg` | Thư viện ảnh nhà 1 | Phòng khách liền bếp; phòng ngủ |
| `Content/images/houses/mau-07-2.jpg`, `mau-07-3.jpg` | Thư viện ảnh nhà 7 | Bếp và bàn ăn; phòng ngủ |
| `Content/images/houses/mau-10-2.jpg` | Thư viện ảnh nhà 10 | Studio nhìn từ góc khác |

Nhà số 6 cố ý để trống ảnh để minh họa ảnh "Chưa có ảnh" (`no-image.svg`).

Khi tự thay ảnh: ảnh ngang tỉ lệ khoảng 4:3 (khoảng 1200×900), định dạng `.jpg`, **dưới 200KB** (nén bằng https://squoosh.app,
chất lượng 70–75). Nguồn ảnh miễn phí bản quyền: **Unsplash** (https://unsplash.com/license) hoặc **Pexels** (https://www.pexels.com/license/).

**Nguồn ảnh đang dùng** – tất cả theo [Giấy phép Pexels](https://www.pexels.com/license/): được dùng miễn phí, được chỉnh sửa
(cắt, nén), không bắt buộc ghi tên tác giả. Tên tác giả và ảnh gốc xem ở trang ảnh; cột "Tác giả" ghi những tên đã biết.

| File | Tác giả | Nguồn (trang ảnh trên Pexels) |
|---|---|---|
| hero.jpg | – | https://www.pexels.com/photo/aerial-view-of-ho-chi-minh-city-vietnam-6877732/ |
| mau-01.jpg | – | https://www.pexels.com/photo/empty-road-between-houses-7216816/ |
| mau-02.jpg | – | https://www.pexels.com/photo/truck-near-residential-building-in-city-in-vietnam-20393792/ |
| mau-03.jpg | Loriz E | https://www.pexels.com/photo/33575114/ |
| mau-04.jpg | – | https://www.pexels.com/photo/13871317/ |
| mau-05.jpg | Lisa Anna | https://www.pexels.com/photo/interior-of-a-modern-minimalist-bedroom-with-a-single-bed-19836795/ |
| mau-07.jpg | Allen Boguslavsky | https://www.pexels.com/photo/a-fully-furnished-living-room-14505912/ |
| mau-08.jpg | Curtis Adams | https://www.pexels.com/photo/living-room-with-white-sectional-sofa-6510974/ |
| mau-09.jpg | Max Vakhtbovych | https://www.pexels.com/photo/modern-living-room-with-sofa-6438748/ |
| mau-10.jpg | Max Vakhtbovych | https://www.pexels.com/photo/kitchen-and-bedroom-interior-in-modern-house-7045991/ |
| mau-11.jpg | – | https://www.pexels.com/photo/interior-of-miniature-modern-apartment-with-furniture-6447390/ |
| mau-12.jpg | – | https://www.pexels.com/photo/cozy-studio-apartment-design-8082559/ |
| mau-01-2.jpg | – | https://www.pexels.com/photo/6585628/ |
| mau-01-3.jpg | – | https://www.pexels.com/photo/10554480/ |
| mau-07-2.jpg | – | https://www.pexels.com/photo/6969987/ |
| mau-07-3.jpg | – | https://www.pexels.com/photo/6956623/ |
| mau-10-2.jpg | – | https://www.pexels.com/photo/7045996/ |

Font **Be Vietnam Pro** dùng giấy phép SIL Open Font License 1.1 (`Content/fonts/OFL.txt`).
