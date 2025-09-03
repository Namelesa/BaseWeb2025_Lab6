using Lab6.Core.BaseEntity;

namespace Lab6.Core.Employee;

public interface IEmployeeRepository: IBaseRepository<EmployeeModel>
{
    Task<IEnumerable<EmployeeModel>> GetAllByFilterAsync(EmployeeFilter filter);
    Task<IEnumerable<EmployeeModel>?> GetByLastNameAsync(string lastName);
}