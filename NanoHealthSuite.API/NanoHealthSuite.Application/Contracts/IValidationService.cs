using NanoHealthSuite.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Contracts
{
    public interface IValidationService
    {
        Task<(bool ok, string response)> ValidateAsync(Process process, Step step, object payload = null);
    }
}
