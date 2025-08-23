using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Feedbacks;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class FeedbackService : IFeedbackService
{
    private readonly DatabaseContext _context;

    public FeedbackService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<ApiResult<string>> CreateFeedbackAsync(CreateFeedbackDto dto)
    {
        var employee = await _context.Employees.FindAsync(dto.EmployeeId);
        if (employee == null)
            throw new NotFoundException("Employee not found");

        var feedback = new Feedback
        {
            Message = dto.Message,
            EmployeeId = dto.EmployeeId
        };

        await _context.Feedbacks.AddAsync(feedback);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Feedback muvaffaqiyatli yaratildi");
    }

    public async Task<FeedbackDto> GetFeedbackAsync(long id)
    {
        var feedback = await _context.Feedbacks
            .Include(f => f.Employee)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (feedback == null)
            throw new KeyNotFoundException("Feedback topilmadi!");

        return new FeedbackDto
        {
            Id = feedback.Id,
            Message = feedback.Message,
            EmployeeName = feedback.Employee.FullName,
            CreateAt = feedback.CreateAt
        };
    }

    public async Task<List<FeedbackDto>> GetFeedbacksAsync()
    {
        var feedbacks = await _context.Feedbacks
            .Include(f => f.Employee)
            .OrderByDescending(f => f.CreateAt)
            .Select(f => new FeedbackDto
            {
                Id = f.Id,
                Message = f.Message,
                EmployeeName = f.Employee.FullName,
                CreateAt = f.CreateAt
            })
            .ToListAsync();

        return feedbacks;
    }

    public async Task<ApiResult<string>> DeleteFeedbackAsync(long id)
    {
        var feedback = await _context.Feedbacks.FindAsync(id);
        if (feedback == null)
            throw new NotFoundException("Feedback topilmadi");

        _context.Feedbacks.Remove(feedback);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Feedback muvaffaqiyatli o‘chirildi");
    }
}