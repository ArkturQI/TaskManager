using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace TaskManager.Infrastructure.Data.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.NameProject)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.NameCompanyOrder)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.NameCompanyContract)
                .HasMaxLength(200);

            // One-to-Many: Project -> Manager
            builder.HasOne(p => p.Manager)
                .WithMany()
                .HasForeignKey(p => p.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Many-to-Many: Project <-> Employees
            builder.HasMany(p => p.Employees)
                .WithMany(e => e.Projects)
                .UsingEntity<Dictionary<string, object>>(
                    "ProjectEmployee",
                    j => j.HasOne<Employee>().WithMany().HasForeignKey("EmployeeId"),
                    j => j.HasOne<Project>().WithMany().HasForeignKey("ProjectId"),
                    j => j.HasKey("ProjectId", "EmployeeId"));
        }
    }
}