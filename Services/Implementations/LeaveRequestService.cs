using AutoMapper;
using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementSystem.Services.Implementations;

public class LeaveRequestService(ApplicationDbContext context,
    IMapper mapper,
    IValidator<LeaveRequestCreateViewModel> validator) : ILeaveRequestService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IValidator<LeaveRequestCreateViewModel> _validator = validator;

    public async Task<List<LeaveRequestListViewModel>> GetAllAsync(string? name, string? status, int page, int pageSize)
    {
        var query = _context.LeaveRequests
            .AsNoTracking()
            .Include(lr => lr.Employee)
            .Include(lr => lr.LeaveType)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && status is not "All")
            query = query.Where(x => x.Status.ToString() == status);
            

        if (!string.IsNullOrEmpty(name))
            query = query.Where(x => x.Employee.FullName.Contains(name));

        var entities = await query.
            OrderByDescending(lr=>lr.CreatedDate)
            .Skip((page - 1) * pageSize).
            Take(pageSize)
            .ToListAsync();

        return _mapper.Map<List<LeaveRequestListViewModel>>(entities);

    }

    public async Task CreateAsync(LeaveRequestCreateViewModel model)
    {
        var validationResults = await _validator.ValidateAsync(model);
        if (!validationResults.IsValid)
            throw new ValidationException(validationResults.Errors);

        var entity = _mapper.Map<LeaveRequest>(model);

        _context.LeaveRequests.Add(entity);

        await _context.SaveChangesAsync();
    }

    public async Task ApproveAsync(int id, int reviewerId)
    {
        var request = await _context.LeaveRequests.FindAsync(id);

        if (request is null || request.Status is not LeaveStatuses.PENDING) return;

        request.Status = LeaveStatuses.APPROVED;
        request.ReviewedById = 5;
        request.ReviewedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task RejectAsync(int id, int reviewerId)
    {
        var request = await _context.LeaveRequests.FindAsync(id);

        if (request is null || request.Status is not LeaveStatuses.PENDING) return;

        request.Status = LeaveStatuses.REJECTED;
        request.ReviewedById = 5;
        request.ReviewedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .AsNoTracking()
            .Include(e => e.Employee)
            .Include(e => e.LeaveType)
            .Include(e=>e.ReviewedBy)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
}
