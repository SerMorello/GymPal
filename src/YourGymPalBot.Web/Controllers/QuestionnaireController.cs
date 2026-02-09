using MediatR;
using Microsoft.AspNetCore.Mvc;
using YourGymPalBot.Application.Features.Users.Commands;

namespace YourGymPalBot.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionnaireController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public QuestionnaireController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpPost("start")]
    public async Task<IActionResult> StartQuestionnaire([FromBody] StartQuestionnaireRequest request)
    {
        var command = new StartRegistrationQuestionnaireCommand
        {
            UserId = request.UserId,
            TelegramChatId = request.ChatId
        };
        
        var result = await _mediator.Send(command);
        
        return Ok(result);
    }
}

public record StartQuestionnaireRequest
{
    public long UserId { get; init; }
    public long ChatId { get; init; }
}
