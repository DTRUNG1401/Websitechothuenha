using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentHouseMVC.Models
{
    /// <summary>
    /// Ảnh khác của nhà (thư viện ảnh) - ánh xạ tới bảng dbo.HouseImage.
    /// Ảnh đại diện vẫn lưu ở cột House.Image.
    /// </summary>
    [Table("HouseImage")]
    public partial class HouseImage
    {
        [Key]
        [Display(Name = "Mã ảnh")]
        public int ImageId { get; set; }

        [Display(Name = "Nhà")]
        public int HouseId { get; set; }

        // Tên file trong thư mục Content/images/houses
        [Required]
        [StringLength(255)]
        [Display(Name = "Tên file ảnh")]
        public string FileName { get; set; }

        // Thứ tự hiển thị trong thư viện ảnh (nhỏ trước)
        [Display(Name = "Thứ tự")]
        public int SortOrder { get; set; }

        // Ảnh thuộc về một nhà (khóa ngoại HouseId)
        [ForeignKey("HouseId")]
        public virtual House House { get; set; }
    }
}
