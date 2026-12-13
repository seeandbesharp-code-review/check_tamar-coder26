using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record UserRequestDTO([Required] string FirstName, [Required]  string LastName,[EmailAddress] string Email, [Required] string Password);
    public record UserResponseDTO(string FirstName, string LastName, string Email);
}
