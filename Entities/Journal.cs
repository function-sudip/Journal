using System.ComponentModel.DataAnnotations;

namespace OnePiece.Entities;
public class Journal
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string PrimaryMood { get; set; } = string.Empty;
    public string SecondaryMood { get; set; } = string.Empty;
    public bool Deleted { get; set; } = false;
    public bool Updated { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    
    
}