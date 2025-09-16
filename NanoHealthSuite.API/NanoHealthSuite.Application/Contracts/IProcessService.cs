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
    public interface IProcessService
    {
        Task<Response<Process?>> StartProcessAsync(Guid workflowId, string initiator);
        Task<(bool success, string message)> ExecuteStepAsync(ExecuteStepDto dto);
        Task<Response<IEnumerable<Process>>> Query(Guid? workflow_id, string status, string assigned_to);
    }
}
