using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Domain.Entities
{
    public class Workflow : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<Step> Steps { get; set; } = new List<Step>();
    }
}
