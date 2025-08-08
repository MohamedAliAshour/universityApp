using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using universityApp.Areas.Identity.Data;

namespace universityApp.Areas.Identity.Data;

public class DBContextSample : IdentityDbContext<UserSample>
{
    public DBContextSample(DbContextOptions<DBContextSample> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.ApplyConfiguration(new ApplicationUserEntityConfigration());
    }

    public class ApplicationUserEntityConfigration : IEntityTypeConfiguration<UserSample>
    {
        public void Configure(EntityTypeBuilder<UserSample> builder)
        {
            builder.Property(x => x.StudentName).HasMaxLength(50);
            builder.Property(x => x.GradId);
            builder.Property(x => x.SpecializationId);
            builder.Property(x => x.ProfilePicture)
                   //.HasMaxLength(1000) // Adjust the length as needed
                   .HasColumnType("VARBINARY(MAX)") // Set the column type to VARBINARY(MAX) to store binary data
                .IsRequired(false);
        }
    }
}
