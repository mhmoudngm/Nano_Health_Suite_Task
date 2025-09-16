using Microsoft.EntityFrameworkCore;
using NanoHealthSuite.Application.Contracts;
using NanoHealthSuite.Application.Dtos;
using NanoHealthSuite.Application.Results;
using NanoHealthSuite.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Infrastructure.implementation
{
    public class WorkflowsService : IWorkflowsService
    {
        private readonly ApplicationDbContext dbContext;

        public WorkflowsService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Response<string>> Create(CreateWorkflowDto dto)
        {
            var workflow = new Workflow
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description
            };

            int order = 1;
            foreach (var s in dto.Steps)
            {
                workflow.Steps.Add(new Step
                {
                    Id = Guid.NewGuid(),
                    WorkflowId = workflow.Id,
                    StepName = s.StepName,
                    AssignedTo = s.AssignedTo,
                    ActionType = s.ActionType,
                    NextStepName = s.NextStep,
                    Order = order++,
                    RequiresValidation = s.RequiresValidation,
                    ValidationEndpoint = s.ValidationEndpoint
                });
            }

            dbContext.Workflows.Add(workflow);
            await dbContext.SaveChangesAsync();
            return new Response<string>
            {
                Message = "WorkFlow Added Successfully",
                StatusCode = System.Net.HttpStatusCode.Created,
                Data = "Succeeded",
                Succeeded = true
            };

        }

        public async Task<Response<Workflow?>> Get(Guid id)
        {
            var wf = await dbContext.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == id);
            return new Response<Workflow?>
            {
                Message = wf == null?"Not Current Id": "Succeeded",
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = wf,
                Succeeded = true
            };
        }

        public async Task<Response<IEnumerable<Workflow>>> List()
        {
            var list = await dbContext.Workflows.Include(w => w.Steps).ToListAsync();

            return new Response<IEnumerable<Workflow>>
            {
                Message = "Succeeded",
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = list,
                Succeeded = true
            };
        }

        public async Task<Response<string>> Update(Guid id, CreateWorkflowDto dto)
        {
            var wf = await dbContext.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == id);
            if (wf == null) return new Response<string>
            {
                Message = "Not Found Item",
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Data = "Wrong Item Id",
                Succeeded = false
            };

            wf.Name = dto.Name ?? wf.Name;
            wf.Description = dto.Description ?? wf.Description;

            // remove old steps and add new ones
            dbContext.Steps.RemoveRange(wf.Steps);
            int order = 1;
            foreach (var s in dto.Steps)
            {
                wf.Steps.Add(new Step
                {
                    Id = Guid.NewGuid(),
                    WorkflowId = wf.Id,
                    StepName = s.StepName,
                    AssignedTo = s.AssignedTo,
                    ActionType = s.ActionType,
                    NextStepName = s.NextStep,
                    Order = order++,
                    RequiresValidation = s.RequiresValidation,
                    ValidationEndpoint = s.ValidationEndpoint
                });
            }

            await dbContext.SaveChangesAsync();

            return new Response<string>
            {
                Message = "Succeeded",
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = "Updated Successfully",
                Succeeded = true
            };
        }
    }
}
