namespace SmartNotesAPI.DTOs.Notes;

public class NoteListQueryDto
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    /// <summary>Optional sort: createdAt_desc (default), createdAt_asc, updatedAt_desc, title_asc, title_desc.</summary>
    public string? Sort { get; set; }

    /// <summary>Optional case-sensitive search on title and content (SQLite LIKE semantics).</summary>
    public string? Q { get; set; }
}
