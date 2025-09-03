using System.ComponentModel.DataAnnotations;
using Lab6.Core.Computer;

namespace Lab6.Core.Employee;

public class EmployeeModel(string lastName, string roomNumber, string departmentName)
{
    [Key]
    public Guid Id { get; init; }
    public string LastName { get; set; } = lastName;
    public string RoomNumber { get; set; } = roomNumber;
    public string DepartmentName { get; set; } = departmentName;
    public ComputerModel? Computer { get; set; }
}