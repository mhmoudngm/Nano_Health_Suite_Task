using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NanoHealthSuite.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoHealthSuite.Infrastructure.Configuration
{
    public class ProcessConfiguration : IEntityTypeConfiguration<Process>
    {
        public void Configure(EntityTypeBuilder<Process> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasMany(p => p.Executions)
               .WithOne(e => e.Process)
               .HasForeignKey(e => e.ProcessId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
