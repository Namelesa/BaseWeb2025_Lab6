namespace Lab6.Application.Computer.Dto;

public class ComputerDto(Guid? id, string deviceType, string brand, string model, string serialNumber, Guid employeeId)
{
    public Guid? Id { get; init; } = id;
    public string DeviceType { get; init; } = deviceType;
    public string Brand { get; init; } = brand;
    public string Model { get; init; } = model;
    public string SerialNumber { get; init; } = serialNumber;
    public Guid EmployeeId { get; init; } = employeeId;
}