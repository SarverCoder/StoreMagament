using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Feedbacks;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FeedbackController : ControllerBase
{

    private readonly IFeedbackService _feedbackService;

    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFeedback(CreateFeedbackDto dto)
    {
        var res =await _feedbackService.CreateFeedbackAsync(dto);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetFeedbacks()
    {
        return Ok(await _feedbackService.GetFeedbacksAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetFeedbackById(long id)
    {
        return Ok(await _feedbackService.GetFeedbackAsync(id));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFeedbackById(long id)
    {
        var res = await _feedbackService.DeleteFeedbackAsync(id);
        return Ok(res);
    }
}
