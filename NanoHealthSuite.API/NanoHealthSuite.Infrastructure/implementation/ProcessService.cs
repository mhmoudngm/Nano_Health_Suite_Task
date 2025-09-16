using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NanoHealthSuite.Application.Contracts;
using NanoHealthSuite.Application.Dtos;
using NanoHealthSuite.Application.Results;
using NanoHealthSuite.Domain.Entities;
using NanoHealthSuite.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Infrastructure.implementation
{
    public class ProcessService : IProcessService
    {
        private readonly ApplicationDbContext _db;
        private readonly IValidationService _validation;
        private readonly ILogger<ProcessService> _logger;

        public ProcessService(ApplicationDbContext db, IValidationService validation, ILogger<ProcessService> logger)
        {
            _db = db;
            _validation = validation;
            _logger = logger;
        }

        public async Task<Response<Process?>> StartProcessAsync(Guid workflowId, string initiator)
        {
            var workflow = await _db.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == workflowId);
            if (workflow == null) throw new ArgumentException("Workflow not found");

            // find first step by order
            var first = workflow.Steps.OrderBy(s => s.Order).FirstOrDefault();
            if (first == null) throw new ArgumentException("Workflow has no steps");

            var process = new Process
            {
                Id = Guid.NewGuid(),
                WorkflowId = workflowId,
                Initiator = initiator,
                Status = ProcessStatus.Active,
                CurrentStepName = first.StepName,
                StartedAt = DateTime.UtcNow,
            };

            _db.Processes.Add(process);
            await _db.SaveChangesAsync();
            return new Response<Process?>
            {
                Message = "Succeeded",
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = process,
                Succeeded = true
            };
        }

        public async Task<(bool success, string message)> ExecuteStepAsync(ExecuteStepDto dto)
        {
            var process = await _db.Processes.Include(p => p.Executions).Include(p => p.Workflow).ThenInclude(w => w.Steps)
                .FirstOrDefaultAsync(p => p.Id == dto.ProcessId);

            if (process == null) return (false, "Process not found");
            if (process.Status != ProcessStatus.Active && process.Status != ProcessStatus.Pending) return (false, $"Process not in executable state (status={process.Status})");

            var step = process.Workflow.Steps.FirstOrDefault(s => s.StepName == dto.StepName);
            if (step == null) return (false, "Step does not exist in the workflow");

            if (!string.Equals(process.CurrentStepName, dto.StepName, StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"This step is not the current step. Current: {process.CurrentStepName}");
            }

            // If step requires validation we will call validation service
            var (ok, response) = await _validation.ValidateAsync(process, step);

            if (!ok)
            {
                // Log execution
                var failedExec = new ProcessStepExecution
                {
                    Id = Guid.NewGuid(),
                    ProcessId = process.Id,
                    StepName = dto.StepName,
                    PerformedBy = dto.PerformedBy,
                    Action = dto.Action,
                    PerformedAt = DateTime.UtcNow,
                    Status = "ValidationFailed",
                    Comment = response
                };
                _db.ProcessStepExecutions.Add(failedExec);
                process.Status = ProcessStatus.Rejected;
                await _db.SaveChangesAsync();
                return (false, $"Validation failed: {response}");
            }

            var exec = new ProcessStepExecution
            {
                Id = Guid.NewGuid(),
                ProcessId = process.Id,
                StepName = dto.StepName,
                PerformedBy = dto.PerformedBy,
                Action = dto.Action,
                PerformedAt = DateTime.UtcNow,
                Status = "Succeeded",
                Comment = dto.Comment
            };
            _db.ProcessStepExecutions.Add(exec);

            string next = step.NextStepName;
            if (string.IsNullOrWhiteSpace(next) || next.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                process.CurrentStepName = null;
                process.Status = ProcessStatus.Completed;
                process.CompletedAt = DateTime.UtcNow;
            }
            else
            {
                var nextStep = process.Workflow.Steps.FirstOrDefault(s => s.StepName == next);
                if (nextStep == null)
                {
                    process.Status = ProcessStatus.Pending;
                    process.CurrentStepName = null;
                }
                else
                {
                    process.CurrentStepName = nextStep.StepName;
                    process.Status = ProcessStatus.Active;
                }
            }

            await _db.SaveChangesAsync();
            return (true, "Step executed and process advanced");
        }
    
        public async Task<Response<IEnumerable<Process>>> Query(Guid? workflow_id, string status, string assigned_to)
        {
            var q = _db.Processes.Include(p => p.Workflow).Include(p => p.Executions).AsQueryable();

            if (workflow_id.HasValue) q = q.Where(p => p.WorkflowId == workflow_id.Value);
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse(typeof(ProcessStatus), status, true, out var s))
            {
                q = q.Where(p => p.Status == (ProcessStatus)s);
            }

            if (!string.IsNullOrWhiteSpace(assigned_to))
            {
                // Search processes where current step assigned to the given role/user
                q = q.Where(p => p.Workflow.Steps.Any(st => st.StepName == p.CurrentStepName && st.AssignedTo == assigned_to));
            }

            var res = await q.ToListAsync();

            return new Response<IEnumerable<Process>>
            {
                Message = "Succeeded",
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = res,
                Succeeded = true
            };
        }
    }
}
