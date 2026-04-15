using SmartNotesAPI.DTOs.Notes;
using SmartNotesAPI.Models;
using SmartNotesAPI.Models.Exceptions;
using SmartNotesAPI.Repositories.Interfaces;
using SmartNotesAPI.Services.Interfaces;

namespace SmartNotesAPI.Services;

public class NoteService : INoteService
{
    private const int MaxPageSize = 100;

    private readonly INoteRepository _noteRepository;

    public NoteService(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    public async Task<NoteResponseDto> CreateAsync(Guid userId, CreateNoteRequestDto request)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            UserId = userId
        };

        await _noteRepository.AddAsync(note);
        await _noteRepository.SaveChangesAsync();
        return MapToResponse(note);
    }

    public async Task<NoteResponseDto> UpdateAsync(Guid userId, Guid noteId, UpdateNoteRequestDto request)
    {
        var note = await _noteRepository.GetByIdAndUserIdAsync(noteId, userId);
        if (note is null)
        {
            throw new AppException("Note not found.", StatusCodes.Status404NotFound);
        }

        note.Title = request.Title.Trim();
        note.Content = request.Content.Trim();
        note.UpdatedAtUtc = DateTime.UtcNow;

        await _noteRepository.SaveChangesAsync();
        return MapToResponse(note);
    }

    public async Task DeleteAsync(Guid userId, Guid noteId)
    {
        var note = await _noteRepository.GetByIdAndUserIdAsync(noteId, userId);
        if (note is null)
        {
            throw new AppException("Note not found.", StatusCodes.Status404NotFound);
        }

        await _noteRepository.DeleteAsync(note);
        await _noteRepository.SaveChangesAsync();
    }

    public async Task<NoteResponseDto> GetByIdForUserAsync(Guid userId, Guid noteId)
    {
        var note = await _noteRepository.GetByIdAndUserIdAsync(noteId, userId);
        if (note is null)
        {
            throw new AppException("Note not found.", StatusCodes.Status404NotFound);
        }

        return MapToResponse(note);
    }

    public async Task<PagedNotesResponseDto> GetPagedForUserAsync(Guid userId, NoteListQueryDto query, CancellationToken cancellationToken = default)
    {
        if (query.Page < 1)
        {
            throw new AppException("Page must be at least 1.", StatusCodes.Status400BadRequest);
        }

        if (query.PageSize is < 1 or > MaxPageSize)
        {
            throw new AppException($"PageSize must be between 1 and {MaxPageSize}.", StatusCodes.Status400BadRequest);
        }

        var page = query.Page;
        var pageSize = query.PageSize;

        var sort = ParseSort(query.Sort);
        var search = string.IsNullOrWhiteSpace(query.Q) ? null : query.Q.Trim();

        var (items, totalCount) = await _noteRepository.GetPagedByUserIdAsync(
            userId,
            page,
            pageSize,
            search,
            sort,
            cancellationToken);

        var totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 0;

        return new PagedNotesResponseDto
        {
            Items = items.Select(MapToResponse).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    private static NoteListSort ParseSort(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return NoteListSort.CreatedAtDesc;
        }

        return sort.Trim().ToLowerInvariant() switch
        {
            "createdat_desc" => NoteListSort.CreatedAtDesc,
            "createdat_asc" => NoteListSort.CreatedAtAsc,
            "updatedat_desc" => NoteListSort.UpdatedAtDesc,
            "title_asc" => NoteListSort.TitleAsc,
            "title_desc" => NoteListSort.TitleDesc,
            _ => NoteListSort.CreatedAtDesc
        };
    }

    private static NoteResponseDto MapToResponse(Note note)
    {
        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CreatedAtUtc = note.CreatedAtUtc,
            UpdatedAtUtc = note.UpdatedAtUtc
        };
    }
}
