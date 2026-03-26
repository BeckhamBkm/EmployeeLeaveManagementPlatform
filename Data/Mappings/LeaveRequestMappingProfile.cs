using AutoMapper;
using EmployeeLeaveManagementSystem.Models;
using EmployeeLeaveManagementSystem.ViewModels;

namespace EmployeeLeaveManagementSystem.Data.Mappings
{
    public class LeaveRequestMappingProfile : Profile
    {
        public LeaveRequestMappingProfile()
        {
            CreateMap<LeaveRequest, LeaveRequestListViewModel>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName)).ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestDetailsViewModel>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.ReviewedByName, opt => opt.MapFrom(src => src.ReviewedBy!.FullName)).ReverseMap();

            CreateMap<LeaveRequest, LeaveRequestCreateViewModel>().ReverseMap();
            

        }
    }
}
