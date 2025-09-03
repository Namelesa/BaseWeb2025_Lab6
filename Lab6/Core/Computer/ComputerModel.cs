using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lab6.Core.Employee;

namespace Lab6.Core.Computer;

public class ComputerModel(string deviceType, string brand, string model, string serialNumber, Guid employeeId)
{
    [Key]
    public Guid Id { get; init; }
    public string DeviceType { get; set; } = deviceType;
    public string Brand { get; set; } = brand;
    public string Model { get; set; } = model;
    public string SerialNumber { get; set; } = serialNumber;
    [ForeignKey("Employee")]
    public Guid EmployeeId { get; set; } = employeeId;
    public EmployeeModel? Employee { get; set; }
}