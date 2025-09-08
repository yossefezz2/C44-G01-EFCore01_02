
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class CourseConfigurations : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).UseIdentityColumn(1, 100);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(50);

        builder.Property(c => c.Description).HasColumnType("nvarchar(500)");
    }
}

