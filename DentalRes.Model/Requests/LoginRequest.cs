using System.ComponentModel.DataAnnotations;

namespace DentalRes.Model.Requests;

/// <summary>
/// Login credentials. Always sent in the body of a POST request, never in the query string.
/// No format rules here: a wrong format simply means wrong credentials.
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "Unesite korisničko ime.")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Unesite lozinku.")]
    public string Password { get; set; } = null!;
}
