using NanoHealthSuite.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Domain.Entities
{
    public class Process : BaseEntity
    {
        public Guid WorkflowId { get; set; }
        public Workflow Workflow { get; set; }

        public string Initiator { get; set; }
        public ProcessStatus Status { get; set; }
        public string CurrentStepName { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public ICollection<ProcessStepExecution> Executions { get; set; } = new List<ProcessStepExecution>();
    }
}
