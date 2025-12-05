using System.ComponentModel.DataAnnotations;

namespace BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề sách là bắt buộc")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} phải từ {2} đến {1} ký tự")]
        [Display(Name = "Tiêu đề sách")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Giá sách là bắt buộc")]
        [Range(10000, 5000000, ErrorMessage = "{0} phải từ {1:N0} đến {2:N0}")]
        [Display(Name = "Giá")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Năm xuất bản là bắt buộc")]
        [Range(1900, 2025, ErrorMessage = "{0} không được lớn hơn năm hiện tại")]
        [Display(Name = "Năm xuất bản")]
        public int PublishYear { get; set; }

        [Required(ErrorMessage = "Ảnh bìa là bắt buộc")]
        [Display(Name = "Ảnh bìa")]
        public string CoverImage { get; set; }

        [StringLength(300, ErrorMessage = "{0} phải chứa tối đa {1} ký tự")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Tác giả là bắt buộc")]
        [Display(Name = "Tác giả")]
        public int AuthorId { get; set; }

        public Author Author { get; set; }
    }
}
