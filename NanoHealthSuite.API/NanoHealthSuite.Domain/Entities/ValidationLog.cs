using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Domain.Entities
{
    public class ValidationLog : BaseEntity
    {
        public Guid ProcessId { get; set; }
        public Guid? WorkflowId { get; set; }
        public string StepName { get; set; }
        public bool Result { get; set; }
        public string ResponsePayload { get; set; }
        public DateTime CheckedAt { get; set; }
    }
}
