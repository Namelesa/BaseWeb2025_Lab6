using AutoMapper;
using Lab6.Application.Employee.Dto;
using Lab6.Core.Employee;
using Lab6.WebApi.Employee.Contract;

namespace Lab6.WebApi.Employee.Mapping;

public class EmployeeMapper : Profile
{
    public EmployeeMapper()
    {
        CreateMap<EmployeeContract, EmployeeDto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ConstructUsing(src => 
                new EmployeeDto(null, src.LastName, src.RoomNumber, src.DepartmentName));
        
        CreateMap<EmployeeDto, EmployeeModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        
        CreateMap<EmployeeModel, EmployeeDto>();
        CreateMap<EmployeeModel, ShowEmployeeDto>()
            .ForMember(dest => dest.DeviceType, opt => opt.MapFrom(src => src.Computer != null ? src.Computer.DeviceType : null))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Computer != null ? src.Computer.Brand : null))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Computer != null ? src.Computer.Model : null))
            .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.Computer != null ? src.Computer.SerialNumber : null));
    }
}