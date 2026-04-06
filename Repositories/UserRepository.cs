using Microsoft.EntityFrameworkCore;
using SmartNotesAPI.Data;
using SmartNotesAPI.Models;
using SmartNotesAPI.Repositories.Interfaces;

namespace SmartNotesAPI.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);
    }

    public Task AddAsync(User user)
    {
        return _dbContext.Users.AddAsync(user).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
