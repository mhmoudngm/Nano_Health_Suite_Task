using NanoHealthSuite.Application.Dtos;
using NanoHealthSuite.Application.Results;
using NanoHealthSuite.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Contracts
{
    public interface IWorkflowsService
    {
        Task<Response<string>> Create(CreateWorkflowDto dto);
        Task<Response<Workflow?>> Get(Guid id);
        Task<Response<IEnumerable<Workflow>>> List();
        Task<Response<string>> Update(Guid id,CreateWorkflowDto dto);
    }
}
