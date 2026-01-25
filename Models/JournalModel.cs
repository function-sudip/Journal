using OnePiece.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnePiece.Models;

public class JournalModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    public Guid UserId { get; set; }

    [Required(ErrorMessage = "Please give title to your journal")]
    [StringLength(100, ErrorMessage = "Title is too long")]
    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;
    [Required(ErrorMessage = "You must set a tag")]
    public string Tag { get; set; }
    [Required]
    public PrimaryMood PrimaryMood { get; set; }

    [MaxLength(2, ErrorMessage = "You can select at most 2 secondary moods")]
    public List<SecondaryMood> SecondaryMood { get; set; } = new();
    public bool Deleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public string Message {  get; set; } = string.Empty;
}