/* =====================================================================
   ĐỒ ÁN LẬP TRÌNH WEB - WEBSITE QUẢN LÝ DANH SÁCH CÔNG VIỆC CÁ NHÂN (TodoListMVC)
   Script tạo cơ sở dữ liệu TodoListDB + dữ liệu mẫu
   ---------------------------------------------------------------------
   Cách chạy: mở file này bằng SQL Server Management Studio (SSMS),
   kết nối tới .\SQLEXPRESS rồi bấm Execute (F5).
   Script sẽ XÓA database TodoListDB cũ (nếu có) và tạo lại từ đầu.
   ---------------------------------------------------------------------
   Collation Vietnamese_CI_AI: so sánh chuỗi không phân biệt hoa/thường
   và không phân biệt dấu thanh => tìm "bao cao" vẫn ra "Báo cáo".
   ---------------------------------------------------------------------
   Quan hệ: Account (1) - (n) Category (1) - (n) TodoItem (1) - (n) SubTask
   Xóa tài khoản => xóa luôn danh sách, công việc, việc con của tài khoản đó.
   ===================================================================== */

USE master;
GO

IF DB_ID(N'TodoListDB') IS NOT NULL
BEGIN
    ALTER DATABASE TodoListDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TodoListDB;
END
GO

CREATE DATABASE TodoListDB COLLATE Vietnamese_CI_AI;
GO

USE TodoListDB;
GO

/* ---------------------------------------------------------------------
   1. Bảng Account - Tài khoản người dùng
      Password = SHA256(Salt + mật khẩu), lưu dạng hex 64 ký tự.
      Salt: chuỗi ngẫu nhiên 32 ký tự hex, mỗi tài khoản một chuỗi khác nhau.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Account
(
    AccountId   INT            IDENTITY(1,1) NOT NULL,
    Username    NVARCHAR(50)   NOT NULL,
    Password    VARCHAR(64)    NOT NULL,
    Salt        VARCHAR(32)    NOT NULL,
    FullName    NVARCHAR(100)  NOT NULL,
    Email       NVARCHAR(100)  NOT NULL,
    IsAdmin     BIT            NOT NULL CONSTRAINT DF_Account_IsAdmin DEFAULT (0),
    IsLocked    BIT            NOT NULL CONSTRAINT DF_Account_IsLocked DEFAULT (0),
    CreatedDate DATETIME       NOT NULL CONSTRAINT DF_Account_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Account PRIMARY KEY (AccountId),
    CONSTRAINT UQ_Account_Username UNIQUE (Username),
    CONSTRAINT UQ_Account_Email UNIQUE (Email)
);
GO

/* ---------------------------------------------------------------------
   2. Bảng Category - Danh sách công việc (Học tập, Công việc, Cá nhân...)
      Mỗi tài khoản có các danh sách riêng; tên danh sách không trùng trong cùng tài khoản.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Category
(
    CategoryId   INT            IDENTITY(1,1) NOT NULL,
    AccountId    INT            NOT NULL,
    CategoryName NVARCHAR(100)  NOT NULL,
    Color        VARCHAR(7)     NOT NULL CONSTRAINT DF_Category_Color DEFAULT ('#2563EB'),
    CreatedDate  DATETIME       NOT NULL CONSTRAINT DF_Category_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Category PRIMARY KEY (CategoryId),
    CONSTRAINT FK_Category_Account FOREIGN KEY (AccountId)
        REFERENCES dbo.Account (AccountId) ON DELETE CASCADE,
    CONSTRAINT UQ_Category_Account_Name UNIQUE (AccountId, CategoryName),
    CONSTRAINT CK_Category_Color CHECK (Color LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]')
);
GO

/* ---------------------------------------------------------------------
   3. Bảng TodoItem - Công việc
      Status: Chưa làm / Đang làm / Hoàn thành; Priority: Thấp / Trung bình / Cao.
      CompletedDate chỉ có giá trị khi công việc đã hoàn thành.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.TodoItem
(
    TodoId        INT            IDENTITY(1,1) NOT NULL,
    CategoryId    INT            NOT NULL,
    Title         NVARCHAR(200)  NOT NULL,
    Description   NVARCHAR(MAX)  NULL,
    DueDate       DATETIME       NULL,
    Priority      NVARCHAR(20)   NOT NULL CONSTRAINT DF_TodoItem_Priority DEFAULT (N'Trung bình'),
    Status        NVARCHAR(20)   NOT NULL CONSTRAINT DF_TodoItem_Status DEFAULT (N'Chưa làm'),
    CreatedDate   DATETIME       NOT NULL CONSTRAINT DF_TodoItem_CreatedDate DEFAULT (GETDATE()),
    CompletedDate DATETIME       NULL,

    CONSTRAINT PK_TodoItem PRIMARY KEY (TodoId),
    CONSTRAINT FK_TodoItem_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.Category (CategoryId) ON DELETE CASCADE,
    CONSTRAINT CK_TodoItem_Priority CHECK (Priority IN (N'Thấp', N'Trung bình', N'Cao')),
    CONSTRAINT CK_TodoItem_Status CHECK (Status IN (N'Chưa làm', N'Đang làm', N'Hoàn thành')),
    CONSTRAINT CK_TodoItem_CompletedDate CHECK (
        (Status = N'Hoàn thành' AND CompletedDate IS NOT NULL) OR
        (Status <> N'Hoàn thành' AND CompletedDate IS NULL))
);
GO

CREATE NONCLUSTERED INDEX IX_TodoItem_CategoryId ON dbo.TodoItem (CategoryId);
CREATE NONCLUSTERED INDEX IX_TodoItem_DueDate ON dbo.TodoItem (DueDate);
GO

/* ---------------------------------------------------------------------
   4. Bảng SubTask - Việc con (danh sách kiểm tra trong một công việc)
      Xóa công việc => xóa luôn các việc con (ON DELETE CASCADE)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.SubTask
(
    SubTaskId   INT            IDENTITY(1,1) NOT NULL,
    TodoId      INT            NOT NULL,
    Title       NVARCHAR(200)  NOT NULL,
    IsDone      BIT            NOT NULL CONSTRAINT DF_SubTask_IsDone DEFAULT (0),

    CONSTRAINT PK_SubTask PRIMARY KEY (SubTaskId),
    CONSTRAINT FK_SubTask_TodoItem FOREIGN KEY (TodoId)
        REFERENCES dbo.TodoItem (TodoId) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX IX_SubTask_TodoId ON dbo.SubTask (TodoId);
GO

/* =====================================================================
   DỮ LIỆU MẪU (ngày hạn tính theo ngày chạy script để luôn có việc
   quá hạn, việc hôm nay và việc sắp tới)
   ===================================================================== */

/* ---- Tài khoản: tất cả mật khẩu là 123456 (lưu dạng SHA256 + salt) ----
   admin : quản trị viên
   demo  : người dùng có nhiều dữ liệu mẫu
   lan   : người dùng đang bị khóa (để thử chức năng khóa / mở khóa) */
SET IDENTITY_INSERT dbo.Account ON;
INSERT INTO dbo.Account (AccountId, Username, Password, Salt, FullName, Email, IsAdmin, IsLocked, CreatedDate) VALUES
(1, N'admin', '121b0b3499bec1b1dfc7f0a727b7209dcf36e6d496cec0f19c54c8a32d781b6e', '581A8160C6ABA09CA866148958D1FFB1',
    N'Quản trị viên', N'admin@todolist.vn', 1, 0, DATEADD(DAY, -60, GETDATE())),
(2, N'demo', '96daed2d27b33bcddfb6a8e017cbea953024b29277233c2b0f20f502e25a7bd4', '465CC7CA6904DC7880FF14406A039BD8',
    N'Nguyễn Minh Anh', N'minhanh@example.com', 0, 0, DATEADD(DAY, -30, GETDATE())),
(3, N'lan', '2b0f652cf27c8f4086f45ad1e3a5c83f670a6f9920efdf1364e889326d962191', '9E3F98088A846BB0B468DE782E089229',
    N'Trần Thị Lan', N'lan.tran@example.com', 0, 1, DATEADD(DAY, -3, GETDATE()));
SET IDENTITY_INSERT dbo.Account OFF;
GO

/* ---- Danh sách công việc ---- */
SET IDENTITY_INSERT dbo.Category ON;
INSERT INTO dbo.Category (CategoryId, AccountId, CategoryName, Color, CreatedDate) VALUES
(1, 2, N'Học tập',   '#2563EB', DATEADD(DAY, -30, GETDATE())),
(2, 2, N'Công việc', '#7C3AED', DATEADD(DAY, -30, GETDATE())),
(3, 2, N'Cá nhân',   '#16A34A', DATEADD(DAY, -29, GETDATE())),
(4, 2, N'Mua sắm',   '#D97706', DATEADD(DAY, -20, GETDATE())),
(5, 1, N'Việc chung', '#475569', DATEADD(DAY, -60, GETDATE())),
(6, 3, N'Việc chung', '#475569', DATEADD(DAY, -3, GETDATE())),
(7, 3, N'Gia đình',  '#DB2777', DATEADD(DAY, -3, GETDATE()));
SET IDENTITY_INSERT dbo.Category OFF;
GO

/* ---- Công việc ----
   Ngày hạn dạng: DATEADD(HOUR, giờ, <đầu ngày cách hôm nay n ngày>) */
SET IDENTITY_INSERT dbo.TodoItem ON;
INSERT INTO dbo.TodoItem (TodoId, CategoryId, Title, Description, DueDate, Priority, Status, CreatedDate, CompletedDate) VALUES
-- Học tập
(1, 1, N'Ôn tập chương 3 môn Lập trình web',
    N'Ôn lại mô hình MVC, Entity Framework và cách viết Controller.
Làm lại ví dụ CRUD trên lớp để chuẩn bị kiểm tra giữa kỳ.',
    DATEADD(HOUR, 21, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Cao', N'Đang làm', DATEADD(DAY, -4, GETDATE()), NULL),
(2, 1, N'Nộp báo cáo đồ án Lập trình web',
    N'Nộp bản in và file PDF cho giảng viên. Kiểm tra lại mục lục, hình chụp chương 3.',
    DATEADD(MINUTE, 1439, CAST(CAST(DATEADD(DAY, 3, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -10, GETDATE()), NULL),
(3, 1, N'Học từ vựng tiếng Anh Unit 5',
    N'30 từ mới, làm bài tập trang 42–43.',
    DATEADD(HOUR, 20, CAST(CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -5, GETDATE()), NULL),
(4, 1, N'Đăng ký học phần học kỳ 2',
    NULL,
    DATEADD(HOUR, 17, CAST(CAST(DATEADD(DAY, -5, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Hoàn thành', DATEADD(DAY, -12, GETDATE()), DATEADD(DAY, -6, GETDATE())),
-- Công việc
(5, 2, N'Gửi báo cáo tuần cho trưởng nhóm',
    N'Tổng hợp các việc đã làm trong tuần, khó khăn và kế hoạch tuần sau.',
    DATEADD(HOUR, 17, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -2, GETDATE()), NULL),
(6, 2, N'Chuẩn bị slide họp dự án',
    N'Slide khoảng 10 trang: tiến độ, demo, rủi ro.',
    DATEADD(HOUR, 9, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Đang làm', DATEADD(DAY, -3, GETDATE()), NULL),
(7, 2, N'Cập nhật CV và hồ sơ LinkedIn',
    NULL,
    DATEADD(HOUR, 22, CAST(CAST(DATEADD(DAY, 7, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Chưa làm', DATEADD(DAY, -8, GETDATE()), NULL),
(8, 2, N'Trả lời email khách hàng về tiến độ',
    NULL,
    DATEADD(HOUR, 10, CAST(CAST(DATEADD(DAY, -2, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Hoàn thành', DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -2, GETDATE())),
-- Cá nhân
(9, 3, N'Tập thể dục 30 phút',
    N'Chạy bộ quanh công viên hoặc tập ở nhà.',
    DATEADD(MINUTE, 390, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Trung bình', N'Hoàn thành', DATEADD(DAY, -1, GETDATE()), DATEADD(HOUR, -3, GETDATE())),
(10, 3, N'Đóng tiền điện tháng này',
    N'Thanh toán qua ứng dụng ngân hàng, lưu lại biên lai.',
    DATEADD(HOUR, 18, CAST(CAST(DATEADD(DAY, -3, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Chưa làm', DATEADD(DAY, -9, GETDATE()), NULL),
(11, 3, N'Gọi điện về cho gia đình',
    NULL,
    DATEADD(HOUR, 20, CAST(CAST(DATEADD(DAY, 2, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
(12, 3, N'Đặt lịch khám răng định kỳ',
    N'Chưa chốt ngày, gọi phòng khám hỏi lịch trống.',
    NULL, N'Thấp', N'Chưa làm', DATEADD(DAY, -6, GETDATE()), NULL),
-- Mua sắm
(13, 4, N'Mua quà sinh nhật cho Hoa',
    N'Ngân sách khoảng 300.000 đ.',
    DATEADD(HOUR, 19, CAST(CAST(DATEADD(DAY, 5, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -2, GETDATE()), NULL),
(14, 4, N'Mua đồ dùng học tập',
    NULL,
    DATEADD(HOUR, 16, CAST(CAST(DATEADD(DAY, -8, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Hoàn thành', DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -9, GETDATE())),
(15, 4, N'Đi chợ cuối tuần',
    NULL,
    DATEADD(HOUR, 8, CAST(CAST(DATEADD(DAY, 4, GETDATE()) AS DATE) AS DATETIME)), N'Thấp', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
-- Tài khoản admin
(16, 5, N'Kiểm tra các tài khoản mới đăng ký',
    NULL,
    DATEADD(HOUR, 16, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL),
(17, 5, N'Sao lưu cơ sở dữ liệu TodoListDB',
    NULL,
    DATEADD(HOUR, 22, CAST(CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Hoàn thành', DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -1, GETDATE())),
-- Tài khoản lan (đang bị khóa)
(18, 6, N'Hoàn thành bài tập nhóm',
    NULL,
    DATEADD(HOUR, 21, CAST(CAST(DATEADD(DAY, 2, GETDATE()) AS DATE) AS DATETIME)), N'Cao', N'Đang làm', DATEADD(DAY, -2, GETDATE()), NULL),
(19, 7, N'Đón em ở trường',
    NULL,
    DATEADD(HOUR, 17, CAST(CAST(GETDATE() AS DATE) AS DATETIME)), N'Trung bình', N'Chưa làm', DATEADD(DAY, -1, GETDATE()), NULL);
SET IDENTITY_INSERT dbo.TodoItem OFF;
GO

/* ---- Việc con ---- */
INSERT INTO dbo.SubTask (TodoId, Title, IsDone) VALUES
(1, N'Đọc lại slide bài giảng', 1),
(1, N'Làm bài tập về Controller và View', 1),
(1, N'Ôn Entity Framework', 0),
(1, N'Tự làm lại ví dụ CRUD', 0),
(2, N'Chụp hình chương 3', 0),
(2, N'Viết chương 4 – Kết luận', 0),
(2, N'In và đóng quyển', 0),
(6, N'Tổng hợp tiến độ các thành viên', 1),
(6, N'Quay video demo', 0),
(6, N'Liệt kê rủi ro và hướng xử lý', 0),
(13, N'Chọn quà', 0),
(13, N'Gói quà và viết thiệp', 0),
(15, N'Rau xanh', 0),
(15, N'Thịt, cá', 0),
(15, N'Trứng, sữa', 0),
(18, N'Phân công phần việc', 1),
(18, N'Ghép báo cáo', 0);
GO

/* ---- Kiểm tra nhanh ---- */
SELECT N'Account' AS [Bảng], COUNT(*) AS [Số dòng] FROM dbo.Account
UNION ALL SELECT N'Category', COUNT(*) FROM dbo.Category
UNION ALL SELECT N'TodoItem', COUNT(*) FROM dbo.TodoItem
UNION ALL SELECT N'SubTask', COUNT(*) FROM dbo.SubTask;
GO
