using System.ComponentModel.DataAnnotations;
namespace DTOs
{
    public record ToUserDTO(string Email, string FirstName, string LastName, int Id);
    public record FromUserDTO([Required, EmailAddress] string Email, [Required] string FirstName, [Required] string LastName, [Required] string Password);
    public record LoginUserDTO([Required] string Email, [Required] string Password);
}
