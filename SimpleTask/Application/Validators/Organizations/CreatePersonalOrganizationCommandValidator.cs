using Application.Organizations.CreatePersonalOrganization;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.Organizations
{
    public class CreatePersonalOrganizationCommandValidator
        : AbstractValidator<CreatePersonalOrganizationCommand>
    {
        public CreatePersonalOrganizationCommandValidator()
        {
            RuleFor(x => x.OwnerId)
                .NotEmpty().WithMessage("OwnerId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Organization name is required.")
                .MinimumLength(3).WithMessage("Organization name must be at least 3 characters.")
                .MaximumLength(100).WithMessage("Organization name must not exceed 100 characters.");
        }
    }
}
