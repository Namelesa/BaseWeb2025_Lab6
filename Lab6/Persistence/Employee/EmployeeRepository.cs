using Lab6.Core.Employee;
using Lab6.Infrastructure;
using Lab6.Persistence.BaseEntity;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Persistence.Employee;

public class EmployeeRepository(AppDbContext db) : BaseRepository<EmployeeModel>(db), IEmployeeRepository
{
    public async Task<IEnumerable<EmployeeModel>> GetAllByFilterAsync(EmployeeFilter filter) =>
        await db.Employees
            .Where(e => 
                string.IsNullOrEmpty(filter.RoomNumber) 
                || e.RoomNumber == filter.RoomNumber)
            .Include(e => e.Computer)
            .Where(e => 
                string.IsNullOrEmpty(filter.DepartmentName) 
                || e.DepartmentName == filter.DepartmentName)
            .Include(e => e.Computer)
            .ToListAsync();

    public async Task<IEnumerable<EmployeeModel>?> GetByLastNameAsync(string lastName) => 
        await db.Employees
            .Include(e => e.Computer)
            .Where(e => e.LastName == lastName)
            .ToListAsync();
}