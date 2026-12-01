using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentHouseMVC.Models
{
    /// <summary>
    /// Tin nhắn khách gửi từ trang Liên hệ - ánh xạ tới bảng dbo.ContactMessage
    /// </summary>
    [Table("ContactMessage")]
    public partial class ContactMessage
    {
        [Key]
        [Display(Name = "Mã tin nhắn")]
        public int MessageId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Required]
        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Chủ đề")]
        public string Subject { get; set; }

        [Required]
        [StringLength(1000)]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        [Display(Name = "Đã đọc")]
        public bool IsRead { get; set; }

        [Display(Name = "Ngày gửi")]
        public DateTime CreatedDate { get; set; }
    }
}
