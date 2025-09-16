using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NanoHealthSuite.Application.Contracts;
using NanoHealthSuite.Application.Dtos;
using NanoHealthSuite.Domain.Entities;
using NanoHealthSuite.Infrastructure;

namespace NanoHealthSuite.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class WorkflowsController : ControllerBase
    {
        private readonly IWorkflowsService _workflowsService;

        public WorkflowsController(IWorkflowsService workflowsService)
        {
            this._workflowsService = workflowsService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkflowDto dto)
        {
           var result =await _workflowsService.Create(dto);
           return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _workflowsService.Get(id);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var result = await _workflowsService.List();
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateWorkflowDto dto)
        {
            var result = await _workflowsService.Update(id,dto);
            return Ok(result);
        }
    }
}
