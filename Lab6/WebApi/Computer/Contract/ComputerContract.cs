using System.ComponentModel.DataAnnotations;

namespace Lab6.WebApi.Computer.Contract;

public class ComputerContract(string deviceType, string brand, string model, string serialNumber, Guid employeeId)
{
    [Required]
    [Length(3, 120, ErrorMessage = "Device type must be between 3 and 120 characters.")]
    [RegularExpression(@"^[A-Za-zА-Яа-яЁё]+$", ErrorMessage = "Device type can only contain letters.")]
    public string DeviceType { get; set; } = deviceType;
    
    [Required]
    [Length(3, 120, ErrorMessage = "Brand must be between 3 and 120 characters.")]
    [RegularExpression(@"^[A-Za-zА-Яа-яЁё]+$", ErrorMessage = "Brand can only contain letters.")]
    public string Brand { get; set; } = brand;
    
    [Required]
    [Length(3, 120, ErrorMessage = "Model must be between 3 and 120 characters.")]
    public string Model { get; set; } = model;
    
    [Required]
    [Length(25, 150, ErrorMessage = "Serial number must be between 25 and 150 characters.")]
    public string SerialNumber { get; set; } = serialNumber;
    
    [Required]
    public Guid EmployeeId { get; set; } = employeeId;
}