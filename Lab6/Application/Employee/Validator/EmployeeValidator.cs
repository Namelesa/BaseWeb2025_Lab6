using FluentValidation;
using Lab6.Application.Employee.Dto;

namespace Lab6.Application.Employee.Validator;

public class EmployeeValidator : AbstractValidator<EmployeeDto>
{
    public EmployeeValidator()
    {
        RuleFor(u => u.LastName)
            .NotEmpty().WithMessage("Last name cannot be empty.")
            .MinimumLength(3).WithMessage("Last name must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("First name must be at most 120 characters long.")
            .Matches(@"^[A-Za-zА-Яа-яЁё]+$").WithMessage("Last name can only contain letters.");

        RuleFor(u => u.RoomNumber)
            .NotEmpty().WithMessage("Room number cannot be empty.")
            .MinimumLength(3).WithMessage("Room number must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("Room number must be at most 120 characters long.");
        
        RuleFor(u => u.DepartmentName)
            .NotEmpty().WithMessage("Department name cannot be empty.")
            .MinimumLength(3).WithMessage("Department name must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("Department name be at most 120 characters long.");
    }
}