using FluentValidation;
using NanoHealthSuite.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Validators
{
    public class CreateWorkflowValidator : AbstractValidator<CreateWorkflowDto>
    {
        public CreateWorkflowValidator()
        {
            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.Description)
           .NotEmpty().WithMessage("Description is required");

        }
    }
}
