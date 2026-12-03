using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace TodoListMVC.Models
{
    public partial class TodoListDBContext : DbContext
    {
        static TodoListDBContext()
        {
            // Không để EF tự tạo / sửa database (không dùng Migrations)
            Database.SetInitializer<TodoListDBContext>(null);
        }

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
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<Account>()
                .HasMany(a => a.Categories)
                .WithRequired(c => c.Account)
                .HasForeignKey(c => c.AccountId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.TodoItems)
                .WithRequired(t => t.Category)
                .HasForeignKey(t => t.CategoryId)
                .WillCascadeOnDelete(true);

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
