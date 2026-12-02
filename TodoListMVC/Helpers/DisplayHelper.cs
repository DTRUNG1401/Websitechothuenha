using System;
using System.Globalization;
using TodoListMVC.Models;

namespace TodoListMVC.Helpers
{
    /// <summary>
    /// Các hàm định dạng hiển thị dùng chung trong View.
    /// Quy ước: hạn lúc 23:59 được hiểu là "cả ngày" nên chỉ hiện ngày, không hiện giờ.
    /// </summary>
    public static class DisplayHelper
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] DayNames = { "Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7" };

        public static bool IsAllDay(DateTime date)
        {
            return date.Hour == 23 && date.Minute == 59;
        }

        public static string DayName(DateTime date)
        {
            return DayNames[(int)date.DayOfWeek];
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd/MM/yyyy", Inv);
        }

        public static string FormatDateTime(DateTime date)
        {
            return date.ToString("HH:mm - dd/MM/yyyy", Inv);
        }

        /// <summary>Hạn ngắn gọn: "Hôm nay 17:00", "Ngày mai", "Thứ 6", "05/12"</summary>
        public static string FormatDue(DateTime? due)
        {
            if (!due.HasValue)
            {
                return "Không có hạn";
            }

            DateTime d = due.Value;
            int days = (d.Date - DateTime.Today).Days;
            string day;
            if (days == 0)
            {
                day = "Hôm nay";
            }
            else if (days == 1)
            {
                day = "Ngày mai";
            }
            else if (days == -1)
            {
                day = "Hôm qua";
            }
            else if (days > 1 && days < 7)
            {
                day = DayName(d);
            }
            else
            {
                day = d.ToString(d.Year == DateTime.Today.Year ? "dd/MM" : "dd/MM/yyyy", Inv);
            }
            return IsAllDay(d) ? day : day + " " + d.ToString("HH:mm", Inv);
        }

        /// <summary>Hạn đầy đủ: "17:00, Thứ 6 05/12/2026" hoặc "Cả ngày, Thứ 6 05/12/2026"</summary>
        public static string FormatDueLong(DateTime? due)
        {
            if (!due.HasValue)
            {
                return "Không có hạn";
            }
            DateTime d = due.Value;
            return (IsAllDay(d) ? "Cả ngày" : d.ToString("HH:mm", Inv)) + ", " + DayName(d) + " " + FormatDate(d);
        }

        /// <summary>Thời gian tương đối: "5 phút trước", "2 ngày trước"...</summary>
        public static string TimeAgo(DateTime date)
        {
            TimeSpan span = DateTime.Now - date;
            if (span.TotalMinutes < 1)
            {
                return "Vừa xong";
            }
            if (span.TotalHours < 1)
            {
                return (int)span.TotalMinutes + " phút trước";
            }
            if (span.TotalDays < 1)
            {
                return (int)span.TotalHours + " giờ trước";
            }
            if (span.TotalDays < 30)
            {
                return (int)span.TotalDays + " ngày trước";
            }
            return FormatDate(date);
        }

        /// <summary>Lời chào theo giờ trong ngày</summary>
        public static string Greeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 11)
            {
                return "Chào buổi sáng";
            }
            if (hour < 13)
            {
                return "Chào buổi trưa";
            }
            if (hour < 18)
            {
                return "Chào buổi chiều";
            }
            return "Chào buổi tối";
        }

        public static int Percent(int part, int total)
        {
            return total <= 0 ? 0 : (int)Math.Round(part * 100.0 / total);
        }

        /// <summary>Class CSS của nhãn mức ưu tiên</summary>
        public static string PriorityCss(string priority)
        {
            switch (priority)
            {
                case TodoPriority.High:
                    return "prio-high";
                case TodoPriority.Medium:
                    return "prio-medium";
                default:
                    return "prio-low";
            }
        }

        /// <summary>Class CSS của nhãn trạng thái</summary>
        public static string StatusCss(string status)
        {
            switch (status)
            {
                case TodoStatus.Done:
                    return "status-done";
                case TodoStatus.InProgress:
                    return "status-doing";
                default:
                    return "status-todo";
            }
        }
    }
}
