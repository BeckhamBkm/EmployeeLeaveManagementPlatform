using EmployeeLeaveManagementSystem.ViewModels;
using FluentValidation;

namespace EmployeeLeaveManagementSystem.Models.Validators
{
    public class LeaveRequestCreateValidator : AbstractValidator<LeaveRequestCreateViewModel>
    {
        public LeaveRequestCreateValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0)
                .WithMessage("Please select an employee.");

            RuleFor(x => x.LeaveTypeId)
                .GreaterThan(0)
                .WithMessage("Please select a leave type.");

            RuleFor(x => x.StartDate)
                .NotEmpty()
                .WithMessage("Start date is required.");

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be after start date.");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required.")
                .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters.");
        }

    }
}
