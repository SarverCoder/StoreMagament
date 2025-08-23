using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Feedbacks;

namespace StoreManagement.Application.Services;

public interface IFeedbackService
{
    Task<ApiResult<string>> CreateFeedbackAsync(CreateFeedbackDto dto);
    Task<FeedbackDto> GetFeedbackAsync(long id);
    Task<List<FeedbackDto>> GetFeedbacksAsync();
    Task<ApiResult<string>> DeleteFeedbackAsync(long id);
}