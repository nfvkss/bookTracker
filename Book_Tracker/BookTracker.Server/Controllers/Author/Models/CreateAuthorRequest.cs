using System.ComponentModel.DataAnnotations;

namespace Book_Tracker.Server.Controllers.Author.Models;

public class CreateAuthorRequest
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string Surname { get; set; } = string.Empty;

    public string? PatronymicName { get; set; }
    public DateOnly? DataOfBirth { get; set; }
    public DateOnly? DataOfDeath { get; set; }
    public string? Bio { get; set; }
}
