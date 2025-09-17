using Application.Tasks.CreateTask;
using FluentValidation;

namespace Application.Validators.Tasks
{
    public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskCommandValidator()
        {
            // Título obligatorio y con longitud mínima
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("The task title is required.")
                .MaximumLength(100).WithMessage("The title must not exceed 100 characters.");

            // Descripción opcional pero con límite de tamaño
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("The description must not exceed 500 characters.");

            // Estado requerido (es un enum, debe ser válido)
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid task status.");

            // Fecha de vencimiento opcional, pero debe ser en el futuro si existe
            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("Due date must be in the future.");

            // El creador siempre es requerido
            RuleFor(x => x.CreatedBy)
                .NotEmpty().WithMessage("A creator user must be specified.");

            // BoardId obligatorio
            RuleFor(x => x.BoardId)
                .NotEmpty().WithMessage("A task must belong to a board.");

            // Tags opcionales, pero si vienen, cada uno debe tener nombre y color
            RuleForEach(x => x.Tags).ChildRules(tags =>
            {
                tags.RuleFor(t => t.Name)
                    .NotEmpty().WithMessage("Tag name cannot be empty.")
                    .MaximumLength(50).WithMessage("Tag name must not exceed 50 characters.");

                tags.RuleFor(t => t.Color)
                    .IsInEnum()
                    .WithMessage("Invalid tag color.");

            });
        }
    }
}
