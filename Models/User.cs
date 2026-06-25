using System.ComponentModel.DataAnnotations;

public class User
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "User name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "User email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    public bool Attended { get; set; } = false;
}