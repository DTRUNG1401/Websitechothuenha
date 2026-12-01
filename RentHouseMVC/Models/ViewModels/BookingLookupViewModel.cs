using System;
using System.ComponentModel.DataAnnotations;

namespace RentHouseMVC.Models.ViewModels
{
    /// <summary>
    /// Trang tra cứu lịch hẹn: khách nhập mã lịch hẹn + số điện thoại đã dùng khi đặt.
    /// Phải khớp cả hai mới xem được, để người khác không dò được thông tin.
    /// </summary>
    public class BookingLookupViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mã lịch hẹn")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã lịch hẹn không hợp lệ")]
        [Display(Name = "Mã lịch hẹn")]
        public int? Code { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (VD: 0901234567)")]
        [Display(Name = "Số điện thoại đã đặt lịch")]
        public string Phone { get; set; }

        // Kết quả tra cứu (null = chưa tra cứu hoặc không tìm thấy)
        public RentalRequest Result { get; set; }

        /// <summary>Khách chỉ tự hủy được lịch đang chờ duyệt và chưa tới giờ hẹn</summary>
        public bool CanCancel
        {
            get
            {
                return Result != null
                    && Result.Status == RequestStatus.Pending
                    && Result.ViewingDate > DateTime.Now;
            }
        }
    }
}
