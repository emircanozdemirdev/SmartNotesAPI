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

    public async Task<(List<Note> Items, int TotalCount)> GetPagedByUserIdAsync(
        Guid userId,
        int page,
        int pageSize,
        string? search,
        NoteListSort sort,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Notes
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Title.Contains(term) || x.Content.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = ApplySort(query, sort);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    private static IQueryable<Note> ApplySort(IQueryable<Note> query, NoteListSort sort)
    {
        return sort switch
        {
            NoteListSort.CreatedAtAsc => query.OrderBy(x => x.CreatedAtUtc),
            NoteListSort.UpdatedAtDesc => query.OrderByDescending(x => x.UpdatedAtUtc ?? x.CreatedAtUtc),
            NoteListSort.TitleAsc => query.OrderBy(x => x.Title).ThenByDescending(x => x.CreatedAtUtc),
            NoteListSort.TitleDesc => query.OrderByDescending(x => x.Title).ThenByDescending(x => x.CreatedAtUtc),
            NoteListSort.CreatedAtDesc => query.OrderByDescending(x => x.CreatedAtUtc),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };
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
