using Lab6.Application.Computer;
using Lab6.Application.Computer.Dto;
using Lab6.Core.Computer;

namespace Lab6.WebApi.GraphQL.Computer;

[ExtendObjectType("Query")]
public class ComputerQuery(IComputerOrchestrator computerOrchestrator)
{
    public async Task<ComputerDto?> GetComputerBySerial(string? serialNumber, Guid? id)
    {
        var result = string.IsNullOrEmpty(serialNumber)?
            await computerOrchestrator.GetByIdAsync(id ?? Guid.Empty) :
            await computerOrchestrator.GetComputersBySerialNumberAsync(serialNumber);
        
        return result.Data ?? null;
    }
    public async Task<List<ComputerDto>> GetComputersByFilter(Guid? employeeId, string? brand)
    {
        if(string.IsNullOrEmpty(employeeId.ToString())) 
            return [];

        var result = await computerOrchestrator.GetComputersByFilterAsync(new ComputerFilter(employeeId, brand));
        return result.Success ? result.Data ?? [] : [];
    }
}
