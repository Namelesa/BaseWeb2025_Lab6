using System.ComponentModel.DataAnnotations;

namespace Lab6.WebApi.Employee.Contract;

public class EmployeeContract(string lastName, string roomNumber, string departmentName)
{
    [Required]
    [Length(3, 120, ErrorMessage = "Last name must be between 3 and 120 characters long.")]
    [RegularExpression(@"^[A-Za-zА-Яа-яЁё]+$", ErrorMessage = "Last name can only contain letters.")]
    public string LastName { get; set; } = lastName;
    
    [Required]
    [Length(3, 120, ErrorMessage = "Room number must be between 3 and 120 characters long.")]
    public string RoomNumber { get; set; } = roomNumber;
    
    [Required]
    [Length(3, 120, ErrorMessage = "Department name must be between 3 and 120 characters long.")]
    public string DepartmentName { get; set; } = departmentName;
}