using System.ComponentModel.DataAnnotations;
namespace DTOs
{
    //The assignment recommends validation attributes on DTOs: consider [Required] or [StringLength] here too
    public record ToUserDTO(string Email, string FirstName, string LastName, int Id);
    //This DTO carries a Password: is it ever returned to the client? The assignment asks a DTO with a Password to be only a request DTO (sign-up or login), and to be named like one
    public record FromUserDTO([Required, EmailAddress] string Email, [Required] string FirstName, [Required] string LastName, [Required] string Password);
    public record LoginUserDTO([Required] string Email, [Required] string Password);
}
