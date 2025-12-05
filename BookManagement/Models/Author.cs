using System.ComponentModel.DataAnnotations;

namespace BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên tác giả là bắt buộc")]
        [StringLength(50, ErrorMessage = "{0} phải chứa tối đa {1} ký tự")]
        [Display(Name = "Tên tác giả")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Năm sinh là bắt buộc")]
        [Range(1900, 2024, ErrorMessage = "{0} phải từ {1} đến {2}")]
        [Display(Name = "Năm sinh")]
        public int BirthYear { get; set; }
    }
}
