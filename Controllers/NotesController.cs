using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartNotesAPI.DTOs.Notes;
using SmartNotesAPI.Models.Exceptions;
using SmartNotesAPI.Services.Interfaces;

namespace SmartNotesAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedNotesResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedNotesResponseDto>> GetMyNotes([FromQuery] NoteListQueryDto query, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var page = await _noteService.GetPagedForUserAsync(userId, query, cancellationToken);
        return Ok(page);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteResponseDto>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var note = await _noteService.GetByIdForUserAsync(userId, id);
        return Ok(note);
    }

    [HttpPost]
    [ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NoteResponseDto>> Create([FromBody] CreateNoteRequestDto request)
    {
        var userId = GetCurrentUserId();
        var created = await _noteService.CreateAsync(userId, request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteResponseDto>> Update(Guid id, [FromBody] UpdateNoteRequestDto request)
    {
        var userId = GetCurrentUserId();
        var updated = await _noteService.UpdateAsync(userId, id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _noteService.DeleteAsync(userId, id);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new AppException("Invalid token payload.", StatusCodes.Status401Unauthorized);
        }

        return userId;
    }
}
