using aspire.api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace aspire.api.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
        .HasKey(prop => prop.Id);
        builder
        .Property(prop => prop.Name)
        .IsRequired();
        builder
        .Property(prop => prop.Email)
        .HasColumnType(typeName: "email");
    }
}
