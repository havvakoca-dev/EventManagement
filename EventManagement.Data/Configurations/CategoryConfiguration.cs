using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EventManagement.Data.Entities;


namespace EventManagement.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Name)
             .IsRequired()
             .HasMaxLength(100);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        
        builder.HasIndex(c => c.Name).IsUnique();
    }
}
