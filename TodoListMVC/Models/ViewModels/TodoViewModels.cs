using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    /// <summary>
    /// Dữ liệu cho trang danh sách công việc (Todo/Index): lọc theo danh sách, tab, từ khóa, mức ưu tiên, ngày.
    /// </summary>
    public class TodoListViewModel
    {
        // Danh sách đang xem; null = tất cả danh sách
        public Category CurrentCategory { get; set; }

        public string View { get; set; }
        public string Keyword { get; set; }
        public string Priority { get; set; }
        public string Sort { get; set; }

        // Lọc theo một ngày cụ thể (mở từ trang Lịch)
        public DateTime? Date { get; set; }

        public PagedList<TodoItem> Todos { get; set; }

        // Số công việc của từng tab (theo danh sách và bộ lọc đang chọn)
        public Dictionary<string, int> ViewCounts { get; set; }

        // Các danh sách của người dùng (ô chọn khi thêm nhanh)
        public List<Category> Categories { get; set; }

        public QuickAddModel QuickAdd { get; set; }

        public int? CurrentCategoryId
        {
            get { return CurrentCategory != null ? (int?)CurrentCategory.CategoryId : null; }
        }

        public string PageTitle
        {
            get
            {
                if (Date.HasValue)
                {
                    return "Công việc ngày " + DisplayHelper.FormatDate(Date.Value);
                }
                return CurrentCategory != null ? CurrentCategory.CategoryName : "Tất cả công việc";
            }
        }

        public bool HasFilter
        {
            get { return !string.IsNullOrEmpty(Keyword) || !string.IsNullOrEmpty(Priority) || Date.HasValue; }
        }

        public int CountOf(string view)
        {
            int count;
            return ViewCounts != null && ViewCounts.TryGetValue(view, out count) ? count : 0;
        }
    }

    /// <summary>
    /// Ô "Thêm nhanh công việc" ở đầu trang danh sách: chỉ cần tên, chọn thêm danh sách và ngày hạn.
    /// </summary>
    public class QuickAddModel
    {
        [Required(ErrorMessage = "Nhập tên công việc")]
        [StringLength(200, ErrorMessage = "Tên công việc tối đa 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Chọn danh sách")]
        [Display(Name = "Danh sách")]
        public int? CategoryId { get; set; }

        [Display(Name = "Hạn")]
        public DateTime? DueDate { get; set; }

        public string ReturnUrl { get; set; }
    }

    /// <summary>
    /// Form thêm / sửa công việc. Hạn gồm ngày + giờ (không chọn giờ = cả ngày, lưu 23:59).
    /// Dùng ViewModel riêng để kiểm tra dữ liệu và tránh overposting (CreatedDate, CompletedDate do server gán).
    /// </summary>
    public class TodoFormViewModel
    {
        public int TodoId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên công việc")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên công việc từ 2 đến 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh sách")]
        [Display(Name = "Danh sách")]
        public int? CategoryId { get; set; }

        [StringLength(4000, ErrorMessage = "Ghi chú tối đa 4000 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Ghi chú")]
        public string Description { get; set; }

        [Display(Name = "Ngày hạn")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Giờ")]
        public TimeSpan? DueTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn mức ưu tiên")]
        [Display(Name = "Mức ưu tiên")]
        public string Priority { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        public bool IsEdit
        {
            get { return TodoId > 0; }
        }

        /// <summary>Ghép ngày + giờ thành hạn hoàn thành; không chọn giờ thì là cả ngày (23:59)</summary>
        public DateTime? CombinedDueDate
        {
            get
            {
                if (!DueDate.HasValue)
                {
                    return null;
                }
                TimeSpan time = DueTime ?? new TimeSpan(23, 59, 0);
                return DueDate.Value.Date.Add(time);
            }
        }

        /// <summary>Tạo form từ entity (khi mở trang sửa)</summary>
        public static TodoFormViewModel FromEntity(TodoItem todo)
        {
            var model = new TodoFormViewModel
            {
                TodoId = todo.TodoId,
                Title = todo.Title,
                CategoryId = todo.CategoryId,
                Description = todo.Description,
                Priority = todo.Priority,
                Status = todo.Status
            };
            if (todo.DueDate.HasValue)
            {
                model.DueDate = todo.DueDate.Value.Date;
                if (!DisplayHelper.IsAllDay(todo.DueDate.Value))
                {
                    model.DueTime = todo.DueDate.Value.TimeOfDay;
                }
            }
            return model;
        }

        /// <summary>Chép dữ liệu đã kiểm tra từ form vào entity; tự cập nhật ngày hoàn thành</summary>
        public void ApplyTo(TodoItem todo)
        {
            todo.Title = Title.Trim();
            todo.CategoryId = CategoryId.GetValueOrDefault();
            todo.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
            todo.DueDate = CombinedDueDate;
            todo.Priority = Priority;
            TodoStatusChanger.SetStatus(todo, Status);
        }
    }

    /// <summary>
    /// Trang chi tiết công việc: thông tin công việc + danh sách việc con + form thêm việc con.
    /// </summary>
    public class TodoDetailsViewModel
    {
        public TodoItem Todo { get; set; }
        public List<SubTask> SubTasks { get; set; }
        public SubTaskFormModel NewSubTask { get; set; }

        public int SubTasksDone { get; set; }

        public int Percent
        {
            get { return DisplayHelper.Percent(SubTasksDone, SubTasks != null ? SubTasks.Count : 0); }
        }
    }

    /// <summary>
    /// Form thêm việc con ngay trong trang chi tiết công việc.
    /// </summary>
    public class SubTaskFormModel
    {
        public int TodoId { get; set; }

        [Required(ErrorMessage = "Nhập tên việc con")]
        [StringLength(200, ErrorMessage = "Tên việc con tối đa 200 ký tự")]
        [Display(Name = "Việc con mới")]
        public string Title { get; set; }
    }

    /// <summary>
    /// Đổi trạng thái công việc và cập nhật ngày hoàn thành cho khớp ràng buộc CK_TodoItem_CompletedDate.
    /// </summary>
    public static class TodoStatusChanger
    {
        public static void SetStatus(TodoItem todo, string status)
        {
            if (status == TodoStatus.Done)
            {
                if (todo.Status != TodoStatus.Done || !todo.CompletedDate.HasValue)
                {
                    todo.CompletedDate = DateTime.Now;
                }
            }
            else
            {
                todo.CompletedDate = null;
            }
            todo.Status = status;
        }
    }

    /// <summary>
    /// Trang Lịch: các ô ngày của một tháng (bắt đầu từ thứ 2), mỗi ô kèm công việc có hạn vào ngày đó.
    /// </summary>
    public class CalendarViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<CalendarDay> Days { get; set; }
        public int TotalInMonth { get; set; }

        public DateTime FirstOfMonth
        {
            get { return new DateTime(Year, Month, 1); }
        }

        public DateTime PreviousMonth
        {
            get { return FirstOfMonth.AddMonths(-1); }
        }

        public DateTime NextMonth
        {
            get { return FirstOfMonth.AddMonths(1); }
        }

        public string Title
        {
            get { return "Tháng " + Month + "/" + Year; }
        }
    }

    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public bool InMonth { get; set; }
        public bool IsToday { get; set; }
        public List<TodoItem> Todos { get; set; }
    }
}
