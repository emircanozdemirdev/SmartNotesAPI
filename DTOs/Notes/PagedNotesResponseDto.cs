namespace SmartNotesAPI.DTOs.Notes;

public class PagedNotesResponseDto
{
    public List<NoteResponseDto> Items { get; set; } = [];

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }
}
