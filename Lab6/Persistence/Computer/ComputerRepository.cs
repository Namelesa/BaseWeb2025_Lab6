using Lab6.Core.Computer;
using Lab6.Infrastructure;
using Lab6.Persistence.BaseEntity;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Persistence.Computer;

public class ComputerRepository(AppDbContext db) : BaseRepository<ComputerModel>(db), IComputerRepository
{
    public async Task<IEnumerable<ComputerModel>> GetAllByFilterAsync(ComputerFilter filter) =>
        await db.Computers
            .Include(c => c.Employee)
            .Where(c => 
                string.IsNullOrEmpty(filter.EmployeeId.ToString())
                || c.EmployeeId == filter.EmployeeId)
            .Include(c => c.Employee)
            .Where(c => 
                string.IsNullOrEmpty(filter.Brand) 
                || c.Brand == filter.Brand)
            .ToListAsync();
    public async Task<ComputerModel?> GetBySerialNumberAsync(string serialNumber) =>
        await db.Computers.Where(c => c.SerialNumber == serialNumber)
            .Include(c => c.Employee)
            .FirstOrDefaultAsync();
}