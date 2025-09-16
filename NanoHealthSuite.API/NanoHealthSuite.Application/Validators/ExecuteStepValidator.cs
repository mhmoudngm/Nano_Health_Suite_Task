using FluentValidation;
using NanoHealthSuite.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Validators
{
    public class ExecuteStepValidator:AbstractValidator<ExecuteStepDto>
    {
        public ExecuteStepValidator()
        {
            RuleFor(x => x.ProcessId)
         .NotEmpty().WithMessage("ProcessId is required");

            RuleFor(x => x.StepName)
           .NotEmpty().WithMessage("StepName is required");

            RuleFor(x => x.PerformedBy)
         .NotEmpty().WithMessage("PerformedBy is required");

            RuleFor(x => x.Action)
         .NotEmpty().WithMessage("Action is required");

            RuleFor(x => x.Comment)
         .NotEmpty().WithMessage("Comment is required");
    }
    }
}
