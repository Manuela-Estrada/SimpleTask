using Application.Boards.CreateBoard;
using FluentValidation;

namespace Application.Validators.Boards
{
    public class CreateBoardCommandValidator : AbstractValidator<CreateBoardCommand>
    {
        public CreateBoardCommandValidator()
        {
            RuleFor(x => x.OrganizationId)
                .NotEmpty().WithMessage("OrganizationId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Board name is required.")
                .MaximumLength(100).WithMessage("Board name must not exceed 100 characters.");
        }
    }
}
