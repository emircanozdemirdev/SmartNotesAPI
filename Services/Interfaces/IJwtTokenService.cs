using SmartNotesAPI.Models;

namespace SmartNotesAPI.Services.Interfaces;

public interface IJwtTokenService
{
    (string token, DateTime expiresAtUtc) GenerateToken(User user);
}
