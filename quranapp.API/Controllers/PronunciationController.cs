using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Features.Pronunciation;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/pronunciation")]
[Authorize]
public sealed class PronunciationController : ControllerBase
{
    private readonly IMediator _mediator;

    public PronunciationController(IMediator mediator) => _mediator = mediator;

    /// <summary>GET /api/v1/pronunciation/letters/{id} — returns letter + deserialized viseme timeline.</summary>
    [HttpGet("letters/{id:int}")]
    public async Task<ActionResult<LetterPronunciationDto>> GetLetter(
        int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLetterPronunciationQuery(id), cancellationToken);

        return result is null
            ? NotFound(new { error = $"Arabic letter with id {id} was not found." })
            : Ok(result);
    }

    /// <summary>GET /api/v1/pronunciation/letters — returns all letters (id, name, char) for list navigation.</summary>
    [HttpGet("letters")]
    public async Task<ActionResult<IEnumerable<object>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllLettersQuery(), cancellationToken);
        return Ok(result);
    }
}
