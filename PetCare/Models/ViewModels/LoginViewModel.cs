using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public class LoginViewModel
{
    [Required]
    [DisplayName("Tài khoản")]
    public string? UserName { get; set; } // Thêm dấu ?

    [DisplayName("Mật khẩu")]
    [Required, DataType(DataType.Password)]
    public string? Password { get; set; } // Thêm dấu ?
}