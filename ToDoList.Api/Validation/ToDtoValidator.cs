// using System;
// using FluentValidation;
// using ToDoList.Api.ToDto;
// namespace ToDoList.Api.Validation;

// public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
// {
//     public CreateTaskDtoValidator()
//     {
//         RuleFor(task => task.Title)
//             .NotEmpty().WithMessage("Title is required.")
//             .MaximumLength(50).WithMessage("Title cannot exceed 50 characters.");
//     }
// }

// public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
// {
//     public UpdateTaskDtoValidator()
//     {
//         RuleFor(task => task.Title)
//             .NotEmpty().WithMessage("Title is required.")
//             .MaximumLength(50).WithMessage("Title cannot exceed 50 characters.");

//         RuleFor(task => task.CreatedAt)
//             .NotEmpty().WithMessage("Date cannot be empty.")
//             .LessThanOrEqualTo(DateTime.Now).WithMessage("Creation date cannot be in the future.");
//     }
// }
