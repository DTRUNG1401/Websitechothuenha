using System.ComponentModel.DataAnnotations;

namespace RentHouseMVC.Models.ViewModels
{
    /// <summary>
    /// Form gửi tin nhắn ở trang Liên hệ.
    /// Chỉ chứa các trường khách được phép nhập (IsRead, CreatedDate do server gán).
    /// </summary>
    public class ContactFormModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (VD: 0901234567)")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chủ đề")]
        [Display(Name = "Chủ đề")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Nội dung từ 10 đến 1000 ký tự")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        // Ô ẩn chống spam (honeypot): người thật không thấy nên để trống, bot tự điền sẽ bị bỏ qua
        public string Website { get; set; }
    }
}
