using EmployeeLeaveManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeLeaveManagementSystem.Controllers;

public class LeaveReportsController(IReportService reportService,IEmployeeService employeeService) : Controller
{
    private readonly IReportService _reportService = reportService;
    private readonly IEmployeeService _employeeService = employeeService;
    public async Task<IActionResult> Index(int? employeeId)
    {
        var employees = await _employeeService.GetAllAsync();
        ViewBag.Employees = new SelectList(employees,"Id","FullName");
        ViewBag.Employees = new SelectList(employees,"Id","FullName");

        var report = await _reportService.GetLeaveBalancesAsync(employeeId);
        return View(report);
    }
}
