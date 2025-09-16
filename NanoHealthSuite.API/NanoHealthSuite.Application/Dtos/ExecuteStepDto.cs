using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Application.Dtos
{
    public class ExecuteStepDto
    {
        public Guid ProcessId { get; set; }
        public string StepName { get; set; }
        public string PerformedBy { get; set; }
        public string Action { get; set; }
        public string Comment { get; set; }
    }
}
