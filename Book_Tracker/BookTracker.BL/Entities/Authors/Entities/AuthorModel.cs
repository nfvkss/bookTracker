namespace Book_Tracker.BL.Entities.Authors.Entities;

public class AuthorModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PatronymicName { get; set; }
    public DateOnly? DataOfBirth { get; set; }
    public DateOnly? DataOfDeath { get; set; }
    public string? Bio { get; set; }
}
