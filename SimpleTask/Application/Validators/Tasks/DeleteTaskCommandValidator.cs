using Application.Tasks.DeleteTasks;
using FluentValidation;

namespace Application.Validators.Tasks
{
    public class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
    {
        public DeleteTaskCommandValidator()
        {
            RuleFor(x => x.TaskId)
                .NotEmpty().WithMessage("TaskId is required.");
        }
    }
}
