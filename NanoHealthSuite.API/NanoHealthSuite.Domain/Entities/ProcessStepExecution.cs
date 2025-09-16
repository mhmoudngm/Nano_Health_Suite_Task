using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Domain.Entities
{
    public class ProcessStepExecution : BaseEntity
    {
        public Guid ProcessId { get; set; }
        public Process Process { get; set; }
        public string StepName { get; set; }
        public string PerformedBy { get; set; }
        public string Action { get; set; }
        public DateTime PerformedAt { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
    }
}
