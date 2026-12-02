using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    /// <summary>
    /// Danh sách công việc kèm số liệu (dùng ở trang Danh sách, menu bên trái và Tổng quan).
    /// </summary>
    public class CategorySummary
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Color { get; set; }
        public int Total { get; set; }
        public int Done { get; set; }
        public int Overdue { get; set; }

        public int Open
        {
            get { return Total - Done; }
        }

        public int Percent
        {
            get { return DisplayHelper.Percent(Done, Total); }
        }
    }

    /// <summary>
    /// Form thêm / sửa danh sách (không nhận AccountId từ form để tránh overposting).
    /// </summary>
    public class CategoryFormViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh sách")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên danh sách từ 2 đến 100 ký tự")]
        [Display(Name = "Tên danh sách")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn màu")]
        [Display(Name = "Màu")]
        public string Color { get; set; }

        public bool IsEdit
        {
            get { return CategoryId > 0; }
        }
    }

    /// <summary>
    /// Trang xác nhận xóa danh sách: chọn chuyển công việc sang danh sách khác hoặc xóa luôn.
    /// </summary>
    public class CategoryDeleteViewModel
    {
        public Category Category { get; set; }
        public int TodoCount { get; set; }
        public int CategoryCount { get; set; }
        public IEnumerable<SelectListItem> OtherCategories { get; set; }

        // "move" = chuyển công việc sang danh sách khác, "delete" = xóa luôn công việc
        public string Option { get; set; }
        public int? MoveToCategoryId { get; set; }

        // Phải còn ít nhất một danh sách
        public bool CanDelete
        {
            get { return CategoryCount > 1; }
        }
    }

    /// <summary>
    /// Dữ liệu cho trang Tổng quan của người dùng.
    /// </summary>
    public class DashboardViewModel
    {
        public string FullName { get; set; }
        public int Total { get; set; }
        public int Done { get; set; }
        public int InProgress { get; set; }
        public int NotStarted { get; set; }
        public int OverdueCount { get; set; }
        public int DueTodayCount { get; set; }
        public int DoneThisWeek { get; set; }

        public List<TodoItem> Overdue { get; set; }
        public List<TodoItem> Today { get; set; }
        public List<TodoItem> Upcoming { get; set; }
        public List<TodoItem> RecentlyDone { get; set; }
        public List<CategorySummary> Categories { get; set; }

        public int Percent
        {
            get { return DisplayHelper.Percent(Done, Total); }
        }
    }

    /// <summary>
    /// Menu bên trái của trang người dùng.
    /// </summary>
    public class SidebarViewModel
    {
        public string Active { get; set; }
        public List<CategorySummary> Categories { get; set; }
        public int TodayCount { get; set; }
        public int OverdueCount { get; set; }
        public bool IsAdmin { get; set; }
    }
}
