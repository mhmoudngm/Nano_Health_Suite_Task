using Microsoft.Extensions.Logging;
using NanoHealthSuite.Application.Contracts;
using NanoHealthSuite.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Infrastructure.implementation
{
    public class ValidationService : IValidationService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<ValidationService> _logger;

        public ValidationService(ApplicationDbContext db, ILogger<ValidationService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<(bool ok, string response)> ValidateAsync(Process process, Step step, object payload = null)
        {
            // If step doesn't require validation, return pass immediately
            if (!step.RequiresValidation)
                return (true, "No validation required");

            // Simulate external call and policy:
            // For demo: if StepName contains "Finance" or ValidationEndpoint contains "finance" -> randomly fail if initiator id ends with odd digit (simulate)
            await Task.Delay(250); // simulate latency

            bool passed = true;
            string response = "Simulated validation passed";

            // Example simulation rule:
            if (!string.IsNullOrWhiteSpace(step.ValidationEndpoint) &&
                step.ValidationEndpoint.Contains("finance", StringComparison.OrdinalIgnoreCase))
            {
                // simple deterministic simulation: if process.Id's last hex digit is odd -> fail
                var last = process.Id.ToString().Trim().ToLower().Last();
                int val = int.TryParse(last.ToString(), System.Globalization.NumberStyles.HexNumber, null, out var n) ? n : 0;
                passed = (val % 2 == 0);
                response = passed ? "Finance external check OK" : "Finance external check FAILED (simulated)";
            }

            // Log result
            var log = new ValidationLog
            {
                Id = Guid.NewGuid(),
                ProcessId = process.Id,
                WorkflowId = process.WorkflowId,
                StepName = step.StepName,
                Result = passed,
                ResponsePayload = response,
                CheckedAt = DateTime.UtcNow
            };

            _db.ValidationLogs.Add(log);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Validation checked for Process {ProcessId}, Step {Step}: {Result}", process.Id, step.StepName, passed);

            return (passed, response);
        }
    }
}
