using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartNotesAPI.DTOs.Auth;
using SmartNotesAPI.Models;
using SmartNotesAPI.Models.Exceptions;
using SmartNotesAPI.Repositories.Interfaces;
using SmartNotesAPI.Services.Interfaces;

namespace SmartNotesAPI.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService jwtTokenService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new AppException("Email is already registered.", StatusCodes.Status409Conflict);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.AddAsync(user);
        try
        {
            await _userRepository.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Handles race condition where two concurrent requests try the same email.
            throw new AppException("Email is already registered.", StatusCodes.Status409Conflict);
        }
        _logger.LogInformation("User registered successfully: {Email}", user.Email);

        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);
        return new AuthResponseDto { Token = token, ExpiresAtUtc = expiresAtUtc };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (user is null)
        {
            throw new AppException("Invalid email or password.", StatusCodes.Status401Unauthorized);
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            throw new AppException("Invalid email or password.", StatusCodes.Status401Unauthorized);
        }

        _logger.LogInformation("User logged in: {Email}", user.Email);
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);
        return new AuthResponseDto { Token = token, ExpiresAtUtc = expiresAtUtc };
    }
}
