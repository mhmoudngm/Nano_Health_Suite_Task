using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Domain.Entities
{
    public class Step : BaseEntity
    {
        public Guid WorkflowId { get; set; }
        public Workflow Workflow { get; set; }

        public string StepName { get; set; }
        public string AssignedTo { get; set; }    
        public string ActionType { get; set; }    
        public string NextStepName { get; set; }    
        public int Order { get; set; }           

        public bool RequiresValidation { get; set; } = false;
        public string ValidationEndpoint { get; set; } // optional external API

    }
}
