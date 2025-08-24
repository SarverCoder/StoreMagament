using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.DemoRequests;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class DemoRequestService : IDemoRequestService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    public DemoRequestService(DatabaseContext context, IMapper mapper, INotificationService notificationService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<ApiResult<string>> CreateDemoRequestAsync(CreateDemoRequestDto dto)
    {
        var demo = new DemoRequest()
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            CompanyName = dto.CompanyName,
            Direction = dto.Direction
        };
        
        await _context.DemoRequests.AddAsync(demo);
        await _context.SaveChangesAsync();

        var notification = new
        {
            Id = demo.Id,
            FullName = demo.FullName,
            CompanyName = demo.CompanyName,
            Direction = demo.Direction,
            PhoneNumber = demo.PhoneNumber,
            CreateAt = demo.CreateAt
        };

        await _notificationService.SendDemoRequestNotificationAsync(
            $"Yangi demo so'rov yaratildi: {demo.FullName} ({demo.CompanyName})",
            notification
        );

        return ApiResult<string>.Success("DemoRequest successfully created");
    }

    public async Task<List<DemoRequestDto>> GetDemoRequestsAsync()
    {
        var demos = await _context.DemoRequests.ToListAsync();

        var res = _mapper.Map<List<DemoRequestDto>>(demos);

        return res;
    }

    public async Task<ApiResult<string>> UpdateStatusAsync(long id, DemoStatus status)
    {
        var demo = await _context.DemoRequests.FirstOrDefaultAsync(x => x.Id == id);

        if (demo == null)
        {
            throw new NotFoundException("Demo request not found");
        }

        demo.DemoStatus = status;

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Request updated");

    }

    public async Task<ApiResult<string>> DeleteDemoRequestAsync(long id)
    {
        var demo = await _context.DemoRequests.FirstOrDefaultAsync(x => x.Id == id);

        if (demo is null)
        {
            throw new NotFoundException("Demo request not found");
        }

        _context.DemoRequests.Remove(demo);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Demo request deleted");
    }
}