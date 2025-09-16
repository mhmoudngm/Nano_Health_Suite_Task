using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NanoHealthSuite.Domain.Entities;
using NanoHealthSuite.Infrastructure.Configuration;
using System.Reflection;

namespace NanoHealthSuite.Infrastructure
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opt) : base(opt)
        {
        }
        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<Step> Steps { get; set; }
        public DbSet<Process> Processes { get; set; }
        public DbSet<ProcessStepExecution> ProcessStepExecutions { get; set; }
        public DbSet<ValidationLog> ValidationLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetAssembly(typeof(ProcessConfiguration))!);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetAssembly(typeof(WorkflowConfiguration))!);
        }
    }
}
