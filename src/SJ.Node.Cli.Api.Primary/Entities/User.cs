using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SJ.Node.Cli.Api.Primary.Entities.Bases;

namespace SJ.Node.Cli.Api.Primary.Entities;

public class User : IEfDbEntity<User>, IMainEntity
{
    public User()
    {
        this.InitPropertyValues();
    }

    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }

    public bool Enable { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset? UpdatedOn { get; set; }
    public Guid? UpdatedBy { get; set; }
    public Guid? CreatedBy { get; set; }

    public static void ConfigureEntityMapping(EntityTypeBuilder<User> builder)
    {
        builder.AutoConfigure();
        builder.Property(e => e.Password)
            .HasMaxLength(500);
    }
}