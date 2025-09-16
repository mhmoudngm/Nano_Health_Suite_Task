using FluentValidation;
using NanoHealthSuite.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Validators
{
    public class StartProcessValidator : AbstractValidator<StartProcessDto>
    {
        public StartProcessValidator()
        {
            RuleFor(x => x.WorkflowId)
           .NotEmpty().WithMessage("WorkflowId is required");

            RuleFor(x => x.Initiator)
           .NotEmpty().WithMessage("Initiator is required");
        }
    }
}
