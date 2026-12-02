using System;
using System.Collections.Generic;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    /// <summary>
    /// Dữ liệu cho trang Tổng quan của quản trị viên (chỉ số liệu, không xem nội dung công việc của người dùng).
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int TotalAccounts { get; set; }
        public int AdminAccounts { get; set; }
        public int LockedAccounts { get; set; }
        public int NewAccounts7Days { get; set; }
        public int TotalTodos { get; set; }
        public int DoneTodos { get; set; }
        public int OverdueTodos { get; set; }
        public List<Account> NewestAccounts { get; set; }

        // Số công việc được tạo / hoàn thành trong 7 ngày gần nhất
        public List<DailyActivity> Activity { get; set; }

        public int DonePercent
        {
            get { return DisplayHelper.Percent(DoneTodos, TotalTodos); }
        }
    }

    public class DailyActivity
    {
        public DateTime Date { get; set; }
        public int Created { get; set; }
        public int Completed { get; set; }
    }

    /// <summary>
    /// Một dòng trong bảng tài khoản (kèm số danh sách, số công việc).
    /// </summary>
    public class AccountRow
    {
        public int AccountId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CategoryCount { get; set; }
        public int TodoCount { get; set; }
        public int DoneCount { get; set; }
    }

    /// <summary>
    /// Danh sách tài khoản trong trang quản trị (tìm kiếm, lọc, phân trang).
    /// </summary>
    public class AdminAccountListViewModel
    {
        public PagedList<AccountRow> Accounts { get; set; }
        public string Keyword { get; set; }

        // "" = tất cả, "khoa" = đang bị khóa, "quan-tri" = quản trị viên
        public string Filter { get; set; }
        public int TotalCount { get; set; }
        public int LockedCount { get; set; }
        public int AdminCount { get; set; }
    }
}
