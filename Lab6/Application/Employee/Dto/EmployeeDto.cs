namespace Lab6.Application.Employee.Dto;

public class EmployeeDto(Guid? id, string lastName, string roomNumber, string departmentName)
{
    public Guid? Id { get; init; } = id;
    public string LastName { get; init; } = lastName;
    public string RoomNumber { get; init; } = roomNumber;
    public string DepartmentName { get; init; } = departmentName;
}