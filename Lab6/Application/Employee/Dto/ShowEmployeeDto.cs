namespace Lab6.Application.Employee.Dto;

public class ShowEmployeeDto
{
    public ShowEmployeeDto() { }

    public Guid Id { get; set; }
    public string LastName { get; set; } 
    public string RoomNumber { get; set; }
    public string DepartmentName { get; set; }
    public string DeviceType { get; set; } 
    public string Brand { get; set; } 
    public string Model { get; set; } 
    public string SerialNumber { get; set; }
}