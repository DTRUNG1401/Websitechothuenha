using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    /// <summary>
    /// Việc con (danh sách kiểm tra trong một công việc) - ánh xạ tới bảng dbo.SubTask
    /// </summary>
    [Table("SubTask")]
    public partial class SubTask
    {
        [Key]
        [Display(Name = "Mã việc con")]
        public int SubTaskId { get; set; }

        [Display(Name = "Công việc")]
        public int TodoId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên việc con")]
        [StringLength(200, ErrorMessage = "Tên việc con tối đa 200 ký tự")]
        [Display(Name = "Việc con")]
        public string Title { get; set; }

        [Display(Name = "Đã xong")]
        public bool IsDone { get; set; }

        // Việc con thuộc về một công việc (khóa ngoại TodoId)
        [ForeignKey("TodoId")]
        public virtual TodoItem TodoItem { get; set; }
    }
}
