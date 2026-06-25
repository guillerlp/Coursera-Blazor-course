using System.ComponentModel.DataAnnotations;

public class Event
{
    public Guid Id { get; set; }  

    [Required(ErrorMessage = "Event name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event location is required.")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Range(typeof(DateOnly), "2020-01-01", "2100-12-31", ErrorMessage = "Please choose a valid date.")]
    public DateOnly Date { get; set; }

    public List<User> Users { get; set; } = new();
}