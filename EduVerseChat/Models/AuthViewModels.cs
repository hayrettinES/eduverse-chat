using System.ComponentModel.DataAnnotations;

namespace EduVerseChat.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı gerekli")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gerekli")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı gerekli")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı en az 3 karakter olmalı")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gerekli")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Şifre en az 4 karakter olmalı")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı gerekli")]
    [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
