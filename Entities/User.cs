using System.ComponentModel.DataAnnotations;

namespace OnePiece.Entities;
public class User
{
    [Key]
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<Journal> Journals { get; set; } = new List<Journal>();
}
