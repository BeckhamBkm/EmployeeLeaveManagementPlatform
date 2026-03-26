using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagementSystem.Models;

public class LeaveRequest
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public string? Reason { get; set; }
    public LeaveStatuses Status { get; set; } = LeaveStatuses.PENDING;
    public DateTime? ReviewedDate { get; set; }
    public DateTime CreatedDate { get; set; }





    //Navigation Properties
    public int? EmployeeId { get; set; }
    public required Employee Employee { get; set; }

    public int? ReviewedById { get; set; }
    public Employee? ReviewedBy { get; set; }

    public int? LeaveTypeId { get; set; }
    public LeaveType? LeaveType { get; set; }



}
