using SmartNotesAPI.DTOs.Notes;
using SmartNotesAPI.Models;
using SmartNotesAPI.Models.Exceptions;
using SmartNotesAPI.Repositories.Interfaces;
using SmartNotesAPI.Services.Interfaces;

namespace SmartNotesAPI.Services;

public class NoteService : INoteService
{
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

    public async Task<List<NoteResponseDto>> GetAllForUserAsync(Guid userId)
    {
        var notes = await _noteRepository.GetByUserIdAsync(userId);
        return notes.Select(MapToResponse).ToList();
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
