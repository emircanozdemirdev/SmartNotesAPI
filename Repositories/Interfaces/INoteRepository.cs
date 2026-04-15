using SmartNotesAPI.Models;

namespace SmartNotesAPI.Repositories.Interfaces;

public interface INoteRepository
{
    Task<(List<Note> Items, int TotalCount)> GetPagedByUserIdAsync(
        Guid userId,
        int page,
        int pageSize,
        string? search,
        NoteListSort sort,
        CancellationToken cancellationToken = default);
    Task<Note?> GetByIdAndUserIdAsync(Guid noteId, Guid userId);
    Task AddAsync(Note note);
    Task DeleteAsync(Note note);
    Task SaveChangesAsync();
}
