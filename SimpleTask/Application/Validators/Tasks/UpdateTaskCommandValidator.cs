using Application.Tasks.UpdateTasks;
using FluentValidation;
using System;

namespace Application.Validators.Tasks
{
    public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
    {
        public UpdateTaskCommandValidator()
        {
            RuleFor(x => x.TaskId)
                .NotEmpty().WithMessage("TaskId is required.");

            RuleFor(x => x.Title)
                .MaximumLength(100).WithMessage("The title must not exceed 100 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Title));

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("The description must not exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid task status.");

            // DueDate puede ser null, pero si viene debe estar en el futuro
            RuleFor(x => x.DueDate)
                .Must(date => date == null || date > DateTime.UtcNow)
                .WithMessage("Due date must be in the future.");

            RuleFor(x => x.BoardId)
                .NotEmpty().WithMessage("A task must belong to a board.");

            // AssignedUserId puede ser null, pero si viene debe ser válido
            RuleFor(x => x.AssignedUserId)
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("Assigned user ID must be valid if provided.");

            // Tags pueden ser null o vacíos, pero si vienen deben ser válidos
            RuleForEach(x => x.Tags)
                .ChildRules(tags =>
                {
                    tags.RuleFor(t => t.Name)
                        .NotEmpty().WithMessage("Tag name cannot be empty.")
                        .MaximumLength(50).WithMessage("Tag name must not exceed 50 characters.");

                    tags.RuleFor(t => t.Color)
                        .IsInEnum()
                        .WithMessage("Invalid tag color.");
                })
                .When(x => x.Tags != null && x.Tags.Any());
        }
    }
}
