using System.ComponentModel.DataAnnotations;

namespace DentalRes.Model.Requests;

/// <summary>
/// Patient self-registration. Deliberately has no role field: every registered user becomes a patient.
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "Unesite ime.")]
    [StringLength(50, ErrorMessage = "Ime može imati najviše 50 znakova.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Unesite prezime.")]
    [StringLength(50, ErrorMessage = "Prezime može imati najviše 50 znakova.")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Unesite korisničko ime.")]
    [RegularExpression(ValidationPatterns.Username, ErrorMessage =
        "Korisničko ime mora imati 3 do 50 znakova i smije sadržavati samo slova bez kvačica, brojeve te znakove . _ -")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "Unesite e-mail adresu.")]
    [StringLength(100, ErrorMessage = "E-mail adresa može imati najviše 100 znakova.")]
    [RegularExpression(ValidationPatterns.Email, ErrorMessage = "Unesite e-mail adresu u formatu ime@domena.com.")]
    public string Email { get; set; } = null!;

    [RegularExpression(ValidationPatterns.PhoneNumber, ErrorMessage =
        "Unesite broj telefona u formatu +387 61 123 456 ili 061 123 456 (samo brojevi, razmaci i + na početku).")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Unesite lozinku.")]
    [RegularExpression(ValidationPatterns.Password, ErrorMessage =
        "Lozinka mora imati najmanje 8 znakova, od toga barem jedno slovo i jedan broj.")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Potvrdite lozinku.")]
    [Compare(nameof(Password), ErrorMessage = "Lozinka i potvrda lozinke se ne podudaraju.")]
    public string PasswordConfirmation { get; set; } = null!;
}
