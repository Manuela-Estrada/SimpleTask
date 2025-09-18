using Application.Tasks.GetFiltered;
using Domain.Enums;
using FluentValidation;

namespace Application.Validators.Tasks
{
    public class GetFilteredTasksQueryValidator : AbstractValidator<GetFilteredTasksQuery>
    {
        public GetFilteredTasksQueryValidator()
        {
            RuleFor(x => x.BoardId)
                .NotEmpty().WithMessage("BoardId is required.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid task status.");

            When(x => x.AssignedUserId.HasValue, () =>
            {
                RuleFor(x => x.AssignedUserId.Value)
                    .NotEmpty().WithMessage("AssignedUserId cannot be empty when provided.");
            });

            When(x => !string.IsNullOrWhiteSpace(x.TagName), () =>
            {
                RuleFor(x => x.TagName)
                    .MaximumLength(50).WithMessage("Tag name must not exceed 50 characters.");
            });
        }
    }
}
