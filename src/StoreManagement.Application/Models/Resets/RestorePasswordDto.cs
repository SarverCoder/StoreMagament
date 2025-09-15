using System.ComponentModel.DataAnnotations;

namespace StoreManagement.Application.Models.Resets;

public class RestorePasswordDto
{
    [Required(ErrorMessage = "Telefon raqam majburiy")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Parol majburiy")] 
    public string NewPassword { get; set; }

    [Required(ErrorMessage = "Parolni tasdiqlash majburiy")]
    [Compare("NewPassword", ErrorMessage = "Parollar bir xil bo‘lishi kerak")]
    public string ConfirmPassword { get; set; }

}