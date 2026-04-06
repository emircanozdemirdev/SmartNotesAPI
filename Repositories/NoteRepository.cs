using Microsoft.EntityFrameworkCore;
using SmartNotesAPI.Data;
using SmartNotesAPI.Models;
using SmartNotesAPI.Repositories.Interfaces;

namespace SmartNotesAPI.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _dbContext;

    public NoteRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Note>> GetByUserIdAsync(Guid userId)
    {
        return _dbContext.Notes
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();
    }

    public Task<Note?> GetByIdAndUserIdAsync(Guid noteId, Guid userId)
    {
        return _dbContext.Notes.FirstOrDefaultAsync(x => x.Id == noteId && x.UserId == userId);
    }

    public Task AddAsync(Note note)
    {
        return _dbContext.Notes.AddAsync(note).AsTask();
    }

    public Task DeleteAsync(Note note)
    {
        _dbContext.Notes.Remove(note);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
