
namespace EmployeeLeaveManagementSystem.Models;

public class LeaveType
{

    public int Id { get; set; }
    public required string Name { get; set; }
    public int DefaultDays { get; set; }

    
    //Navigation Property
    public ICollection<LeaveRequest> LeaveReuqests { get; set; } = [];
}
