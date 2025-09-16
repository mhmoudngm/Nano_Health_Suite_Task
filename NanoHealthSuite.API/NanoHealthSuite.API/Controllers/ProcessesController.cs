using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NanoHealthSuite.Application.Contracts;
using NanoHealthSuite.Application.Dtos;
using NanoHealthSuite.Domain.Enums;
using NanoHealthSuite.Infrastructure;

namespace NanoHealthSuite.API.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class ProcessesController : ControllerBase
    {
        private readonly IProcessService _processService;
        private readonly ApplicationDbContext _db;

        public ProcessesController(IProcessService processService, ApplicationDbContext db)
        {
            _processService = processService;
            _db = db;
        }

        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartProcessDto dto)
        {
            try
            {
                var process = await _processService.StartProcessAsync(dto.WorkflowId, dto.Initiator);
                return Ok(process);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteStepDto dto)
        {
            var (success, message) = await _processService.ExecuteStepAsync(dto);
            if (!success) return BadRequest(new { message });
            return Ok(new { message });
        }

        [HttpGet]
        public async Task<IActionResult> Query([FromQuery] Guid? workflow_id, [FromQuery] string status, [FromQuery] string assigned_to)
        {
          var result = await _processService.Query(workflow_id, status, assigned_to);
            return Ok(result);
        }
    }
}
