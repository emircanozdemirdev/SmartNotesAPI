using SmartNotesAPI.Models;

namespace SmartNotesAPI.Repositories.Interfaces;

public interface INoteRepository
{
    Task<List<Note>> GetByUserIdAsync(Guid userId);
    Task<Note?> GetByIdAndUserIdAsync(Guid noteId, Guid userId);
    Task AddAsync(Note note);
    Task DeleteAsync(Note note);
    Task SaveChangesAsync();
}
