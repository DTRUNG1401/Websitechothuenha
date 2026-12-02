namespace TodoListMVC.Models
{
    /// <summary>
    /// Giá trị hợp lệ của cột TodoItem.Status (khớp CHECK constraint CK_TodoItem_Status)
    /// </summary>
    public static class TodoStatus
    {
        public const string NotStarted = "Chưa làm";
        public const string InProgress = "Đang làm";
        public const string Done = "Hoàn thành";

        public static readonly string[] All = { NotStarted, InProgress, Done };
    }

    /// <summary>
    /// Giá trị hợp lệ của cột TodoItem.Priority (khớp CHECK constraint CK_TodoItem_Priority)
    /// </summary>
    public static class TodoPriority
    {
        public const string Low = "Thấp";
        public const string Medium = "Trung bình";
        public const string High = "Cao";

        // Thứ tự từ cao xuống thấp (dùng cho ô chọn)
        public static readonly string[] All = { High, Medium, Low };
    }

    /// <summary>
    /// Bảng màu cho danh sách công việc (đủ tương phản với chữ trắng và nền trắng)
    /// </summary>
    public static class CategoryColors
    {
        public static readonly string[][] All =
        {
            new[] { "#2563EB", "Xanh dương" },
            new[] { "#7C3AED", "Tím" },
            new[] { "#16A34A", "Xanh lá" },
            new[] { "#D97706", "Cam" },
            new[] { "#DB2777", "Hồng" },
            new[] { "#0891B2", "Xanh ngọc" },
            new[] { "#DC2626", "Đỏ" },
            new[] { "#475569", "Xám" }
        };

        public const string Default = "#2563EB";

        public static bool IsValid(string color)
        {
            foreach (var c in All)
            {
                if (c[0] == color)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
