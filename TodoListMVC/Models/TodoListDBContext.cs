using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace TodoListMVC.Models
{
    /// <summary>
    /// DbContext của Entity Framework 6 (Database First).
    /// Database TodoListDB được tạo sẵn bằng script Database/TodoListDB.sql,
    /// các entity class được viết tay khớp đúng với tên bảng / tên cột trong script.
    /// </summary>
    public partial class TodoListDBContext : DbContext
    {
        static TodoListDBContext()
        {
            // Không để EF tự tạo / sửa database (không dùng Migrations)
            Database.SetInitializer<TodoListDBContext>(null);
        }

        // "name=TodoListDBContext": bắt buộc lấy chuỗi kết nối cùng tên trong Web.config
        public TodoListDBContext()
            : base("name=TodoListDBContext")
        {
        }

        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<TodoItem> TodoItems { get; set; }
        public virtual DbSet<SubTask> SubTasks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Tắt quy tắc đổi tên bảng sang số nhiều (Category -> Categories)
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Account (1) - (n) Category, FK_Category_Account: xóa tài khoản thì xóa luôn danh sách
            modelBuilder.Entity<Account>()
                .HasMany(a => a.Categories)
                .WithRequired(c => c.Account)
                .HasForeignKey(c => c.AccountId)
                .WillCascadeOnDelete(true);

            // Category (1) - (n) TodoItem, FK_TodoItem_Category: xóa danh sách thì xóa luôn công việc
            // (trang xóa danh sách cho chuyển công việc sang danh sách khác trước khi xóa)
            modelBuilder.Entity<Category>()
                .HasMany(c => c.TodoItems)
                .WithRequired(t => t.Category)
                .HasForeignKey(t => t.CategoryId)
                .WillCascadeOnDelete(true);

            // TodoItem (1) - (n) SubTask, FK_SubTask_TodoItem: xóa công việc thì xóa luôn việc con
            modelBuilder.Entity<TodoItem>()
                .HasMany(t => t.SubTasks)
                .WithRequired(s => s.TodoItem)
                .HasForeignKey(s => s.TodoId)
                .WillCascadeOnDelete(true);

            // Khớp kiểu varchar (không Unicode) với script SQL
            modelBuilder.Entity<Account>().Property(a => a.Password).IsUnicode(false);
            modelBuilder.Entity<Account>().Property(a => a.Salt).IsUnicode(false);
            modelBuilder.Entity<Category>().Property(c => c.Color).IsUnicode(false);
        }
    }
}
