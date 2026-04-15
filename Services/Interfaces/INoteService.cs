using SmartNotesAPI.DTOs.Notes;

namespace SmartNotesAPI.Services.Interfaces;

public interface INoteService
{
    Task<NoteResponseDto> CreateAsync(Guid userId, CreateNoteRequestDto request);
    Task<NoteResponseDto> UpdateAsync(Guid userId, Guid noteId, UpdateNoteRequestDto request);
    Task DeleteAsync(Guid userId, Guid noteId);
    Task<NoteResponseDto> GetByIdForUserAsync(Guid userId, Guid noteId);
    Task<PagedNotesResponseDto> GetPagedForUserAsync(Guid userId, NoteListQueryDto query, CancellationToken cancellationToken = default);
}
