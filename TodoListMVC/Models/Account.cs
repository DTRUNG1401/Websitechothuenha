using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    /// <summary>
    /// Tài khoản người dùng - ánh xạ tới bảng dbo.Account
    /// </summary>
    [Table("Account")]
    public partial class Account
    {
        public Account()
        {
            Categories = new HashSet<Category>();
        }

        [Key]
        [Display(Name = "Mã tài khoản")]
        public int AccountId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        // SHA256(Salt + mật khẩu) dạng hex 64 ký tự, không lưu mật khẩu gốc
        [Required]
        [StringLength(64)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        // Chuỗi ngẫu nhiên riêng của từng tài khoản, ghép vào mật khẩu trước khi băm
        [Required]
        [StringLength(32)]
        public string Salt { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Quản trị viên")]
        public bool IsAdmin { get; set; }

        [Display(Name = "Bị khóa")]
        public bool IsLocked { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        // Một tài khoản có nhiều danh sách công việc
        public virtual ICollection<Category> Categories { get; set; }
    }
}
