using System.ComponentModel.DataAnnotations;

namespace StyleSphere.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}

public class User
{
    public int UserID { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name can be 100 characters at most.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(100, ErrorMessage = "Email can be 100 characters at most.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    [StringLength(20, ErrorMessage = "Phone can be 20 characters at most.")]
    public string? Phone { get; set; }

    // A salted hash made by IPasswordHasher, never the password itself.
    public string Password { get; set; } = "";

    [AllowedValues(Roles.Admin, Roles.Customer, ErrorMessage = "Role must be either 'Admin' or 'Customer'.")]
    public string Role { get; set; } = Roles.Customer;
}
