using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TodoListMVC.Helpers;
using TodoListMVC.Models;
using TodoListMVC.Models.ViewModels;

namespace TodoListMVC.Controllers
{
    public class DashboardController : AppController
    {
        // GET: /Dashboard - Tổng quan công việc của người đang đăng nhập
        public ActionResult Index()
        {
            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            DateTime tomorrow = today.AddDays(1);
            DateTime weekEnd = today.AddDays(8);
            // Đầu tuần (thứ 2)
            DateTime weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

            IQueryable<TodoItem> todos = MyTodos.Include(t => t.Category).Include(t => t.SubTasks);

            var model = new DashboardViewModel
            {
                FullName = Session[SessionKeys.FullName] as string,
                Total = MyTodos.Count(),
                Done = MyTodos.Count(t => t.Status == TodoStatus.Done),
                InProgress = MyTodos.Count(t => t.Status == TodoStatus.InProgress),
                NotStarted = MyTodos.Count(t => t.Status == TodoStatus.NotStarted),
                OverdueCount = MyTodos.Count(t => t.Status != TodoStatus.Done && t.DueDate < now),
                DueTodayCount = MyTodos.Count(t => t.Status != TodoStatus.Done && t.DueDate >= today && t.DueDate < tomorrow),
                DoneThisWeek = MyTodos.Count(t => t.Status == TodoStatus.Done && t.CompletedDate >= weekStart),

                Overdue = todos.Where(t => t.Status != TodoStatus.Done && t.DueDate < now)
                    .OrderBy(t => t.DueDate).Take(5).ToList(),
                // Việc hôm nay (cả việc đã xong trong hôm nay) – việc chưa xong lên trước
                Today = todos.Where(t => t.DueDate >= today && t.DueDate < tomorrow)
                    .OrderBy(t => t.Status == TodoStatus.Done ? 1 : 0).ThenBy(t => t.DueDate).ToList(),
                Upcoming = todos.Where(t => t.Status != TodoStatus.Done && t.DueDate >= tomorrow && t.DueDate < weekEnd)
                    .OrderBy(t => t.DueDate).Take(5).ToList(),
                RecentlyDone = todos.Where(t => t.Status == TodoStatus.Done)
                    .OrderByDescending(t => t.CompletedDate).Take(5).ToList(),
                Categories = db.GetCategorySummaries(CurrentAccountId)
            };
            return View(model);
        }
    }
}
