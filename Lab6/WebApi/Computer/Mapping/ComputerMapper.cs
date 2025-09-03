using AutoMapper;
using Lab6.Application.Computer.Dto;
using Lab6.Core.Computer;
using Lab6.WebApi.Computer.Contract;

namespace Lab6.WebApi.Computer.Mapping;

public class ComputerMapper : Profile
{
    public ComputerMapper()
    {
        CreateMap<ComputerContract, ComputerDto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ConstructUsing(src => 
                new ComputerDto(null, src.DeviceType, src.Brand, src.Model, src.SerialNumber, src.EmployeeId));
        
        CreateMap<ComputerDto, ComputerModel>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        
        CreateMap<ComputerModel, ComputerDto>();
    }
}