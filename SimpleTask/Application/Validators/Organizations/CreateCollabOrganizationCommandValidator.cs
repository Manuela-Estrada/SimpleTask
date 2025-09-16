using Application.Organizations.CreateCollabOrganization;
using Application.Organizations.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Organizations
{
    public class CreateCollabOrganizationCommandValidator
        : AbstractValidator<CreateCollabOrganizationCommand>
    {
        public CreateCollabOrganizationCommandValidator()
        {
            RuleFor(x => x.OwnerId)
                .NotEmpty().WithMessage("OwnerId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Organization name is required.")
                .MinimumLength(3).WithMessage("Organization name must be at least 3 characters.")
                .MaximumLength(100).WithMessage("Organization name must not exceed 100 characters.");

            RuleForEach(x => x.Invites).SetValidator(new UserInviteDtoValidator());
        }
    }

    public class UserInviteDtoValidator : AbstractValidator<UserInviteDTO>
    {
        public UserInviteDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("Invalid role.");
        }
    }
}
