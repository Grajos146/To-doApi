using FluentValidation;
using ToDoList.Api.ToDto;

namespace ToDoList.Api.Validation;

public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(task => task.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(50)
            .WithMessage("Title cannot exceed 50 characters.");

        RuleFor(task => task.StatusId)
            .GreaterThan(0)
            .WithMessage("Status ID must be greater than 0.");

        RuleFor(task => task.CreatedAt)
            .NotEmpty()
            .WithMessage("Date cannot be empty.")
            .LessThanOrEqualTo(x => DateTime.Now)
            .WithMessage("Creation date cannot be in the future.");
    }
}

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(task => task.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(50)
            .WithMessage("Title cannot exceed 50 characters.");

        RuleFor(task => task.StatusId)
            .GreaterThan(0)
            .WithMessage("Status ID must be greater than 0.");

        RuleFor(task => task.UpdatedAt)
            .NotEmpty()
            .WithMessage("Date cannot be empty.")
            .LessThanOrEqualTo(x => DateTime.Now)
            .WithMessage("Update date cannot be in the future.");
    }
}
