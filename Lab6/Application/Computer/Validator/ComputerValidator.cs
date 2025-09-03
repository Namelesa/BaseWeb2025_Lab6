using FluentValidation;
using Lab6.Application.Computer.Dto;

namespace Lab6.Application.Computer.Validator;

public class ComputerValidator : AbstractValidator<ComputerDto>
{
    public ComputerValidator()
    {
        RuleFor(u => u.Brand)
            .NotEmpty().WithMessage("Brand cannot be empty.")
            .MinimumLength(3).WithMessage("Brand must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("First name must be at most 120 characters long.")
            .Matches(@"^[A-Za-zА-Яа-яЁё]+$").WithMessage("Brand can only contain letters.");

        RuleFor(u => u.Model)
            .NotEmpty().WithMessage("Model cannot be empty.")
            .MinimumLength(3).WithMessage("Model must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("Model must be at most 120 characters long.");
        
        RuleFor(u => u.DeviceType)
            .NotEmpty().WithMessage("Device type cannot be empty.")
            .MinimumLength(3).WithMessage("Device type must not be less than 3 characters.")
            .MaximumLength(120).WithMessage("Device type be at most 120 characters long.");
        
        RuleFor(u => u.SerialNumber)
            .NotEmpty().WithMessage("Serial number cannot be empty.")
            .MinimumLength(25).WithMessage("Serial number must not be less than 3 characters.")
            .MaximumLength(150).WithMessage("Serial number be at most 120 characters long.");
        
        RuleFor(u => u.EmployeeId)
            .NotEmpty().WithMessage("EmployeeId cannot be empty.")
            .NotEqual(Guid.Empty).WithMessage("EmployeeId must be a valid GUID.");
    }
}