using Lab6.Core.BaseEntity;

namespace Lab6.Core.Computer;

public interface IComputerRepository: IBaseRepository<ComputerModel>
{
    Task<IEnumerable<ComputerModel>> GetAllByFilterAsync(ComputerFilter filter);
    Task<ComputerModel?> GetBySerialNumberAsync(string serialNumber);
}