using AutoMapper;
using EmployeeLeaveManagementSystem.Data;
using EmployeeLeaveManagementSystem.Services.Interfaces;
using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace EmployeeLeaveManagementSystem.Controllers;

public class LeaveRequestsController(IEmployeeService employeeService,
ILeaveTypeService leaveTypeService,
ILeaveRequestService leaveRequestService,
IValidator<LeaveRequestCreateViewModel> validator,IMapper mapper 
) : Controller
{
    private readonly IEmployeeService _employeeService = employeeService;
    private readonly ILeaveTypeService _leaveTypeService = leaveTypeService;
    private readonly ILeaveRequestService _leaveRequestService = leaveRequestService;
    private readonly IValidator<LeaveRequestCreateViewModel> _validator = validator;
    private readonly IMapper _mapper = mapper;

    public async Task<IActionResult> Index(string name, string status, int page = 1, int pageSize = 10)
    {
        var requests = await _leaveRequestService
            .GetAllAsync(name, status, page, pageSize);

        ViewBag.Status = status ?? "All";
        ViewBag.Name = name;
        return View(requests);
    }

    public async Task<IActionResult> Details(int id)
    {
        var entity = await _leaveRequestService.GetByIdAsync(id);

        if (entity == null)
            return NotFound();

        var model = _mapper.Map<LeaveRequestDetailsViewModel>(entity);

        return View(model);
    }

    public async Task<IActionResult> Create()
    {

        ViewBag.Employees = new SelectList(await _employeeService.GetAllAsync(), "Id", "FullName");
        ViewBag.LeaveTypes = new SelectList(await _leaveTypeService.GetAllAsync(), "Id", "Name");

        return View(new LeaveRequestCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LeaveRequestCreateViewModel model)
    { 
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(model);
        }

        await _leaveRequestService.CreateAsync(model);

        TempData["SuccessMessage"] = "Leave request submitted successfully.";

        return RedirectToAction(nameof(Index));

    }

    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        await _leaveRequestService.ApproveAsync(id, 5);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        await _leaveRequestService.RejectAsync(id, 5);
        return RedirectToAction(nameof(Index));
    }

}
