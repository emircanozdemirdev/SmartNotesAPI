using System.ComponentModel.DataAnnotations;

namespace SmartNotesAPI.DTOs.Notes;

public class UpdateNoteRequestDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(5000)]
    public string Content { get; set; } = string.Empty;
}
