using System;
using System.Collections.Generic;
using System.Linq;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Helpers
{
    public static class QueryExtensions
    {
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
