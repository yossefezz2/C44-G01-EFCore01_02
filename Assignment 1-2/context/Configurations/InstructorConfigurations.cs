
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).UseIdentityColumn(1, 1);
        builder.Property(i => i.Name).IsRequired().HasMaxLength(50);
        builder.Property(i => i.Salary).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(i => i.Bonus).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(i => i.Amount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(i => i.Address).IsRequired().HasMaxLength(255);
    }
}

