using System;
using System.Collections.Generic;
using System.Linq;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Helpers
{
    /// <summary>
    /// Các truy vấn EF dùng chung giữa nhiều controller.
    /// </summary>
    public static class QueryExtensions
    {
        /// <summary>
        /// Danh sách công việc của một tài khoản kèm tổng số việc, số việc đã xong, số việc quá hạn (1 câu SQL).
        /// </summary>
        public static List<CategorySummary> GetCategorySummaries(this TodoListDBContext db, int accountId)
        {
            DateTime now = DateTime.Now;
            return db.Categories
                .Where(c => c.AccountId == accountId)
                .OrderBy(c => c.CategoryId)
                .Select(c => new CategorySummary
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Color = c.Color,
                    Total = c.TodoItems.Count(),
                    Done = c.TodoItems.Count(t => t.Status == TodoStatus.Done),
                    Overdue = c.TodoItems.Count(t => t.Status != TodoStatus.Done && t.DueDate < now)
                })
                .ToList();
        }
    }
}
