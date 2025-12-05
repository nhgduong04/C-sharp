using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.ViewModels
{
    public class RegisterVM
    {
        //MaKH, MatKhau, HoTen, GioiTinh, NgaySinh?, DiaChi, DienThoai, Email, Hinh?
        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "*")]
        [MaxLength(20, ErrorMessage = "Mã khách hàng không được vượt quá 20 ký tự.")]
        public string MaKh { get; set; }
        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string? MatKhau { get; set; }
        [Display(Name = "Họ và tên")]
        [MaxLength(50, ErrorMessage = "Tối đa 50 ký tự.")]
        public string HoTen { get; set; }
        public bool GioiTinh { get; set; } = true;
        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }
        [MaxLength(60, ErrorMessage = "Tối đa 60 ký tự.")]
        [Display(Name = "Dia chi")]
        public string DiaChi { get; set; }
        [Display(Name = "Dien thoai")]
        [MaxLength(24, ErrorMessage = "Tối đa 24 ký tự.")]
        [RegularExpression(@"^\+?[0-9]{10,24}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string DienThoai { get; set; }
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; }
        public string? Hinh { get; set; }
    }
}
