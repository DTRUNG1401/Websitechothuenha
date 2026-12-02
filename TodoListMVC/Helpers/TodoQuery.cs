using System;
using System.Linq;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    /// <summary>
    /// Các "chế độ xem" (tab) của danh sách công việc. Giá trị nằm trên URL: /Todo?view=hom-nay
    /// </summary>
    public static class TodoViews
    {
        public const string All = "tat-ca";
        public const string Open = "chua-xong";
        public const string Today = "hom-nay";
        public const string Upcoming = "sap-toi";
        public const string Overdue = "qua-han";
        public const string Done = "da-xong";

        public static readonly string[][] Tabs =
        {
            new[] { All, "Tất cả" },
            new[] { Open, "Chưa xong" },
            new[] { Today, "Hôm nay" },
            new[] { Upcoming, "7 ngày tới" },
            new[] { Overdue, "Quá hạn" },
            new[] { Done, "Đã xong" }
        };

        public static string Normalize(string view)
        {
            foreach (var tab in Tabs)
            {
                if (tab[0] == view)
                {
                    return view;
                }
            }
            return All;
        }

        public static string TitleOf(string view)
        {
            foreach (var tab in Tabs)
            {
                if (tab[0] == view)
                {
                    return tab[1];
                }
            }
            return "Tất cả";
        }
    }

    /// <summary>
    /// Cách sắp xếp danh sách công việc. Giá trị nằm trên URL: /Todo?sort=uu-tien
    /// </summary>
    public static class TodoSorts
    {
        public const string DueDate = "han";
        public const string Priority = "uu-tien";
        public const string Newest = "moi-tao";
        public const string Title = "ten";

        public static readonly string[][] All =
        {
            new[] { DueDate, "Hạn gần nhất" },
            new[] { Priority, "Ưu tiên cao trước" },
            new[] { Newest, "Mới tạo trước" },
            new[] { Title, "Tên A – Z" }
        };
    }

    /// <summary>
    /// Lọc và sắp xếp công việc bằng LINQ to Entities (EF dịch sang SQL có tham số, không ghép chuỗi SQL).
    /// </summary>
    public static class TodoQuery
    {
        /// <summary>Lọc theo tab: tất cả, chưa xong, hôm nay, 7 ngày tới, quá hạn, đã xong</summary>
        public static IQueryable<TodoItem> ApplyView(this IQueryable<TodoItem> todos, string view, DateTime now)
        {
            DateTime today = now.Date;
            DateTime tomorrow = today.AddDays(1);
            DateTime weekEnd = today.AddDays(8);
            switch (view)
            {
                case TodoViews.Open:
                    return todos.Where(t => t.Status != TodoStatus.Done);
                case TodoViews.Today:
                    return todos.Where(t => t.DueDate >= today && t.DueDate < tomorrow);
                case TodoViews.Upcoming:
                    return todos.Where(t => t.Status != TodoStatus.Done && t.DueDate >= tomorrow && t.DueDate < weekEnd);
                case TodoViews.Overdue:
                    return todos.Where(t => t.Status != TodoStatus.Done && t.DueDate < now);
                case TodoViews.Done:
                    return todos.Where(t => t.Status == TodoStatus.Done);
                default:
                    return todos;
            }
        }

        /// <summary>Tìm theo từ khóa trong tên và ghi chú (collation Vietnamese_CI_AI: không phân biệt dấu)</summary>
        public static IQueryable<TodoItem> ApplyKeyword(this IQueryable<TodoItem> todos, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return todos;
            }
            string kw = keyword.Trim();
            return todos.Where(t => t.Title.Contains(kw) || t.Description.Contains(kw));
        }

        public static IOrderedQueryable<TodoItem> ApplySort(this IQueryable<TodoItem> todos, string sort)
        {
            switch (sort)
            {
                case TodoSorts.Priority:
                    return todos
                        .OrderBy(t => t.Status == TodoStatus.Done ? 1 : 0)
                        .ThenBy(t => t.Priority == TodoPriority.High ? 0 : t.Priority == TodoPriority.Medium ? 1 : 2)
                        .ThenBy(t => t.DueDate == null ? 1 : 0)
                        .ThenBy(t => t.DueDate)
                        .ThenByDescending(t => t.TodoId);
                case TodoSorts.Newest:
                    return todos.OrderByDescending(t => t.CreatedDate).ThenByDescending(t => t.TodoId);
                case TodoSorts.Title:
                    return todos.OrderBy(t => t.Title).ThenBy(t => t.TodoId);
                default:
                    // Việc chưa xong lên trước, rồi theo hạn gần nhất; việc không có hạn xếp cuối
                    return todos
                        .OrderBy(t => t.Status == TodoStatus.Done ? 1 : 0)
                        .ThenBy(t => t.DueDate == null ? 1 : 0)
                        .ThenBy(t => t.DueDate)
                        .ThenByDescending(t => t.TodoId);
            }
        }
    }
}
